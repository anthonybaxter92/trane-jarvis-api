using JARVIS.Infrastructure.Mailing.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.Extensions
{
    public class SendEmailExtension
    {

        /// <summary>
        /// SendEmailWithAttachments
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<bool> SendEmailAsync(EmailDTO email)
        {
            using (var message = new MailMessage())
            {

                message.From = new MailAddress(email.UserAccount);
                foreach (var address in email.To.Split(","))
                    message.To.Add(new MailAddress(address.Trim(), email.FromDisplayName));

                message.IsBodyHtml = email.IsHtmlBody;
                message.Body = email.Body;
                message.Subject = email.Subject;

                using (var smtpClient = new SmtpClient())
                {

                    smtpClient.Port = email.Port;
                    smtpClient.Host = email.ServerSMTP;
                    smtpClient.EnableSsl = email.EnableSSL;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new System.Net.NetworkCredential(email.UserAccount, email.PasswordAccount);



                    await smtpClient.SendMailAsync(message);
                }
            }
            return true;
            
        }

        /// <summary>
        /// SendEmailWithAttachments
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<bool> SendEmailWithAttachments(EmailDTO email)
        {
                using (var message = new MailMessage())
                {

                    message.From = new MailAddress(email.UserAccount);
                    foreach (var address in email.To.Split(","))
                        message.To.Add(new MailAddress(address.Trim(), email.FromDisplayName));
                    message.IsBodyHtml = email.IsHtmlBody;
                    message.Body = email.Body;
                    message.Subject = email.Subject;

                    using (var smtpClient = new SmtpClient())
                    {

                        smtpClient.Port = email.Port;
                        smtpClient.Host = email.ServerSMTP;
                        smtpClient.EnableSsl = email.EnableSSL;
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.Credentials = new System.Net.NetworkCredential(email.UserAccount, email.PasswordAccount);


                        foreach (var attachment in email.Attachments)
                        {
                            
                                Attachment attach = new Attachment(attachment.AttachmentStream, attachment.AttachmentContentType);
                                attach.ContentDisposition.FileName = attachment.AttachmentName + "." + attachment.AttachmentExtension;
                                message.Attachments.Add(attach);
                            
                        }
                        await smtpClient.SendMailAsync(message);
                    }
                }
                return true;
            
        }
    }
}
