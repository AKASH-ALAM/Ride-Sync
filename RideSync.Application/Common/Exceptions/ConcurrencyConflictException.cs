namespace RideSync.Application.Common.Exceptions;

/// Thrown when a rowversion-checked UPDATE matches 0 rows — somebody else changed the row first (optimistic concurrency).
/// Single responsibility: signal "lost the concurrency race" in persistence-agnostic terms.
public sealed class ConcurrencyConflictException(string message, Exception? inner = null) : Exception(message, inner);
