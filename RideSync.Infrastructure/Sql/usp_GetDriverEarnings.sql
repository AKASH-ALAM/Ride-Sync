-- Driver earnings report (CV claim: "stored procedures for earnings reports").
-- One row per day in [FromInclusive, ToExclusive): trips completed and total fare earned that day.
-- Installed idempotently on startup (CREATE OR ALTER) by AppDbInitializer; called from
-- RideRepository.GetDriverEarningsAsync via EF Core SqlQueryRaw (GetDriverEarningsQuery handler).
CREATE OR ALTER PROCEDURE dbo.usp_GetDriverEarnings
    @DriverId       UNIQUEIDENTIFIER,
    @FromInclusive  DATETIME2,
    @ToExclusive    DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(CompletedAt AS DATE) AS Day,
        COUNT(*)                  AS Trips,
        SUM(Fare)                 AS TotalFare
    FROM dbo.Rides
    WHERE DriverId = @DriverId
      AND Status = 'completed'
      AND CompletedAt >= @FromInclusive
      AND CompletedAt <  @ToExclusive
    GROUP BY CAST(CompletedAt AS DATE)
    ORDER BY Day DESC;
END
