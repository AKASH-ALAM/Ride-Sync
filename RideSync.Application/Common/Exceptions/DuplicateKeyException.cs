namespace RideSync.Application.Common.Exceptions;

/// Thrown when a unique index is violated (e.g. registering an email that already exists).
/// Single responsibility: signal the unique-key violation without leaking provider exception types upward.
public sealed class DuplicateKeyException(string message, Exception? inner = null) : Exception(message, inner);
