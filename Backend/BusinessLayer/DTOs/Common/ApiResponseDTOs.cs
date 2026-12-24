namespace BusinessLayer.DTOs.Common;

public class MessageResponseDTO
{
    public string Message { get; set; } = string.Empty;
}

public class AuthTokensResponseDTO
{
    public string Message { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class ErrorResponseDTO
{
    public string Message { get; set; } = string.Empty;
    // Optional detailed error (only returned in Development)
    public string? Detail { get; set; }
}
