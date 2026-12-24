namespace BusinessLayer.Enums;

// Matches RefreshTokens.RevokedReason TINYINT.
public enum RefreshTokenRevokedReason : byte
{
    Rotated = 1,
    Logout = 2,
    LogoutAll = 3,
    ReuseDetected = 4,
    AdminRevoked = 5
}
