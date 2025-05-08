using Server.Models;

namespace Server.Services
{
    public interface IMailService
    {

        bool SendMail(MailData Mail_Data);
           
        
    }
}
