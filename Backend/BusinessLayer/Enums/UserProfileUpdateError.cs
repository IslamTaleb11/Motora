namespace BusinessLayer.Enums;

public enum UserProfileUpdateError
{
    None,
    UserNotFound,
    UserInactive,
    EmailAlreadyExists,
    UpdateFailed,
    VerificationEmailSendFailed
}
