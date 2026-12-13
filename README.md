# Ride Sync — ASP.NET Core MVC + Redis

An Uber-style ride-hailing web app — map booking, Bike/Car/XL fares with surge pricing, live driver tracking, ratings, receipts, wallet — built to demonstrate
**concurrency handling, race-condition prevention, rate limiting and Redis** in a realistic domain.

**Stack:** ASP.NET Core 10 MVC (Razor) · **Clean Architecture** (Domain / Application / Infrastructure / Web) with **CQRS via MediatR**, **Repository + Unit of Work**, Factory & Builder patterns · EF Core + **SQL Server** (+ stored procedure) · Redis (locks, rate limit, cache, GEO) · **SignalR** (Redis backplane) · Leaflet/OpenStreetMap · cookie auth · Serilog · xUnit

## Run
```bash
docker compose up -d            # SQL Server (:1433) + Redis (:6379)
dotnet run --project RideSync.Web --urls http://localhost:3000
dotnet test RideSync.Tests      # 44 tests (34 original + Factory/Builder/validation unit tests + stored-procedure integration tests); each integration class gets its own throwaway SQL Server database
```
The `RideSync` database is created automatically on first start (`EnsureCreated`). **After a schema change, drop it** so it is recreated:
`docker exec ridesync-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'RideSync_Pass123!' -C -Q "ALTER DATABASE RideSync SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE RideSync;"`
Connection strings are in `appsettings.json` (SQL Server `sa` password comes from `docker-compose.yml`; change both for anything real).

### Try it (2 browser windows)
1. **Driver window** (private/incognito): sign up as *Drive* → open **Drive** → press **Go online** → turn on **🎮 Simulate driving** (no GPS needed).
2. **Rider window**: sign up as *Ride* → search or tap the map for pickup & drop → pick Bike/Car/XL → **Request**.
3. Driver sees the request instantly (SignalR) → **Accept** → rider sees the driver's car moving on the map → driver: *I've arrived → Start trip → Complete*.
4. Rider rates the driver; open **Trips** for the receipt. Pay with **Wallet** (top up first) or cash.
5. Open **🧪 Race Lab** for the live concurrency demo.

## Features
| | |
|---|---|
| Booking | Address search (Nominatim), tap-to-pick, route line (OSRM), server-side fare for Bike / Car / XL in ৳ |
| Pricing | `(base + perKm·km + perMin·min) × surge`; surge = pending requests vs. online drivers (`RideSync.Application/Fares/Pricing.cs` + fare calculators in the same folder) |
| Matching | Online drivers live in Redis **GEO**; only drivers within 15 km are alerted; drivers only see/accept rides for their own vehicle class |
| Realtime | SignalR hub `/hubs/ride`, Redis backplane; driver location relayed to the rider |
| After the trip | Receipt (fare breakdown), trip history, 1–5★ rating (atomic, once only), driver average rating |
| Money | Wallet top-up / withdraw; ride payment by cash or wallet; **the driver's fare is credited to their wallet on every completed ride** (completion + payout are one DB transaction) |
| Places | Pickup / drop-off dropdowns: current location, recent places, popular Dhaka places, plus live address search |


## Project layout — Clean Architecture (dependencies point inward)
```
Ride-Sync/
├── RideSync.Domain/         entities only (Entities/: User, Ride, WalletTransaction, Roles, RideStatus — one class per file) — no dependencies
├── RideSync.Application/    use cases: MediatR commands/queries + handlers (Features/)
│   ├── Interfaces/          ALL interfaces live here, separate from classes (DIP):
│   │   ├── Repositories/    IUserRepository / IRideRepository / IWalletTransactionRepository + IUnitOfWork (+ transaction)
│   │   ├── Services/        ports: IDistributedLock, IRateLimiter, IRideCache, IDriverPresence, IIdempotencyStore, IRideNotifier
│   │   └── Fares/           IFareCalculator, IFareCalculatorFactory (Factory pattern contracts)
│   ├── Features/            Rides/ · Wallet/ · Users/ — one command/query + handler per file (SRP), CQRS handlers own the business logic
│   ├── Fares/               concrete calculators + FareCalculatorFactory + Pricing maths (Factory pattern implementations)
│   ├── Common/ (+Exceptions/) Result/Outcome + ConcurrencyConflict/DuplicateKey exceptions · Dtos/ · Facades/ (back-compat) · RideBuilder.cs (Builder)
├── RideSync.Infrastructure/ adapters implementing the Application interfaces (namespace = folder: RideSync.Infrastructure.{Data,Persistence.Repositories,Redis})
│   ├── Data/                AppDb + AppDbInitializer (stored-procedure installer)
│   ├── Persistence/Repositories/  EfUnitOfWork + User/Ride/WalletTransaction repositories (interface implementations)
│   ├── Redis/               RedisLock, RedisRateLimiter, RedisCache, Idempotency, DriverPresence (port implementations)
│   └── Sql/                 usp_GetDriverEarnings.sql (installed on startup by AppDbInitializer)
├── RideSync.Web/            presentation host (composition root)
│   ├── Controllers/         thin — bind input → ISender.Send(...) → view/redirect
│   ├── Models/ViewModels/   RiderPanelVm, DriverPanelVm, EarningsVm, ...
│   ├── Services/            Web-only adapters: SignalR hub/notifier (IRideNotifier impl), Race Lab harness
│   ├── Middleware/          RateLimitMiddleware ([RateLimit("policy")] attribute)
│   ├── Views/               Razor: Account, Rides (Rider/Driver/Earnings), Wallet, Lab, Shared/_Layout
│   ├── wwwroot/             css + bootstrap
│   └── Program.cs · appsettings.json · RideSync.Web.csproj
├── RideSync.Tests/  xUnit tests (real SQL Server + Redis; PatternTests are pure unit tests)
├── docker-compose.yml · RideSync.slnx
└── README.md
```
Controllers never touch EF/Redis directly: they dispatch to MediatR handlers, which orchestrate
Repository/Unit-of-Work calls, Redis locks/idempotency/cache and realtime notifications via Application ports.

## Where each requirement lives
| Topic | File | What it does |
|---|---|---|
| Clean Architecture | `RideSync.Domain/`, `RideSync.Application/`, `RideSync.Infrastructure/`, Web host | dependencies point inward; Application defines ports, Infrastructure/Web are adapters |
| CQRS (MediatR) | `RideSync.Application/Features/{Rides,Wallet,Users}/`, controllers use `ISender` | commands mutate (Request/Accept/Status/Rate/Credit/Debit…), queries read (Estimate/Available/History/Earnings…) |
| Repository + Unit of Work | `RideSync.Application/Interfaces/Repositories/` (interfaces only, one per file), `RideSync.Infrastructure/Persistence/Repositories/` (EfUnitOfWork + one repository class per file) | handlers see `IUnitOfWork` only; one scoped `AppDb` = one UoW; EF exceptions translated (`ConcurrencyConflictException`, `DuplicateKeyException`) |
| Factory (fares) | contracts in `RideSync.Application/Interfaces/Fares/`, implementations in `RideSync.Application/Fares/` (FareCalculatorFactory, one calculator per vehicle class) | `IFareCalculatorFactory` → Bike/Car/XL calculators; `Pricing.Fare` delegates to it |
| Builder (ride creation) | `RideSync.Application/RideBuilder.cs`, used in `RequestRideCommandHandler` | fluent validated assembly from rider + route + vehicle + payment + server quote |
| Stored procedure (earnings) | `RideSync.Infrastructure/Sql/usp_GetDriverEarnings.sql`, `RideRepository.GetDriverEarningsAsync` | per-day trips/total-fare report; powers driver Panel "Today" + `/Rides/Earnings` (30 days), installed at startup |
| Distributed lock | `RideSync.Infrastructure/Redis/RedisLock.cs` (port in `Application/Interfaces/Services`) | `SET NX PX` + Lua compare-and-delete release |
| Race: two drivers, one ride | `AcceptRideCommandHandler` | Redis lock (layer 1) + `RowVersion` optimistic check (layer 2) |
| Race: double spend | `IUserRepository.TryDebitAtomicAsync`, `DebitWalletCommandHandler` | one atomic `UPDATE … WHERE Balance >= @amt` |
| Race: rate a ride twice | `RateRideCommandHandler` | one `UPDATE … WHERE DriverRating IS NULL`; aggregate bumped only if it changed a row |
| Race: double-click / two tabs | `RequestRideCommandHandler` | per-rider lock + idempotency key (hidden form field) |
| Rate limit | `RideSync.Web/Middleware/RateLimitMiddleware.cs`, `RideSync.Infrastructure/Redis/RedisRateLimiter.cs` | Lua sliding window, per user/IP, per-route policy, `429` + `Retry-After` |
| Driver presence / nearby | `RideSync.Infrastructure/Redis/DriverPresence.cs` | Redis GEO + heartbeat ZSET (30 s TTL) |
| Realtime backplane | `RideSync.Web/Program.cs`, `RideSync.Web/Services/SignalRRideNotifier.cs` (Web adapter for `IRideNotifier`) | SignalR over Redis pub/sub |
| Redis cache | `GetAvailableRidesQueryHandler` | cache-aside for the driver's hot "available rides" list, invalidated on writes |
| Proof | `RideSync.Web/Controllers/LabController.cs`, `RideSync.Tests/` | parallel load on safe vs deliberately buggy code; 44 tests (real SQL Server + Redis) |

Rate limits: `appsettings.json → RateLimits` (login/register 20/min per IP, ride request 5/min, wallet 30/min, lab 10/min, default 120/min).

## Known limitations
- Single-node Redis lock (not Redlock); fine for one Redis, not multi-master failover.
- SQL Server runs in Docker with a demo `sa` password; use a secrets store and a least-privilege login in production.
- Maps/geocoding use free public OpenStreetMap services (tile.openstreetmap.org, Nominatim, OSRM demo): fine for a demo, not for production traffic.
- Driver location is simulated or browser GPS; no native app, no push notifications.
- No real payment gateway (wallet top-up is a demo), no promo codes.
- Rate limiter fails open if Redis is down.
