namespace RideSync.Application.Common;

/// The outcome vocabulary every handler returns. Single responsibility: name the results
/// (transport-free — controllers map these to redirects/JSON, never the handlers).
public enum Outcome { Ok, NotFound, Conflict, Forbidden, Busy, Invalid }
