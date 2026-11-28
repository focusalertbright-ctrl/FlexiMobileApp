using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Manishee
{
    public class EmailService
    {
        // =========================================================
        // SMTP SETTINGS
        // =========================================================

        private readonly string smtpHost;
        private readonly int smtpPort;
        private readonly string smtpUsername;
        private readonly string smtpPassword;
        private readonly string fromEmail;


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public EmailService(
            string smtpHost,
            int smtpPort,
            string smtpUsername,
            string smtpPassword,
            string fromEmail)
        {
            this.smtpHost = smtpHost;
            this.smtpPort = smtpPort;
            this.smtpUsername = smtpUsername;
            this.smtpPassword = smtpPassword;
            this.fromEmail = fromEmail;
        }


        // =========================================================
        // SEND PDF EMAIL
        // =========================================================

        public async Task<string> SendPdf(
            string customerEmail,
            string pdfFilePath,
            string invoiceNumber,
            string amount,
            string softwareName)
        {
            try
            {
                // -------------------------------------------------
                // 1. Validate customer email
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(customerEmail))
                {
                    return "FAILED: Customer email is empty.";
                }


                // -------------------------------------------------
                // 2. Validate PDF path
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(pdfFilePath))
                {
                    return "FAILED: PDF path is empty.";
                }


                // -------------------------------------------------
                // 3. Check PDF exists
                // -------------------------------------------------

                if (!File.Exists(pdfFilePath))
                {
                    return
                        "FAILED: PDF file not found.\r\n\r\n" +
                        pdfFilePath;
                }


                // -------------------------------------------------
                // 4. Validate invoice number
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(invoiceNumber))
                {
                    return "FAILED: Invoice number is empty.";
                }


                // -------------------------------------------------
                // 5. Validate amount
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(amount))
                {
                    return "FAILED: Amount is empty.";
                }


                // -------------------------------------------------
                // 6. Validate software name
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(softwareName))
                {
                    softwareName = "Manishee Billing Software";
                }


                // =================================================
                // CREATE EMAIL
                // =================================================

                using (MailMessage mail = new MailMessage())
                {
                    // -------------------------------------------------
                    // FROM
                    // -------------------------------------------------

                    mail.From = new MailAddress(fromEmail);


                    // -------------------------------------------------
                    // TO
                    // -------------------------------------------------

                    mail.To.Add(customerEmail);


                    // -------------------------------------------------
                    // SUBJECT
                    // -------------------------------------------------

                    mail.Subject =
                        "Invoice " + invoiceNumber;


                    // -------------------------------------------------
                    // HTML EMAIL
                    // -------------------------------------------------

                    mail.IsBodyHtml = true;


                    // -------------------------------------------------
                    // EMAIL BODY
                    // -------------------------------------------------

                    mail.Body =
                        "<html>" +
                        "<body>" +

                        "<p>Hello,</p>" +

                        "<p>" +
                        "Your invoice " +
                        "<b>" +
                        invoiceNumber +
                        "</b>" +
                        " has been generated." +
                        "</p>" +

                        "<p>" +
                        "Amount: " +
                        "<b>" +
                        amount +
                        "</b>" +
                        "</p>" +

                        "<p>" +
                        "Please find the invoice PDF attached with this email." +
                        "</p>" +

                        "<br/>" +

                        "<p>" +
                        "<b>" +
                        softwareName +
                        "</b>" +
                        "<br/>" +
                        "Sales Team" +
                        "</p>" +

                        "</body>" +
                        "</html>";


                    // =================================================
                    // PDF ATTACHMENT
                    // =================================================

                    Attachment attachment =
                        new Attachment(
                            pdfFilePath,
                            "application/pdf");

                    mail.Attachments.Add(attachment);


                    // =================================================
                    // SMTP
                    // =================================================

                    using (SmtpClient smtp =
                           new SmtpClient(
                               smtpHost,
                               smtpPort))
                    {
                        // -------------------------------------------------
                        // Gmail SSL
                        // -------------------------------------------------

                        smtp.EnableSsl = true;


                        // -------------------------------------------------
                        // Gmail Authentication
                        // -------------------------------------------------

                        smtp.Credentials =
                            new NetworkCredential(
                                smtpUsername,
                                smtpPassword);


                        // -------------------------------------------------
                        // Send
                        // -------------------------------------------------

                        await smtp.SendMailAsync(mail);
                    }
                }


                // =================================================
                // SUCCESS
                // =================================================

                return
                    /*"SUCCESS\r\n\r\n" +

                    "EMAIL SENT SUCCESSFULLY\r\n\r\n" +

                    "FROM:\r\n" +
                    fromEmail +
                    "\r\n\r\n" +

                    "TO:\r\n" +
                    customerEmail +
                    "\r\n\r\n" +

                    "Invoice:\r\n" +
                    invoiceNumber +
                    "\r\n\r\n" +

                    "Amount:\r\n" +
                    amount +
                    "\r\n\r\n" +

                    "PDF:\r\n" +
                    Path.GetFileName(pdfFilePath);*/
                    "1";
            }
            catch (SmtpException ex)
            {
                return
                    "SMTP ERROR\r\n\r\n" +
                    ex.ToString();
            }
            catch (Exception ex)
            {
                return
                    "EXCEPTION\r\n\r\n" +
                    ex.ToString();
            }
        }
    }
}
