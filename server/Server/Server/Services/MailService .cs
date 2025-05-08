using Microsoft.Extensions.Options;
using Server.Models;

using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Org.BouncyCastle.Asn1.Pkcs;
namespace Server.Services
{
    public class MailService : IMailService
    {
       
            MailSettings Mail_Settings = null;
            public MailService(IOptions<MailSettings> options)
            {
                Mail_Settings = options.Value;
            }
            public bool SendMail(MailData Mail_Data)
            {
                try
                {

                //    MimeMessage email_Message = new MimeMessage();
                //    MailboxAddress email_From = new MailboxAddress(Mail_Settings.Name, Mail_Settings.EmailId);
                //    email_Message.From.Add(email_From);
                //    MailboxAddress email_To = new MailboxAddress(Mail_Data.EmailToName, Mail_Data.EmailToId);
                //    email_Message.To.Add(email_To);
                //    email_Message.Subject = Mail_Data.EmailSubject;
                //    BodyBuilder emailBodyBuilder = new BodyBuilder();
                //    emailBodyBuilder.TextBody = Mail_Data.EmailBody;
                //    email_Message.Body = emailBodyBuilder.ToMessageBody();
                //    //this is the SmtpClient class from the Mailkit.Net.Smtp namespace, not the System.Net.Mail one
                //    SmtpClient MailClient = new SmtpClient();
                //MailClient.Connect(Mail_Settings.Host, Mail_Settings.Port, Mail_Settings.UseSSL);


                //MailClient.Authenticate(Mail_Settings.EmailId, Mail_Settings.Password);
                //MailClient.Send(email_Message);
                //MailClient.Disconnect(true);
                //    MailClient.Dispose();
                //    return true;

                // יצירת ההודעה (MimeMessage)
                //MimeMessage emailMessage = new MimeMessage();
                //emailMessage.From.Add(new MailboxAddress(mailSettings.Name, mailSettings.EmailId));
                //emailMessage.To.Add(new MailboxAddress(mailData.EmailToName, mailData.EmailToId));
                //emailMessage.Subject = mailData.EmailSubject;

                //// יצירת גוף ההודעה
                //BodyBuilder emailBodyBuilder = new BodyBuilder();
                //emailBodyBuilder.TextBody = mailData.EmailBody;
                //emailMessage.Body = emailBodyBuilder.ToMessageBody();

                //// יצירת חיבור לשרת SMTP
                //using (SmtpClient client = new SmtpClient())
                //{
                //    // חיבור לשרת
                //    client.Connect(mailSettings.Host, mailSettings.Port, mailSettings.UseSSL ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls);

                //    // אימות עם שם משתמש וסיסמה
                //    client.Authenticate(mailSettings.EmailId, mailSettings.Password);

                //    // שליחת ההודעה
                //    client.Send(emailMessage);

                //    // ניתוק מהשרת
                //    client.Disconnect(true);
                //}

                return true;
            }
                catch (Exception ex)
                {
                    // Exception Details
                    return false;
                }
            }

     
    }

  
}
