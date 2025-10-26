namespace CartApp
{
    public interface IEmailSender
    {
        bool Send(string to, string subject, string body);
    }
}