namespace Portfolio.Services;

public sealed class EmailSettings
{
    public string SmtpHost { get; init; } = "smtp.gmail.com";
    public int    SmtpPort { get; init; } = 587;
    public string From     { get; init; } = string.Empty;
    public string To       { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
