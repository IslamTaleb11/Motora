namespace BusinessLayer.Enums;

public enum UserPasswordUpdateError
{
    None,
    UserNotFound,
    UserInactive,
    IncorrectOldPassword,
    UpdateFailed
}
