namespace Krampus.Domain.PasswordPolicy;

public static class PasswordPolicy
{
    public static string Pattern => @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";

    public static bool IsValid(string password)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(password, Pattern);
    }
}