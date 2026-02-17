using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Web;
using System.Text;
using System.Web.Mail;
using Koenig.Web.Models;
using System.Linq;
using System.Globalization;
using Koenig.Data;
using System.IO;
using System.Threading;
using System.Collections.Generic;

namespace Koenig.Web.Helpers
{
    public class MailUtility
    {
        public static bool SendMaitoUser(string From, string To, string Subject)
        {
            MailMessage email = new MailMessage();
            email.BodyFormat = MailFormat.Html;
            email.From = From;
            email.To = To;
            email.Subject = Subject;
            email.Priority = MailPriority.High;
            SmtpMail.SmtpServer = "LOCALHOST";
            email.Body = @"<html>
               <head></head>
                 <body>
    <table width='600' border='0' cellspacing='0' cellpadding='0' style='background:#f3f3f3; border:1px solid #e2e2e2;'>
      <tr>
        <td style='padding:0 20px;'>
           <table width='560' border='0' cellspacing='0' cellpadding='0' style='font-family:Arial, Helvetica, sans-serif;'>
              <tr>
                <td colspan='2' align='center' style='color:#196ece; padding:12px 0; font-size:15px; font-weight:bold; text-transform:uppercase; border-bottom:1px solid #e2e2e2'>Thank you for your enquiry</td>
              </tr>
                  <tr><td>&nbsp;</td></tr>
              <tr>
                    <td colspan='2' style='color:#414141; font-size:14px;'>&nbsp;</td>
             </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:12px;'>&nbsp;</td>
              </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:12px;'><strong><em>For Self-paced learning of Ever Growing niche courses. </em></strong><em>Please Visit &amp; Register Below</em></td>
              </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:14px;'>&nbsp;</td>
              </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:14px;'><a href='http://flipclass.koenig-solutions.com/'><img src='http://www.koenig-solutions.com/images/click-here.jpg' border='0' alt='Play Video' /></a></td>
             </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:12px; color:#f62e1f;'>&nbsp;</td>
              </tr>
              <tr>
                <td colspan='2' align='center' bgcolor='#ffffff' style='color:#414141; font-size:12px; color:#f62e1f;'><strong><em>Early Bird Free Registration...</em></strong></td>
              </tr>
              <tr>
                <td colspan='2' bgcolor='#ffffff' style='color:#414141; font-size:14px;'>&nbsp;</td>
              </tr>
              <tr>
                    <td colspan='2' style='color:#414141; font-size:14px;'>&nbsp;</td>
             </tr>
              <tr>
                <td colspan='2' style='color:#414141; font-size:14px;'><p> You will receive a reply within 24 hours, except on Saturdays, Sundays and holidays.
                 <br/><br/>Live chat with koenig agent<a href= 'https://www.koenig-solutions.com'>click now</a><br/>
                  Meanwhile, please view the following videos/articles:</p>
                  <p>Koenig Solutions  Review (Computer World UK): <br />
                  <a style='text-decoration:none; color:#196ece; font-size:12px;' target='_blank'
                  href='http://www.computerworlduk.com/news/careers/3421368/company-opens-large-offshore-it-training-centre-in-delhi/'>http://www.computerworlduk.com/news/careers/3421368/company-opens-large-offshore-it-training-centre-in-delhi/</a><br /><br />
                </p></td>
              </tr>
                    <tr><td>&nbsp;</td></tr>
              <tr>
                <td>
                  <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
                <td style='color:#414141; font-size:14px;'>Student Experience of Koenig Training (Delhi): <br />
                    <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=MF7Ga7LgepQ'>https://www.youtube.com/watch?v=MF7Ga7LgepQ</a>                </strong>            </td>
              </tr>
              <tr><td>&nbsp;</td></tr>
              <tr>
                <td>
                  <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
                <td style='color:#414141; font-size:14px;'>Koenig Campus (Delhi): <br />
                    <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='http://www.youtube.com/watch?v=tpmZQxn1YUc'>http://www.youtube.com/watch?v=tpmZQxn1YUc</a>                </strong>            </td>
              </tr>
              <tr><td>&nbsp;</td></tr>
                 <tr>
                <td>
                  <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
                <td style='color:#414141; font-size:14px;'>Koenig IT Boot Camp (Bangalore): <br />
                    <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=E_NPqjoTtlQ'>https://www.youtube.com/watch?v=E_NPqjoTtlQ</a>                </strong>            </td>
              </tr>
              <tr><td>&nbsp;</td></tr>
              <tr>
                <td>
                  <img src='http://www.koenig-solutions.com/images/video.gif' width='24' height='30' border='0' alt='Play Video' />            </td>
                <td style='color:#414141; font-size:14px;'>Koenig Training Centre (Dubai): <br />
                    <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.youtube.com/watch?v=FEmKlnbdjSA'>https://www.youtube.com/watch?v=FEmKlnbdjSA</a>                </strong>            </td>
              </tr>
              <tr><td>&nbsp;</td></tr>
              <tr>
                         <td colspan='2'>&nbsp;</td>
                      </tr>

               <tr>
                <td>
                    <img src='http://www.koenig-solutions.com/images/koenig-student-icon.jpg' width='31' height='20' border='0' alt='Koenig-students on facebook' />            </td>
                <td style='color:#414141; font-size:14px;'>
                    <strong><a style='text-decoration:none; color:#196ece' target='_blank' href='https://www.facebook.com/groups/74820793750/'>Meet Koenig Students on Facebook</a>                </strong>            </td>
              </tr>

               <tr>
                 <td colspan='2'>&nbsp;</td>
               </tr>
              <tr>
                  <td colspan='2' style='color:#196ece; font-size:14px; font-weight:bold; padding-bottom:10px;'>Koenig Campus</td>
              </tr>
    <tr>
                <td colspan='2'>
                  <table width='560' border='0' cellspacing='0' cellpadding='0'>
                      <tr>
                         <td colspan='2'>
                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                              <tr>
                                <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc2-s.jpg' /></td>
                                <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc11-s.jpg' /></td>
                                <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc4-s.jpg' /></td>
                                <td><img src='http://www.koenig-solutions.com/images/koenig-delhi/koenig-campus/kc5-s.jpg' /></td>
                              </tr>
                            </table>                    </td>
                      </tr>
                       <tr>
                         <td colspan='2'>&nbsp;</td>
                      </tr>
                </table>            </td>
              </tr>
               <tr>
                         <td colspan='2'>&nbsp;</td>
                      </tr>
                <tr>
                <td colspan='2' style='border-top:1px solid #e2e2e2;'>
                  <table width='560' border='0' cellspacing='0' cellpadding='0'>

                      <tr>
                        <td style='color:#414141; font-size:14px;' align='left'>
                        <strong style='text-transform:uppercase; font-size:12px; line-height:22px; font-family:Arial, Helvetica, sans-serif;'>Follow us at</strong><br />
                            <a href='http://www.facebook.com/KoenigSolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/fb.gif' width='32' height='31' border='0' alt='Facebook' /></a>
                            <a href='http://twitter.com/Koenigsolutions' target='_blank'><img src='http://www.koenig-solutions.com/images/twitter.gif' width='32' height='31' border='0' alt='Twitter' /></a>
                            <a href='http://www.linkedin.com/company/419519?trk=pro_other_cmpy' target='_blank'><img src='http://www.koenig-solutions.com/images/linkedin.gif' width='32' height='31' border='0' alt='Linkedin' /></a>
                            <a href='http://www.youtube.com/KoenigSol' target='_blank'><img src='http://www.koenig-solutions.com/images/youtube.gif' width='32' height='31' border='0' alt='Youtube' /></a>
                            <a href='http://blog.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/rss1.gif' width='32' height='31' border='0' alt='RSS' /></a>                    </td>
                        <td align='right'><a href='http://www.koenig-solutions.com/' target='_blank'><img src='http://www.koenig-solutions.com/images/koenig-solutions.gif'  border='0' alt='Koenig Solutions' /></a></td>
                      </tr>
                      <tr>
                         <td colspan='2'>&nbsp;</td>
                      </tr>
               </table>            
                  </td></tr></table></td></tr></table></body></html>";
            try
            {
                System.Web.Mail.SmtpMail.Send(email);

                return true;
            }
            catch
            {
                return false;
            }
        }


        public void visitorsChangeCurrency(string fromCurrency = "", string toCurrency = "", string Name = "", string email = "", string pageurl = "")
        {
            //TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            //try
            //{
            //    try { SmtpMail.SmtpServer = "LOCALHOST"; }
            //    catch { }
            //    try
            //    {
            //        try
            //        {
            //            pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
            //        }
            //        catch (Exception)
            //        {


            //        }
            //        MailMessage mail = new MailMessage();
            //        mail.To = "rohit.a@koenig-solutions.com;";
            //        mail.Cc = "aditya.sharma@koenig-solutions.com;";
            //        mail.Bcc = "rajpal.yadav@koenig-solutions.com";
            //        mail.From = "info@koenig-solutions.com";
            //        mail.Subject = "Currency Change Alert";

            //        if (!string.IsNullOrEmpty(email))
            //        {
            //            mail.Body = @"<html>
            //                    <body>

            //                      <br/>Change Currency from website<br/>Name:- " + textInfo1.ToTitleCase(Name) + "<br/>Email:-" + email
            //                      + @"<br/>From Currency:-" + fromCurrency
            //                       + @"<br/>To Currency:-" + toCurrency
            //                        + @"<br/>Page Name:-" + pageurl
            //                      + @"<br/>Date Time:- " + DateTime.Now.ToString("dd-MM-yyyy hh: mm tt") + "<br/></body></html>";
            //        }
            //        else
            //        {
            //            mail.Body = @"<html>
            //                    <body>

            //                      <br/>Change Currency from website<br/>"
            //                        + @"<br/>From Currency:-" + fromCurrency
            //                       + @"<br/>To Currency:-" + toCurrency
            //                     + @"<br/>Page Name:-" + pageurl
            //                     + @"<br/>Date Time:- " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt") + "<br/></body></html>";
            //        }

            //        mail.BodyFormat = MailFormat.Html;
            //        SmtpMail.Send(mail);

            //    }
            //    catch
            //    {

            //    }

            //}
            //catch
            //{

            //}

        }

        //Done
        [Obsolete]
        public void EnquiryFormMail(EnquireFormModel model, string PageUrl = null)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            string body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Name + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Email + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.Phone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Course Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.CourseName + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + textInfo1.ToTitleCase(model.Country) + "</div></font></td></tr>";

            if (model.Country.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + model.City + "</div></font></td></tr>";
            }
            body = body + "<tr><td width='35%'><font class=td1>Time Zone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + model.TimeZone + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
            try
            {
                if (!string.IsNullOrEmpty(model.Remark))
                {
                    body = body + "<td><font class=td2><div align=justify>" + model.Remark + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }

            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";



            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage mail = new MailMessage();
                mail.To = model.Email;
                mail.Cc = "info@koenig-solutions.com";
                mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                mail.From = "info@koenig-solutions.com";
                mail.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                mail.Body = body;
                mail.BodyFormat = MailFormat.Html;
                //SmtpMail.Send(mail);

                EnquiryFormMail_v1(model.Email, mail.Subject, body);




                //------------------------------------
                //var _body = returnnewClientMail();
                //MailMessage m = new MailMessage();
                //m.To = model.Email;
                //m.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                //m.From = "info@koenig-solutions.com";
                //m.Subject = "Enquiry By : " + model.Name + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                //m.Body = _body;
                //m.BodyFormat = MailFormat.Html;
                ////SmtpMail.Send(m);
                //EnquiryFormMail_v2(model.Email, m.Subject, _body);
            }
            catch { }

        }
        public string returnnewClientMail()
        {
            string path = HttpContext.Current.Server.MapPath("~/EmailTemplate/ThankEnquiry.html");
            string EmailTemplate = System.IO.File.ReadAllText(path);
            return EmailTemplate;

        }

        public static void RASendEmail(string toEmail, string subject, string EmailBody, int EnqueryId)
        {

            Thread email = new Thread(delegate ()
            {
                var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = subject, ToEmail = toEmail, EnqueryId = EnqueryId, IsStatus = true, MailBody = EmailBody, ModifiedOn = DateTime.Now, EmailType = 2 };
                clsEnquiry.AddMailBody(dbMial);

               
            });

            email.IsBackground = true;
            email.Start();


        }


        //- No Changes Need/
        public static void send_email_toinfo(ReserveOneOnOneSetModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName; var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";
                    var TrainingType = "";
                    var Payment = "";
                    string remark = "";
                    string NoteWord = "";
                    string lointo = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }
                    if (!string.IsNullOrEmpty(model.Type))
                    {
                        TrainingMode = @"<br/>Training Type:-" + model.Type;
                    }
                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingType = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    if (!string.IsNullOrEmpty(model.DurationPerDay))
                    {
                        duration = @"<br/>Duration:-" + model.DurationPerDay + " Days";
                    }
                    DateRange = @"<br/>Dates:-" + model.DateRange;

                    if (!string.IsNullOrEmpty(model.EmployerName) && !string.IsNullOrEmpty(model.EmployerEmail))
                    {
                        NoteWord = "<br/>Please note that this is a corporate enquiry. Details highlighted below <br/>";
                        remark = remark + "<br/><b> Bill by Employer, EmployerName:-" + model.EmployerName + " EmployerEmail:-" + model.EmployerEmail + "</b>";
                    }

                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "(Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "(Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }

                        }

                    }

                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>" +
                                NoteWord + @"<br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)

                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                        //+ TrainingType + DateRange + "<br/>" + Payment + TrainingMode + duration
                                        + TrainingType + DateRange + TrainingMode + duration + remark
                                       + @"<br/>URL:- " + pageurl + lointo
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                 <body>" + NoteWord +
                                 @"<br/><br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   //+ TrainingMode + DateRange + "<br/>" + Payment + TrainingMode + duration
                                   + TrainingMode + DateRange + TrainingMode + duration + remark
                                     + @"<br/>URL:- " + pageurl + lointo
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        // SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }




                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        //Done
        public static void send_email_toinfo_forTrialClassILO(RequestTrialClassILOModel model, String country, String City, string pageurl)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    MailMessage mail = new MailMessage();
                    //mail.To = model.Email;
                    mail.To = "info@koenig-solutions.com;";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "A Demo Class Request";
                    try
                    {
                        if (model.Country.ToLower().Equals("india"))
                        {

                            mail.Body = @"<html>
                                <body> <br/> <b>Following client filled the form for demo but did not submit .You might want to contact him/her for the same:</b> <br/><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                            + @"<br/>Country:-" + country
                                            + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                            + @"<br/>Course:-" + model.CourseName
                                            + @"<br/>Training Mode:-" + "ILO"
                                             + @"<br/>URL:- " + pageurl
                                            + @"</body>
                                   </html>";
                        }
                        else
                        {
                            mail.Body = @"<html>
                                <body> <br/> <b>Following client filled the form for demo but did not submit .You might want to contact him/her for the same</b><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email
                                           + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                           + @"<br/>Course:-" + model.CourseName
                                           + @"<br/>Training Mode:-" + model.TrainingType
                                            + @"<br/>URL:- " + pageurl
                                           + @"</body>
                                   </html>";

                        }
                    }
                    catch
                    {


                    }

                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);
                    TrialClassILOEmail_v1(mail.To, mail.Subject, mail.Body);
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //- No Changes Need/
        public static void send_email_toinfo_forBookNow(BookNowModel model, String country, String City, string pageurl, int EnqueryId)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();


                    mail.To = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = "Incomplete Booking for " + model.CourseName;
                    mail.Subject = "A Possible Enquiry for" + model.CourseName;
                    //mail.Subject = "Incomplete";


                    var Duration = "";

                    if (model.Duration > 0)
                    {
                        if (model.DateType == "1")
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }
                        else
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }

                    }
                    //
                    //Following client filled the form for booking request but did not submit .You might want to contact him/her for the same:
                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>A visitor filled a form with following details, but did not submit, please contact them and ask if interested in the course"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + Duration
                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>A visitor filled a form with following details, but did not submit, please contact them and ask if interested in the course"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                     + Duration
                                     + @"</body>
                                   </html>";

                    }

                    mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);
                    var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                    clsEnquiry.AddMailBody(dbMial);



                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //- No Changes Need/
        public static void send_Mail_BookNow(BookNowModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                List<clsStudentDetails> st = new List<clsStudentDetails>();
                if (!string.IsNullOrEmpty(model.StudentDetail))
                {
                    st = string.IsNullOrEmpty(model.StudentDetail) ? new List<clsStudentDetails>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<clsStudentDetails>>(model.StudentDetail);
                }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Booking for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";
                    string remark = "";
                    string NoteWord = "";
                    string lointo = "";
                    string participant = "";
                    string listOfPersons = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }

                    if (!string.IsNullOrEmpty(model.StudentDetail))
                    {
                        participant = @"<br/><br/><br/> Participant Detail";
                        foreach (var item in st)
                        {
                            string city = "";
                            if (!string.IsNullOrEmpty(item.StudentCity))
                            {
                                city = @"<br/>City:- " + item.StudentCity;
                            }

                            participant = participant + @"<br/><br/>Name:-" + item.StudentName
                                                     + @"<br/>Email:- " + item.StudentEmail
                                                       + @"<br/>City:- " + item.StudentPhone
                                                       + @"<br/>Country:- " + item.StudentCountry + city;

                        }
                        listOfPersons = string.Join(",", st.Select(p => p.StudentEmail));
                    }
                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "(Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "(Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }

                        }

                    }

                    if (model.Duration > 0)
                    {
                        if (model.DateType == "1")
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }
                        else
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }

                    }

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }


                    if (!string.IsNullOrEmpty(model.EmployerName) && !string.IsNullOrEmpty(model.EmployerEmail))
                    {
                        NoteWord = "<br/>Please note that this is a corporate enquiry. Details highlighted below <br/>";
                        remark = remark + "<br/><b> Bill by Employer, EmployerName:-" + model.EmployerName + " EmployerEmail:-" + model.EmployerEmail + "</b>";
                    }

                    if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPublic")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Public</b>";
                    }
                    else if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPrivate")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Private</b>";
                    }
                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>" + NoteWord 
                                //@"<br/>We have Booked your course as follows " + Payment + ":"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                       + @"<br/>Vendor for Course:-" + model.VendorName
                                      + @"<br/>Course:-" + model.CourseName

                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + remark + participant + lointo
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                 <body>" + NoteWord  
                               //@"<br/>We have Booked your course as follows " + Payment + ":"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Vendor for Course:-" + model.VendorName
                                    + @"<br/>Course:-" + model.CourseName

                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate + remark + participant + lointo
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CcEmail = listOfPersons, CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }



                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void send_Mail_BookNowEnquire(BookNowModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Enquiry for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";
                    string remark = "";
                    string NoteWord = "";
                    string lointo = "";
                    string TrainingSchedule = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }
                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "(Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "(Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }

                        }

                    }

                    if (model.Duration > 0)
                    {
                        if (model.DateType == "1")
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }
                        else
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }

                    }

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }


                    if (!string.IsNullOrEmpty(model.EmployerName) && !string.IsNullOrEmpty(model.EmployerEmail))
                    {
                        NoteWord = "<br/>Please note that this is a corporate enquiry. Details highlighted below <br/>";
                        remark = remark + "<br/><b> Bill by Employer, EmployerName:-" + model.EmployerName + " EmployerEmail:-" + model.EmployerEmail + "</b>";
                    }

                    if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPublic")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Public</b>";
                    }
                    else if (!string.IsNullOrEmpty(model.ISPublicPrivate) && model.ISPublicPrivate == "IsPrivate")
                    {
                        remark = remark + "<br/><b>User Selected 1-on-1 Private</b>";
                    }
                    if (!string.IsNullOrEmpty(model.TrainingSheduleDate))
                    {
                        TrainingSchedule = @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate;
                    }
                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>" + NoteWord +
                                @"<br/>Enquiry:"
                                + @"<br/><br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                       + @"<br/>Vendor for Course:-" + model.VendorName
                                      + @"<br/>Course:-" + model.CourseName

                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + TrainingSchedule+remark + lointo
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                 <body>" + NoteWord +
                               @"<br/>We have Booked your course as follows " + Payment + ":"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Vendor for Course:-" + model.VendorName
                                    + @"<br/>Course:-" + model.CourseName

                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                  + TrainingSchedule  + remark + lointo
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."
                                    + @"</body>
                                   </html>";

                    }

                    EnquiryFormMail_v1(mail.To, mail.Subject, mail.Body);



                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        //- No Changes Need/
        public static void send_Mail_GroupTrainingBookNow(GroupTrainingBuyNowModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com;maitri.rana@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name "info@koenig-solutions.com"; + " wants to book seat for course " + model.CourseName;
                    mail.Subject = "Your Booking for " + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";

                    string lointo = "";
                    string PartiParticipantName = "";
                    string IsPaymentEmployer = "";
                    if (model.IsPaymentEmployer)
                    {
                        IsPaymentEmployer = @"<br/> I want to pay " + model.ChangeCurency + " " + model.PaymentEmployerAmount + " remaining will be paid later by my employer";
                    }
                    if (!string.IsNullOrEmpty(model.ParticipantName) && !string.IsNullOrEmpty(model.ParticipantEmail))
                    {
                        PartiParticipantName = @"<br/>Participant Name:- " + model.ParticipantName + "<br/>Participant Email:- " + model.ParticipantEmail;
                    }
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }

                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";

                    DateRange = @"<br/>Date:-" + model.DateRange;

                    // //<br/>We have Booked your course as follows:
                    // <br/>We have Booked your course as follows:     
                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                                         
                                  <br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                        + @"<br/>Vendor for Course:-" + model.VendorName
                                      + @"<br/>Course:-" + model.CourseName

                                      + DateRange + TrainingMode + duration + PartiParticipantName + IsPaymentEmployer
                                       + @"<br/>URL:- " + pageurl + lointo
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                                           
                                  <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Vendor for Course:-" + model.VendorName
                                    + @"<br/>Course:-" + model.CourseName

                                   + DateRange + TrainingMode + duration + PartiParticipantName + IsPaymentEmployer
                                     + @"<br/>URL:- " + pageurl + lointo
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }



                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void send_Mail_GroupTrainingEnquire(GroupTrainingBuyNowModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Your Enquiry for " + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";

                    string lointo = "";
                    string PartiParticipantName = "";
                    string IsPaymentEmployer = "";
                    string TrainingSchedule = "";
                    if (model.IsPaymentEmployer)
                    {
                        IsPaymentEmployer = @"<br/> I want to pay " + model.ChangeCurency + " " + model.PaymentEmployerAmount + " remaining will be paid later by my employer";
                    }
                    if (!string.IsNullOrEmpty(model.ParticipantName) && !string.IsNullOrEmpty(model.ParticipantEmail))
                    {
                        PartiParticipantName = @"<br/>Participant Name:- " + model.ParticipantName + "<br/>Participant Email:- " + model.ParticipantEmail;
                    }
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }

                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";



                    if (!string.IsNullOrEmpty(model.DateRange))
                    {
                        DateRange = @"<br/>" + model.DateRange;
                    }

                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>Enquiry:                                
                                  <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                        + @"<br/>Vendor for Course:-" + model.VendorName
                                      + @"<br/>Course:-" + model.CourseName

                                      + DateRange + TrainingMode + duration + PartiParticipantName + IsPaymentEmployer
                                       + @"<br/>URL:- " + pageurl + lointo
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                <br/>Enquiry:                                
                                  <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/><br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Vendor for Course:-" + model.VendorName
                                    + @"<br/>Course:-" + model.CourseName

                                   + DateRange + TrainingMode + duration + PartiParticipantName + IsPaymentEmployer
                                     + @"<br/>URL:- " + pageurl + lointo
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    EnquiryFormMail_v1(mail.To, mail.Subject, mail.Body);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void send_Mail_GroupTrainingBookNowPrep(GroupTrainingBuyNowModel model, String country, String City, string pageurl, int EnqueryId)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;

                    MailMessage mail = new MailMessage();


                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Your Booking for Lab Based Exam of" + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";


                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";




                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows:                                
                                  <br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>URL:- " + pageurl
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                <br/>We have Booked your course as follows:                                
                                  <br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + DateRange + TrainingMode + duration
                                     + @"<br/>URL:- " + pageurl
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;

                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }



                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        //- No Changes Need/
        public static void send_Mail_BuyNow(BuyNowModel model, String country, String City, string pageurl, int EnqueryId)
        {
            try
            {
                TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    MailMessage mail = new MailMessage();

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    //mail.To = "deepak.goel@koenig-solutions.com";
                    //mail.To = "rajpal.yadav@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    //mail.Bcc = "rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    //mail.Subject = model.Name + " wants to buy course: " + model.CourseName;
                    //  mail.Subject = "Thanks for your booking!";
                    mail.Subject = "Your Booking for " + model.CourseName;

                    var TrainingMode = "";
                    var Duration = "";
                    var Payment = "";

                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "(Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "(Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }

                        }

                    }

                    if (model.Duration > 0)
                    {
                        if (model.DateType == "1")
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }
                        else
                        {
                            Duration = @"<br/>Duration:-" + Convert.ToString(model.Duration * 8) + " Hours";
                        }

                    }

                    if (string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = "";
                    }
                    else
                    {
                        TrainingMode = @"<br/>Live Online:-" + model.TrainingType;

                    }

                    if (model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows " + Payment + ":"
                                + @"<br/><br/>Name:-" + textInfo1.ToTitleCase(model.Name)
                                 + @"<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                      + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      //+ @"<br/>Date:-" + model.DateRange
                                      + TrainingMode
                                      + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                      + Duration
                                      + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                      + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate
                                       + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."

                                      + @"</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                <br/>We have Booked your course as follows " + Payment + ":"
                                    + @"<br/><br/> Name:-" + textInfo1.ToTitleCase(model.Name)
                                    + @"<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                    //+ @"<br/>Date:-" + model.DateRange
                                    + TrainingMode
                                     + @"<br/>Training Type:-" + (model.TrainingWeekDateType == "1" ? "Week Days" : "Week End")
                                     + Duration
                                     + @"<br/>Training Hours:-" + (model.DateType == "1" ? "4 Hours/Day" : "8 Hours/Day")
                                    + @"<br/><br/>Training Schedule:-" + model.TrainingSheduleDate
                                     + @"<br/><br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries."
                                    + @"</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }



                }
                catch
                {

                }

            }
            catch
            {

            }


        }

        //- No Changes Need/
        public static void send_Mail_ScheduleBookYour(ReserveSetModel model, String country, String City, string pageurl, int EnqueryId)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }


                    MailMessage mail = new MailMessage();
                    // mail.To = "aditya.sharma@koenig-solutions.com";
                    //mail.To = "info@koenig-solutions.com";

                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    // mail.From = "sms@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName;
                    //mail.Subject = "Your interest in " + model.CourseName;


                    var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";


                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingMode = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    if (!string.IsNullOrEmpty(model.DurationPerDay))
                    {
                        duration = @"<br/>Duration:-" + model.DurationPerDay;
                    }
                    if (!string.IsNullOrEmpty(model.ILTTVTFee) && !string.IsNullOrEmpty(model.ILTTVTFeeType) && !string.IsNullOrEmpty(model.ILTTVTFeeCountry))
                    {
                        if (model.ILTTVTFeeType == "1")
                        {
                            TrainingMode = @"<br/>Training Mode:-Physical Training";
                        }
                        else
                        {
                            TrainingMode = @"<br/>Training Mode:-Virtual Training";
                        }
                    }
                    else
                    {
                        DateRange = @"<br/>Date:-" + model.DateRange;
                    }
                    //<br/>We have recorded your interest in following:                                
                    if (model.Country != null && model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + country

                                      + @"<br/>City:-" + model.City
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + DateRange + TrainingMode + duration
                                       + @"<br/>URL:- " + pageurl
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                
                                  <br/><br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + country
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + DateRange + TrainingMode + duration
                                     + @"<br/>URL:- " + pageurl
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        //SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }


                }
                catch
                {

                }

            }
            catch
            {

            }


        }

        //Done
        public static void careerPageMail(string Name = null, string PositionName = null, string Email = null, string Phone = null, string fileName = null, string LN = null)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {

                    MailMessage mail = new MailMessage();
                    mail.To = "career@koenig-solutions.com";
                    mail.Bcc = "rajpal.yadav@koenig-solutions.com;aditya.sharma@koenig-solutions.com;";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "New Application -" + PositionName;
                    string linkden = "";
                    if (!string.IsNullOrEmpty(fileName))
                    {

                        mail.Attachments.Add(new MailAttachment(HttpContext.Current.Server.MapPath("~/CourseContent/CandidateResume/" + fileName)));
                    }

                    if (!string.IsNullOrEmpty(LN))
                    {

                        linkden = @"<br/>Linkedin Profile: -" + LN;
                    }


                    mail.Body = @"<html>
                                <body>
                                
                                  <br/>Dear Team<br/><br/>" + textInfo1.ToTitleCase(Name) + "(Email:=" + Email + " and Phone Number:=" + Phone + ")" + " has applied for  " + PositionName
                                  + linkden + @"<br/>Date Time:- " + DateTime.Now.ToString("dd-MM-yyyy hh: mm tt") + "<br/><br/>Thanks & Regards <br/><br/>Koenig Solutions</ body></html>";

                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);
                    string path = "";
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        path = HttpContext.Current.Server.MapPath("~/CourseContent/CandidateResume/" + fileName);
                    }
                    careerPageMail_v1(mail.To, mail.Subject, mail.Body, path);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //Done
        public static void send_email_toinfo_forRequestWebinar(WebinarRequestModel model, String country, String City, string pageurl)
        {
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.TrimEnd('?') : pageurl;

                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com;";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Your Request for Webinar";
                    try
                    {
                        if (country != null && country.ToLower().Equals("india"))
                        {

                            mail.Body = @"<html>
                                <body> <br/> We have submitted your request for webinar for <b>Topic:- </b>" + model.Topic + " <b>Your Details:</b> <br/><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email + "<br/>Phone:-" + model.Phone
                                            + @"<br/>Country:-" + country
                                            + @"<br/>City:-" + textInfo1.ToTitleCase(model.City)
                                            + @"<br/>Remark:-" + model.Remark
                                            + @"<br/>You will be informed are a webinar schedule bookMark our webinar page. <a href='https://www.koenig-solutions.com/upcoming-webinars'>Click</a> webinar page as bookmark in his browser"
                                            + @"</body>
                                   </html>";
                        }
                        else
                        {
                            mail.Body = @"<html>
                                <body> <br/> We have submitted your request for webinar for <b>Topic:- </b>" + model.Topic + " <b>Your Details:</b> <br/><br/>Name:-" + model.Name + "<br/>Email:-" + model.Email + "<br/>Phone:-" + model.Phone
                                           + @"<br/>Country:-" + country
                                           + @"<br/>Remark:-" + model.Remark
                                           + @"<br/>You will be informed are a webinar schedule bookMark our webinar page. <a href='https://www.koenig-solutions.com/upcoming-webinars'>Click</a> webinar page as bookmark in his browser"
                                           + @"</body>
                                   </html>";

                        }
                    }
                    catch
                    {


                    }

                    mail.BodyFormat = MailFormat.Html;
                    // SmtpMail.Send(mail);

                    ForRequestWebinar(mail.To, mail.Subject, mail.Body);
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        public static void ExptionMail(Exception model, string pageurl)
        {
            try
            {
                Thread email = new Thread(delegate ()
                {
                    SessionHelper _sessionHelper = new SessionHelper();
                    String userName = _sessionHelper.AppSetting("UserEmail");
                    String password = _sessionHelper.AppSetting("Password");


                    pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.TrimEnd('?') : pageurl;


                    string Subject = "Exception on Course Page for KO Site";

                    string Body = @"<html>
                                <body> <br/>Message: " + model.Message + " <b><br/>InnerException:-" + model.InnerException + "<br/>StackTrace:-" + model.StackTrace
                                + @"<br/>Page Url:-" + pageurl
                                + @"</body></html>";
                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {


                        mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));

                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = Subject;
                        mail.Body = Body;

                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }

                });

                email.IsBackground = true;
                email.Start();



                try
                {
                    pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.TrimEnd('?') : pageurl;
                    TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
                    MailMessage mail = new MailMessage();
                    mail.To = "rajpal.yadav@koenig-solutions.com;";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Exception on Course Page";
                    mail.BodyFormat = MailFormat.Html;
                    mail.Body = @"<html>
                                <body> <br/>Message: " + model.Message + " <b><br/>InnerException:-" + model.InnerException + "<br/>StackTrace:-" + model.StackTrace
                                + @"<br/>Page Url:-" + pageurl
                                + @"</body></html>";
                    SmtpMail.Send(mail);
                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //- No Changes Need/
        public static void send_email_Vendortoinfo(VendorDateBookModel model, String country, String City, string pageurl, int EnqueryId, int SId)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = model.Name + " wants to book seat for course " + model.CourseName; var TrainingMode = "";
                    var duration = "";
                    var DateRange = "";
                    var TrainingType = "";
                    var Payment = "";
                    var Time = "";
                    if (!string.IsNullOrEmpty(model.Type))
                    {
                        TrainingMode = @"<br/>Training Type:-" + model.Type;
                    }
                    if (!string.IsNullOrEmpty(model.Time))
                    {
                        Time = @"<br/>Time:-" + model.Time + " (" + model.TimeZone + ")";
                    }
                    if (!string.IsNullOrEmpty(model.TrainingType))
                    {
                        TrainingType = @"<br/>Training Mode:-" + model.TrainingType;
                    }
                    if (model.Duration > 0)
                    {
                        duration = @"<br/>Duration:-" + Convert.ToString(model.Duration);
                    }
                    DateRange = @"<br/>Date:-" + model.DateRange;
                    if (!string.IsNullOrEmpty(model.PaymentType))
                    {
                        if (model.PaymentType1 == "SATV")
                        {
                            Payment = "(Using SATV";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & SATV Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }
                        }
                        else if (model.PaymentType1 == "CLC")
                        {
                            Payment = "(Using CLC";
                            if (!string.IsNullOrEmpty(model.CLCDetail))
                            {
                                Payment = Payment + " & CLC Details :- " + model.CLCDetail + ")";
                            }
                            else
                            {
                                Payment = Payment + ")";
                            }

                        }

                    }
                    string lointo = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for updates on your enquiry:"
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + model.Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }
                    if (model.Country != null && model.Country.ToLower().Equals("india"))
                    {
                        mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                      + @"<br/>Country:-" + textInfo1.ToTitleCase(country)

                                      + @"<br/>City:-" + model.City
                                     + @"<br/>Time Zone:-" + model.TimeZone
                                      + @"<br/>Contact Number:-" + model.Phone
                                      + @"<br/>Course:-" + model.CourseName
                                      + TrainingType + DateRange + Time + "<br/>" + Payment + TrainingMode + duration
                                       + @"<br/>URL:-" + pageurl + lointo
                                      + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";
                    }
                    else
                    {


                        mail.Body = @"<html>
                                <body>
                                
                                
                                  <br/><br/>Name:-" + model.Name
                                  + "<br/>Email:-" + model.Email
                                    + @"<br/>Country:-" + textInfo1.ToTitleCase(country)
                                    + @"<br/>Time Zone:-" + model.TimeZone
                                    + @"<br/>Contact Number:-" + model.Phone
                                    + @"<br/>Course:-" + model.CourseName
                                   + TrainingMode + DateRange + Time + "<br/>" + Payment + TrainingMode + duration
                                     + @"<br/>URL:-" + pageurl + lointo
                                    + @"<br/><br/>You will shortly be contacted by a Customer Success Manager to help with your queries.</body>
                                   </html>";

                    }

                    if (country != "93")
                    {
                        mail.BodyFormat = MailFormat.Html;
                        // SmtpMail.Send(mail);
                        var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = mail.Subject, ToEmail = mail.To, EnqueryId = EnqueryId, IsStatus = true, MailBody = mail.Body, ModifiedOn = DateTime.Now };
                        clsEnquiry.AddMailBody(dbMial);
                    }




                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //Done
        public static void send_email_for_FreelancerApplyNow(FreelancerTrainersModel model, string pageurl, string FileName)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = "fm@koenig-solutions.com";
                    mail.Cc = model.Email;
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Application for- " + model.CourseName + "  RequestId -" + model.RequestId;
                    mail.Attachments.Add(new MailAttachment(HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName)));
                    mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                 + "<br/>Email:-" + model.Email
                                 + @"<br/>Contact Number:-" + model.Phone
                                 + @"<br/>Skill:-" + model.Skill
                                 //+ @"<br/>Current Salary:-" + model.CurrentSalary
                                 //+ @"<br/>Expected Salary:-" + model.ExpectedSalary
                                 //+ @"<br/>Relevant Exp:-" + Convert.ToString(model.RelevantExp)+" Year"
                                 //+ @"<br/>Current Location:-" + model.CurrentLocation
                                 //+ @"<br/>Notice Period:-" + model.NoticePeriod                                 
                                 + @"<br/>Course:-" + model.CourseName
                                 + @"<br/>RequestId:-" + model.RequestId
                                 + @"<br/>URL:- " + pageurl
                                  + @"<br/><br/><br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                                   </html>";

                    mail.BodyFormat = MailFormat.Html;
                    //SmtpMail.Send(mail);

                    FreelancerApplyNow(mail.To, mail.Subject, mail.Body, FileName);




                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //Done
        [Obsolete]
        public static void send_email_for_FreelancerApply(TopFreelancerTrainersModel model, string pageurl, string FileName)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = "fm@koenig-solutions.com";
                    mail.Cc = model.Email;
                    mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                    mail.From = "info@koenig-solutions.com";
                    mail.Subject = "Freelancer Trainer Application";
                    mail.Attachments.Add(new MailAttachment(HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName)));
                    mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                 + "<br/>Email:-" + model.Email
                                 + @"<br/>Contact Number:-" + model.Phone
                                 + @"<br/>Skill:-" + model.Skill
                                 + @"<br/>Country:-" + model.Country
                                 + @"<br/>URL:- " + pageurl
                                  + @"<br/><br/><br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                                   </html>";

                    mail.BodyFormat = MailFormat.Html;
                    //   SmtpMail.Send(mail);

                    FreelancerApply(mail.To, mail.Subject, mail.Body, FileName);



                }
                catch
                {

                }

            }
            catch
            {

            }

        }

        //Done
        public static void SendEnqurymail(String PageUrl, String ClientName, String Email, String Phone, String countryname, String City, String remarks, string TimeZone = "", bool IsCallBack = false, string fileName = null)
        {
            if (string.IsNullOrEmpty(countryname))
            {
                countryname = SelectHelper.GetCountryName().ToLower();
            }
            try
            {
                PageUrl = !string.IsNullOrEmpty(PageUrl) ? PageUrl.Split('?').FirstOrDefault() : PageUrl;
            }
            catch (Exception)
            {


            }


            String body = "";

            body = body + "<html><style>.td1 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #31659B}.td2 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #B98B00}.t1 {  font-family:verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #000099}.t2 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #3399CC}.t3 {  font-family: verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-weight: bold; color: #FF9900}.t4 {  font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 12px; font-style: normal; font-weight: bold; color: #CC0000}</style>";
            body = body + "<body bgcolor='#FFFFFF' text='#000000' leftmargin='0' topmargin='0' marginwidth='0' marginheight='0'><table border=0 cellspacing=0 cellpadding=0 width=760 height=400><tr><td width=72></td></tr><td height=100% valign=top colspan=3><table border=1 cellspacing=0 cellpadding=5 align=center width=50% bordercolor='#000099'><tr><td align=center width='100%'><table border=0 cellspacing=0 cellpadding=5 align=center width='100%'><tr><td colspan=2 align=center><font face='Verdana, Arial' size=3><B>Enquiry</B></font></td></tr><tr>";
            body = body + "<tr><td width='35%'><font class=td1>Page Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + PageUrl + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Name</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + ClientName.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Email</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Email.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Phone</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + Phone.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
            body = body + "<tr><td width='35%'><font class=td1>Country</font></td>";
            body = body + "<td><font class=td2><div align=justify>" + countryname + "</div></font></td></tr>";

            if (countryname.ToLower().Equals("india"))
            {
                body = body + "<tr><td width='35%'><font class=td1>City</font></td>";
                body = body + "<td><font class=td2><div align=justify>" + City + "</div></font></td></tr>";
            }

            if (IsCallBack)
            {
                body = body + "<tr><td width='35%'><font class=td1>Is Call Back Request?</font></td>";
                body = body + "<td><font class=td2><div align=justify>Yes</div></font></td></tr>";
            }


            try
            {
                if (remarks != null)
                {
                    body = body + "<tr><td width='35%'><font class=td1>Remarks</font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + remarks.ToLower().Replace("select", "--select").Replace("insert", "--insert").Replace("delete", "--delete").Replace("update", "--update").Replace("sp_", "--sp_") + "</div></font></td></tr>";
                }
                else
                {
                    body = body + "<tr><td width='35%'><font class=td1></font></td>";
                    body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
                }
            }
            catch
            {
                body = body + "<td><font class=td2><div align=justify>" + " " + "</div></font></td></tr>";
            }
            body = body + "<TR><Td>&nbsp;</td></tr></table></td></tr></table></td></tr></table></body></html>";

            try { SmtpMail.SmtpServer = "LOCALHOST"; }
            catch { }
            try
            {
                MailMessage m1 = new MailMessage();

                if (!string.IsNullOrEmpty(fileName))
                {

                    m1.Attachments.Add(new MailAttachment(HttpContext.Current.Server.MapPath("~/CourseContent/CandidateResume/" + fileName)));
                }
                m1.From = "career@koenig-solutions.com;";
                m1.To = "career@koenig-solutions.com;";
                //m1.Cc = Email;                
                m1.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
                m1.Subject = "Enquiry By : " + ClientName + ", " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                m1.Body = body;
                m1.BodyFormat = MailFormat.Html;
                // SmtpMail.Send(m1);

                SendEnqurymail_v1(m1.To, m1.Subject, m1.Body);

            }
            catch { }


        }

        #region Azure Mail

        public static void EnquiryFormMail_v1(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
             {
                 SendEmail(toEmail, subject, EmailBody);
             });

            email.IsBackground = true;
            email.Start();

        }
        public static void EnquiryFormMail_v2(string toEmail, string subject, string EmailBody)
        {
            //mail.Cc = "info@koenig-solutions.com";
            //mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
            //mail.From = "info@koenig-solutions.com";


            //  String userName = "enquiry@koenig-solutions.com";
            //  String password = "K0enig@123";
            //  System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //  msg.To.Add(new System.Net.Mail.MailAddress(toEmail));

            //  msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            ////  msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //  msg.From = new System.Net.Mail.MailAddress(userName);
            //  msg.Subject = subject;
            //  msg.Body = EmailBody;
            //  msg.IsBodyHtml = true;
            //  System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //  client.Host = "smtp.office365.com";
            //  client.Credentials = new System.Net.NetworkCredential(userName, password);
            //  client.Port = 587;
            //  client.EnableSsl = true;
            //  client.Send(msg);

            //var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = subject, ToEmail = toEmail, EnqueryId = 0, IsStatus = true, MailBody = EmailBody, ModifiedOn = DateTime.Now };
            //clsEnquiry.AdNewdMailBody(dbMial);

            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void TrialClassILOEmail_v1(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            //var dbMial = new tblEnqueryMail() { CreatedOn = DateTime.Now, Subject = subject, ToEmail = toEmail, EnqueryId = 0, IsStatus = true, MailBody = EmailBody, ModifiedOn = DateTime.Now };
            //clsEnquiry.AdNewdMailBody(dbMial);

            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();

        }

        public static void careerPageMail_v1(string toEmail, string subject, string EmailBody, string path)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            //string path = HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName);

            Thread email = new Thread(delegate ()
            {
                SendAttachmentsEmail(toEmail, subject, EmailBody, path);
            });

            email.IsBackground = true;
            email.Start();

        }

        public static void ForRequestWebinar(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void FreelancerApplyNow(string toEmail, string subject, string EmailBody, string FileName)
        {

            string path = HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName);

            Thread email = new Thread(delegate ()
            {
                SendAttachmentsEmail(toEmail, subject, EmailBody, path);
            });

            email.IsBackground = true;
            email.Start();
        }

        [Obsolete]
        public static void FreelancerApply(string toEmail, string subject, string EmailBody, string FileName)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.Attachments.Add(new System.Net.Mail.Attachment(HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName)));
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            string path = HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName);

            Thread email = new Thread(delegate ()
            {
                SendAttachmentsEmail(toEmail, subject, EmailBody, path);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void SendEnqurymail_v1(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void WebinarEmail(string toEmail, string subject, string EmailBody)
        {
            //mail.Cc = "info@koenig-solutions.com";
            //mail.Bcc = "aditya.sharma@koenig-solutions.com;rajpal.yadav@koenig-solutions.com";
            //mail.From = "info@koenig-solutions.com";


            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
            //msg.To.Add(new System.Net.Mail.MailAddress(toEmail));
            //msg.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
            //msg.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));

            //msg.From = new System.Net.Mail.MailAddress(userName);
            //msg.Subject = subject;
            //msg.Body = EmailBody;
            //msg.IsBodyHtml = true;
            //System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);

            Thread email = new Thread(delegate ()
            {
                SendWebinarEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }
        #endregion
        private static void SendWebinarEmail(string toEmail, string subject, string EmailBody)
        {


            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");



            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }

        }
        private static void SendEmail(string toEmail, string subject, string EmailBody, string listOfPersons = "")
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";
            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");
            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                if (!string.IsNullOrEmpty(listOfPersons))
                {
                    var _listOfPersons = listOfPersons.Split(',');
                    foreach (var item in _listOfPersons)
                    {
                        mail.CC.Add(new System.Net.Mail.MailAddress(item));

                    }

                }

                mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com;maitri.rana@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }

        }
        private static void SendQbitTstEmail(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");
            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                //mail.CC.Add(new System.Net.Mail.MailAddress("Chandan.kumar@koenig-solutions.com"));
                //mail.Bcc.Add(new System.Net.Mail.MailAddress("rohit.a@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }

        }
        private static void SendAttachmentsEmail(string toEmail, string subject, string EmailBody, string FilePath)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                if (!string.IsNullOrEmpty(FilePath))
                {
                    mail.Attachments.Add(new System.Net.Mail.Attachment(FilePath));
                }
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }

        }

        public static void Thanksbooking(string toEmail, string subject, string EmailBody, string listOfPersons)
        {


            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody, listOfPersons);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void StudenEmailModules(string toEmail, string subject, string EmailBody)
        {


            Thread email = new Thread(delegate ()
            {
                StudenSendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }
        private static void StudenSendEmail(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }

        }
        public static void PaymentSendEmail(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void PaymentSendEmail2(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void PaymentSendEmail3(string toEmail, string subject, string EmailBody, string ccEmail)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                if (!string.IsNullOrEmpty(toEmail))
                {
                    if (toEmail.Contains(";"))
                    {
                        var _emails = toEmail.Split(';');
                        foreach (var item in _emails)
                        {
                            mail.To.Add(new System.Net.Mail.MailAddress(item));
                        }
                    }
                    else
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    }
                }
                if (!string.IsNullOrEmpty(ccEmail))
                {
                    if (ccEmail.Contains(";"))
                    {
                        var _emails = ccEmail.Split(';');
                        foreach (var item in _emails)
                        {
                            mail.CC.Add(new System.Net.Mail.MailAddress(item));
                        }
                    }
                    else
                    {
                        mail.CC.Add(new System.Net.Mail.MailAddress(toEmail));
                    }
                }

                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("vardaan.aggarwal@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void PaymentSendEmail4(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }

        public static void PaymentSendEmailException(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }
        public static void MicrosoftFundamentalsESISendEmail(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }
        public static void send_email_for_Ittrainer(ILTrainersModel model, string pageurl, string FileName)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = "career@koenig-solutions.com";
                    mail.Cc = model.Email;
                    mail.Subject = "Application for it-trainers";
                    //mail.Attachments.Add(new MailAttachment(HttpContext.Current.Server.MapPath("~/CourseContent/FreelancerTrainersResume/" + FileName)));
                    mail.Body = @"<html>
                                <body>
                                
                                  <br/>Name:-" + model.Name
                                 + "<br/>Email:-" + model.Email
                                 + @"<br/>Remark:-" + model.Remark
                                 + @"<br/>URL:- " + pageurl
                                  + @"<br/><br/><br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                                   </html>";

                    mail.BodyFormat = MailFormat.Html;


                    IttrainerApplyNow(mail.To, mail.Subject, mail.Body, FileName);




                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void send_email_for_training_plus(PlusTrainersModel model, string pageurl)
        {

            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }
                    MailMessage mail = new MailMessage();
                    mail.To = model.Email;
                    mail.Cc = "info@koenig-solutions.com";
                    mail.Subject = "Enquiry for Destination Training";
                    mail.Body = @"<html>
                                <body>                                
                                  Name:-" + model.Name
                                 + "<br/>Email:-" + model.Email
                                  + "<br/>Phone:-" + model.Phone
                                   + "<br/>Course Name:-" + model.CourseName
                                   + "<br/>Country:-" + model.Country
                                     + "<br/>City for training:-" + model.City
                                 + @"<br/>Remark:-" + model.Remark
                                 + @"<br/>URL:- " + pageurl
                                  + @"<br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                                   </html>";

                    mail.BodyFormat = MailFormat.Html;
                    Trainingplus(mail.To, mail.Subject, mail.Body);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void send_email_for_QbitTest(string Name, string Email, string Phone, string pageurl, int SId, string cname)
        {

            try
            {
                try { SmtpMail.SmtpServer = "LOCALHOST"; }
                catch { }
                try
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    {


                    }

                    string lointo = "";
                    if (SId > 0)
                    {
                        lointo = @"<br/><br/><br/>We recommend that you Log into LET (Learning Enhancement Tool), for taking more tests related to the course " + cname + "."
                                                + @"<br/><br/>Url: https://www.mykoenig.com/login"
                                                  + @"<br/>Login Id:- " + Email
                                                    + @"<br/>Password:- " + SId.ToString();
                    }

                    MailMessage mail = new MailMessage();
                    mail.To = "info@koenig-solutions.com";
                    //mail.Subject = "Email Submitted for Qubits Test Result";
                    //mail.Subject = "Login Information for Qubits";
                    //           <br/> We have created your login account in Qubits with following information :
                    mail.Subject = "Qubits Practice Test";
                    mail.Body = @"<html>
                                <body>       
                                <br/> We have created your login account with following information :
                                 <br/><br/>Name:-" + Name
                                 + "<br/>Email:-" + Email
                                 + "<br/>Phone:-" + Phone
                                 + @"<br/>URL:- " + pageurl + lointo
                                   + @"</html>";
                    //     + @"<br/><br/><br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                    mail.BodyFormat = MailFormat.Html;
                    QbitTest(Email, mail.Subject, mail.Body);

                }
                catch
                {

                }

            }
            catch
            {

            }

        }
        public static void Trainingplus(string toEmail, string subject, string EmailBody)
        {



            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }
        public static void QbitTest(string toEmail, string subject, string EmailBody)
        {



            Thread email = new Thread(delegate ()
            {
                SendQbitTstEmail(toEmail, subject, EmailBody);
            });

            email.IsBackground = true;
            email.Start();
        }
        public static void IttrainerApplyNow(string toEmail, string subject, string EmailBody, string FileName)
        {

            string path = HttpContext.Current.Server.MapPath("~/CourseContent/Ittrainer/" + FileName);

            Thread email = new Thread(delegate ()
            {
                SendAttachmentsEmail(toEmail, subject, EmailBody, path);
            });

            email.IsBackground = true;
            email.Start();
        }
        public static void send_email_for_apple_my_Byte(AppleMybyteModel model, string pageurl, string filePath)
        {

            try
            {
                Thread email = new Thread(delegate ()
                {
                    try
                    {
                        pageurl = !string.IsNullOrEmpty(pageurl) ? pageurl.Split('?').FirstOrDefault() : pageurl;
                    }
                    catch (Exception)
                    { }
                    string Body = @"<html>
                                <body>                                
                                  Name:-" + model.Name
                                    + "<br/>Email:-" + model.Email
                                     + "<br/>Phone:-" + model.Phone
                                      + "<br/>Country:-" + model.Country
                                    + @"<br/>Remark:-" + model.Remark
                                    + @"<br/>URL:- " + pageurl
                                     + @"<br/>Regards <br/>Koenig Solutions Pvt. Ltd.</body>
                                   </html>";

                    SessionHelper _sessionHelper = new SessionHelper();
                    String userName = _sessionHelper.AppSetting("UserEmail");
                    String password = _sessionHelper.AppSetting("Password");
                    using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                    {
                        mail.To.Add(new System.Net.Mail.MailAddress(model.Email));
                        mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                        mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                        mail.From = new System.Net.Mail.MailAddress(userName);
                        mail.Subject = "Application for My Byte";
                        mail.Body = Body;
                        mail.Attachments.Add(new System.Net.Mail.Attachment(filePath));
                        mail.IsBodyHtml = true;
                        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                        client.Host = "smtp.office365.com";
                        client.Credentials = new System.Net.NetworkCredential(userName, password);
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(mail);
                    }


                });

                email.IsBackground = true;
                email.Start();
            }
            catch
            {

            }
        }


        public static void SubscriptionEmail(string Semail, string url)
        {


            string Body = @"<html>
                                <body>
                                <br/><br/>  " + Semail + " subscribe the page."

                                      + "<br/><br/>Page Url: " + url
                                      + "<br/><br/>Thanks & Regards"
                                      + "<br/>Koenig Solutions"
                                  + @"</body>
                                   </html>";
            string subject = "AWS Discovery Subscription";
            string toEmail = "piyush.bhadouria@koenig-solutions.com";

            Thread email = new Thread(delegate ()
            {
                SendEmail(toEmail, subject, Body);
            });

            email.IsBackground = true;
            email.Start();
        }

        public static void QubitsShareMail(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {
                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("editor@qubits42.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }

        public static void ExceptionMailStrip(string toEmail, string subject, string EmailBody)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = subject;
                mail.Body = EmailBody;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void ExceptionMail(Exception ex)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                //mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = "Exception";
                mail.Body = "Message :" + ex.Message + "<br/> StackTrace :" + ex.StackTrace + "<br/> InnerException : " + ex.InnerException + "<br/> Source : " + ex.Source;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }

        public static void SCNotgeneratedMail(string Message)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                //mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = "SC Not generated Exception";
                mail.Body = "Message :" + Message;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }
        public static void RazorMail(string Message)
        {
            //String userName = "enquiry@koenig-solutions.com";
            //String password = "K0enig@123";

            SessionHelper _sessionHelper = new SessionHelper();
            String userName = _sessionHelper.AppSetting("UserEmail");
            String password = _sessionHelper.AppSetting("Password");

            using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
            {
                //mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                mail.From = new System.Net.Mail.MailAddress(userName);
                mail.Subject = "Razor Pay Track";
                mail.Body = "Message :" + Message;
                mail.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                client.Host = "smtp.office365.com";
                client.Credentials = new System.Net.NetworkCredential(userName, password);
                client.Port = 587;
                client.EnableSsl = true;
                client.Send(mail);
            }


        }
        public static void MailSecuredGetcertifie(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.To.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("piyush.bhadouria@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }
        public static void MailTechSkillingInitiative(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("gurpreet.kaur@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }
        public static void MailExamPrepOffer(string toEmail, string subject, string EmailBody)
        {

            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("piyush.bhadouria@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();
        }
        public static void AwsWeekEventSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void AwsWeekIndiaEventSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("nancy.sharma@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("dan@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void ESiIndiaSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("tarun.monga@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void ESiAWSSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {


                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void AzurefundamentalSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }

        public static void ESiIndiaSendEmailThanks(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void FlexiSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Flexi@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("p.g.sheshadri@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void QubitsSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Qubits@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("p.g.sheshadri@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void WebPaymentSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("info@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void SCFlexiSendEmail(string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress("Tejaji.Rabari@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("harnek.singh@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("Amol.Kale@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("courseware@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("dc@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("p.g.sheshadri@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void MasBusinessSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void EOFYNewSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("kunal.singh@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));

                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void EOFYSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void awswinterpricefreezeSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }

        public static void microsoftmcppSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void microsoftmcppSendEmailuk(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Gurpal.Bhogal@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void microsoftmcppSendEmailafrica(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("gurpreet.kaur@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }

        public static void microsoftmcppSendEmailme(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("gurpreet.kaur@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void VelocityDaySendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Shuganya.Sachdeva@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    // mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void VoucherPaymentConfirmation(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {



                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    //mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("manpreet.kaur@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("mohammad.muqtada@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void SendCondidateRegisterEmail(string toEmail, string subject, string EmailBody, string path)
        {

            Thread email = new Thread(delegate ()
            {
                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress("eeds@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("nidhi.kumra @koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("prachi.arora@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    if (!string.IsNullOrEmpty(path))
                    {
                        mail.Attachments.Add(new System.Net.Mail.Attachment(path));
                    }
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }

            });

            email.IsBackground = true;
            email.Start();

        }
        public static void AwsEmpowerSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Shuganya.Sachdeva@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    //  mail.Bcc.Add(new System.Net.Mail.MailAddress("aditya.sharma@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void AWSAccelerationProgramSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    mail.CC.Add(new System.Net.Mail.MailAddress("chris.tzalabiras@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void MicroTrainingSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    //mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    //mail.To.Add(new System.Net.Mail.MailAddress("ritu.chopra@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.To.Add(new System.Net.Mail.MailAddress("emily@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void ThanksMicroTrainingSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                //String userName = "enquiry@koenig-solutions.com";
                //String password = "K0enig@123";

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    //  mail.Bcc.Add(new System.Net.Mail.MailAddress("ritu.chopra@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("emily@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void gclWhatAppMail(string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {

                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = "Exption Mail";
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }
        public static void BTBSendEmail(string toEmail, string subject, string EmailBody)
        {
            Thread email = new Thread(delegate ()
            {


                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("avishek.singh@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }

        public static void PaymentFailureSend(string subject, string EmailBody, string to)
        {
            try
            {
                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {

                    mail.To.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("maitri.rana@koenig-solutions.com"));
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            }
            catch (Exception ex)
            {

            }



        }

        public static void CommanSendEmail(string toEmail, string subject, string EmailBody,int Type=0)
        {
            Thread email = new Thread(delegate ()
            {


                SessionHelper _sessionHelper = new SessionHelper();
                String userName = _sessionHelper.AppSetting("UserEmail");
                String password = _sessionHelper.AppSetting("Password");

                using (System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage())
                {
                    mail.To.Add(new System.Net.Mail.MailAddress(toEmail));
                    if(Type==1)
                    {
                        mail.CC.Add(new System.Net.Mail.MailAddress("Kunal.Singh@koenig-solutions.com"));
                    }
                   else if (Type == 2)
                    {
                        mail.CC.Add(new System.Net.Mail.MailAddress("Christopher.Gardiner@koenig-solutions.com"));
                    }
                    mail.Bcc.Add(new System.Net.Mail.MailAddress("rajpal.yadav@koenig-solutions.com"));                 
                    mail.From = new System.Net.Mail.MailAddress(userName);
                    mail.Subject = subject;
                    mail.Body = EmailBody;
                    mail.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
                    client.Host = "smtp.office365.com";
                    client.Credentials = new System.Net.NetworkCredential(userName, password);
                    client.Port = 587;
                    client.EnableSsl = true;
                    client.Send(mail);
                }
            });
            email.IsBackground = true;
            email.Start();
        }

        public static string ToProperCase(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(input.ToLower());
        }

    }
}