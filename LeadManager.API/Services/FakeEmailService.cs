namespace LeadManager.API.Services
{
    public interface IFakeEmailService
    {
        void SendEmail(string to, string subject, string body);
    }

    public class FakeEmailService : IFakeEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            System.IO.File.AppendAllText("email_log.txt",
                $"[ FAKE EMAIL] Para: {to}\nAssunto: {subject}\nCorpo: {body}\n------------------\n");
        }
    }
}
