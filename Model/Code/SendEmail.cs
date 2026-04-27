using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Model.View;
using Model.Dao;
using System.Configuration;
using System.Net.Mail;


namespace Model.Code
{
    public class SendEmail
    {
        public void Send(string frommail, string tomail, string chude, string noidung)
        {
            System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "pro59.emailserver.vn";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                smtp.Credentials = new NetworkCredential("tin.lnt@pte.vn", "Tin@#$0508");
                smtp.Timeout = 20000;
            }
            try
            {
                smtp.Send(frommail, tomail, chude, noidung);
            }
            catch
            { }
        }
        public void Send(string username, string frommail, string tomail, string chude, string noidung)
        {
            try
            {
                bool OffMail = new UserDao().ViewDetail(username).OffMail;
                if (OffMail == false)
                {
                    System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                    {
                        smtp.Host = "pro59.emailserver.vn";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;
                        smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                        smtp.Credentials = new NetworkCredential("tin.lnt@pte.vn", "Tin@#$0508");
                        smtp.Timeout = 4000;
                    }

                        smtp.Send(frommail, tomail, chude, noidung);
                   
                }
            }
            catch 
            { }

        }

        public string SendEmailHTML(string toemail, string ccemail, string subject, string body)
        {
            try
            {
                // Create a new MailMessage object.
                MailMessage mailMessage = new MailMessage();
                MailAddress sender = new MailAddress("tin.lnt@pte.vn", "CORE SYSTEM");
                mailMessage.From = sender;
                mailMessage.To.Add(toemail);
                mailMessage.CC.Add(ccemail);
                mailMessage.Subject = subject;

                string chuky = new ConfigDao().GetInfo("EmailSignature1");
              
                mailMessage.Body = body + chuky;
                mailMessage.IsBodyHtml = true;
                SmtpClient smtpClient = new SmtpClient("pro59.emailserver.vn");
                smtpClient.Credentials = new NetworkCredential("tin.lnt@pte.vn", "Tin@#$0508");
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;

                smtpClient.Send(mailMessage);
                return "1. Gửi mail Thành Công TO: " + toemail + " .CC:" + ccemail;
            }
            catch { return "0. Gửi mail thất bại TO: "+toemail+" .CC:"+ccemail; }
        }


        public string sendOutlookInvitationViaICSFile(eAppointmentMail objApptEmail)
        {
            try
            {
                //Configuration config = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);
                //MailSettingsSectionGroup settings = (MailSettingsSectionGroup)config.GetSectionGroup("system.net/mailSettings");


                System.Net.Mail.SmtpClient sc = new System.Net.Mail.SmtpClient("pro59.emailserver.vn");

                System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();

                msg.From = new System.Net.Mail.MailAddress("system@pte.vn");
                msg.To.Add(new System.Net.Mail.MailAddress(objApptEmail.Email, objApptEmail.Name));
                msg.Subject = objApptEmail.Subject;
                msg.Body = objApptEmail.Body;
                msg.Headers.Add("Content-class", "urn:content-classes:calendarmessage");

                StringBuilder str = new StringBuilder();
                str.AppendLine("BEGIN:VCALENDAR");
                str.AppendLine("PRODID:-//Microsoft Corporation//Outlook 16.0 MIMEDIR//EN");
                str.AppendLine("VERSION:2.0");
                str.AppendLine("METHOD:REQUEST");
                str.AppendLine("X-MS-OLK-FORCEINSPECTOROPEN:TRUE");
                str.AppendLine("BEGIN:VTIMEZONE");
                str.AppendLine("TZID:SE Asia Standard Time");
                str.AppendLine("BEGIN:STANDARD");
                str.AppendLine("DTSTART:16010101T000000");
                str.AppendLine("TZOFFSETFROM:+0700");
                str.AppendLine("TZOFFSETTO:+0700");
                str.AppendLine("END:STANDARD");
                str.AppendLine("END:VTIMEZONE");
                str.AppendLine("BEGIN:VEVENT");
                str.AppendLine(string.Format("ATTENDEE;CN=\"{0}\";RSVP=TRUE:mailto:{1}", msg.To[0].DisplayName, msg.To[0].Address));
                str.AppendLine("CLASS:PUBLIC");
                str.AppendLine(string.Format("CREATED:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DESCRIPTION:{0}", objApptEmail.Body));
                str.AppendLine(string.Format("DTSTART:{0:yyyyMMddTHHmmssZ}", objApptEmail.StartDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DTSTAMP:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DTEND:{0:yyyyMMddTHHmmssZ}", objApptEmail.EndDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("LAST-MODIFIED:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("LOCATION:{0}", objApptEmail.Location));
                str.AppendLine("ORGANIZER;CN=system@pte.vn:mailto:system@pte.vn");
                str.AppendLine("PRIORITY:5");
                str.AppendLine("SEQUENCE:0");
                str.AppendLine(string.Format("SUMMARY;LANGUAGE=en-us:{0}", objApptEmail.Subject));
                str.AppendLine("TRANSP:OPAQUE");
                str.AppendLine(string.Format("UID:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine("X-ALT-DESC;FMTTYPE=text/html:<html xmlns:v='urn:schemas-microsoft-com:vml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns:m='http://schemas.microsoft.com/office/2004/12/omml' xmlns='http://www.w3.org/TR/REC-html40'><head><meta http-equiv=Content-Type content='text/html ; charset=utf-8'><meta name=Generator content='Microsoft Word 15 (filtered medium)'><style></head><body lang=EN-US link='#0563C1' vlink='#954F72'><div class=WordSection1>"+objApptEmail.Body+"</div></body></html>");

                str.AppendLine("X-MICROSOFT-CDO-BUSYSTATUS:TENTATIVE");
                str.AppendLine("X-MICROSOFT-CDO-IMPORTANCE:1");
                str.AppendLine("X-MICROSOFT-CDO-INTENDEDSTATUS:BUSY");
                str.AppendLine("X-MICROSOFT-DISALLOW-COUNTER:FALSE");
                str.AppendLine("X-MS-OLK-AUTOSTARTCHECK:FALSE");
                str.AppendLine("X-MS-OLK-CONFTYPE:0");
                str.AppendLine("BEGIN:VALARM");
                str.AppendLine("TRIGGER:-PT15M");
                str.AppendLine("ACTION:DISPLAY");
                str.AppendLine("DESCRIPTION:Reminder");
                str.AppendLine("END:VALARM");
                str.AppendLine("END:VEVENT");
                str.AppendLine("END:VCALENDAR");               


                System.Net.Mime.ContentType ct = new System.Net.Mime.ContentType("text/calendar");
                ct.Parameters.Add("method", "REQUEST");
                System.Net.Mail.AlternateView avCal = System.Net.Mail.AlternateView.CreateAlternateViewFromString(str.ToString(), ct);
                msg.AlternateViews.Add(avCal);
                NetworkCredential nc = new NetworkCredential("system@pte.vn", "A554834876");
                sc.Port = 587;
                sc.EnableSsl = true;
                sc.Credentials = nc;
                try
                {
                    sc.Send(msg);
                    return "Success";
                }
                catch
                {
                    return "Fail";
                }
            }
            catch { }
            return string.Empty;
        }
        public string sendOutlookMeeting(meetingMail objApptEmail)
        {
            try
            {
                System.Net.Mail.SmtpClient sc = new System.Net.Mail.SmtpClient("pro59.emailserver.vn");
                System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
                msg.From = new System.Net.Mail.MailAddress("tin.lnt@pte.vn");
                msg.To.Add(new System.Net.Mail.MailAddress(objApptEmail.Email, objApptEmail.Name));
                msg.Subject = objApptEmail.Subject;
                msg.Body = objApptEmail.Body;
                msg.Headers.Add("Content-class", "urn:content-classes:calendarmessage");

                StringBuilder str = new StringBuilder();
                str.AppendLine("BEGIN:VCALENDAR");
                str.AppendLine("PRODID:-//Microsoft Corporation//Outlook 16.0 MIMEDIR//EN");
                str.AppendLine("VERSION:2.0");             
                str.AppendLine("METHOD:" + objApptEmail.Method);
                str.AppendLine("X-MS-OLK-FORCEINSPECTOROPEN:TRUE");
                str.AppendLine("BEGIN:VTIMEZONE");
                str.AppendLine("TZID:SE Asia Standard Time");
                str.AppendLine("BEGIN:STANDARD");
                str.AppendLine("DTSTART:16010101T000000");
                str.AppendLine("TZOFFSETFROM:+0700");
                str.AppendLine("TZOFFSETTO:+0700");
                str.AppendLine("END:STANDARD");
                str.AppendLine("END:VTIMEZONE");
                str.AppendLine("BEGIN:VEVENT");
                str.AppendLine(string.Format("ATTENDEE;CN=\"{0}\";RSVP=TRUE:mailto:{1}", msg.To[0].DisplayName, msg.To[0].Address));
                str.AppendLine("CLASS:PUBLIC");
                str.AppendLine(string.Format("CREATED:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DESCRIPTION:{0}", objApptEmail.Body));
                str.AppendLine(string.Format("DTSTART:{0:yyyyMMddTHHmmssZ}", objApptEmail.StartDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DTSTAMP:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("DTEND:{0:yyyyMMddTHHmmssZ}", objApptEmail.EndDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("LAST-MODIFIED:{0:yyyyMMddTHHmmssZ}", DateTime.Now.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z")));
                str.AppendLine(string.Format("LOCATION:{0}", objApptEmail.Location));
                str.AppendLine("ORGANIZER;CN=system@pte.vn:mailto:system@pte.vn");
                str.AppendLine("PRIORITY:5");
                str.AppendLine("SEQUENCE:0");
                str.AppendLine(string.Format("SUMMARY;LANGUAGE=en-us:{0}", objApptEmail.Subject));
                str.AppendLine("TRANSP:OPAQUE");
                str.AppendLine("UID:"+objApptEmail.UID);
                str.AppendLine("X-ALT-DESC;FMTTYPE=text/html:<html xmlns:v='urn:schemas-microsoft-com:vml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns:m='http://schemas.microsoft.com/office/2004/12/omml' xmlns='http://www.w3.org/TR/REC-html40'><head><meta http-equiv=Content-Type content='text/html ; charset=utf-8'><meta name=Generator content='Microsoft Word 15 (filtered medium)'><style></head><body lang=EN-US link='#0563C1' vlink='#954F72'><div class=WordSection1>" + objApptEmail.Body + "</div></body></html>");

                str.AppendLine("X-MICROSOFT-CDO-BUSYSTATUS:TENTATIVE");
                str.AppendLine("X-MICROSOFT-CDO-IMPORTANCE:1");
                str.AppendLine("X-MICROSOFT-CDO-INTENDEDSTATUS:BUSY");
                str.AppendLine("X-MICROSOFT-DISALLOW-COUNTER:FALSE");
                str.AppendLine("X-MS-OLK-AUTOSTARTCHECK:FALSE");
                str.AppendLine("X-MS-OLK-CONFTYPE:0");
                str.AppendLine("BEGIN:VALARM");
                str.AppendLine("TRIGGER:-PT15M");
                str.AppendLine("ACTION:DISPLAY");
                str.AppendLine("DESCRIPTION:Reminder");
                str.AppendLine("END:VALARM");
                str.AppendLine("END:VEVENT");
                str.AppendLine("END:VCALENDAR");


                System.Net.Mime.ContentType ct = new System.Net.Mime.ContentType("text/calendar");
                ct.Parameters.Add("method", objApptEmail.Method);
                System.Net.Mail.AlternateView avCal = System.Net.Mail.AlternateView.CreateAlternateViewFromString(str.ToString(), ct);
                msg.AlternateViews.Add(avCal);
                NetworkCredential nc = new NetworkCredential("tin.lnt@pte.vn", "Tin@#$0508");
                sc.Port = 587;
                sc.EnableSsl = true;
                sc.Credentials = nc;
                try
                {
                    sc.Send(msg);
                    return "Success";
                }
                catch
                {
                    return "Fail";
                }
            }
            catch { }
            return string.Empty;
        }
    }
}
