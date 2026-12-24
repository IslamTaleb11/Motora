namespace BusinessLayer.Exceptions;

/// <summary>
/// Thrown when an authenticated user tries to access a resource outside their
/// ownership scope (for example a Mechanic accessing another employee's record).
/// Mapped to HTTP 403 by middleware.
/// </summary>
public sealed class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "You do not have access to this resource.")
        : base(message)
    {
    }
}
