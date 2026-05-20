namespace Portfolio.Services;

public interface IEmailService
{
    Task SendContactAsync(string name, string fromEmail, string message);
}
