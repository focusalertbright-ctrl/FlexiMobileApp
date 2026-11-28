using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text.Json;

namespace Manishee.Web.Printing;

/// <summary>
/// Where the desktop sends from (WhatsAppService: Graph API v23.0; EmailService: Gmail SMTP 587 with SSL). Settings section
/// "Sending"; the defaults are the desktop's.
/// </summary>
public sealed class SendOptions
{
    public string GraphApiBase { get; set; } = "https://graph.facebook.com/v23.0";
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
}

/// <summary>What goes into the message: the document number, its net amount and the company name (Report.btn_send_Click).</summary>
public sealed record SendDocument(byte[] Pdf, string FileName, string InvoiceNumber, string Amount, string CompanyName);

/// <summary>A send's outcome; <see cref="Error"/> is the reason when it failed.</summary>
public sealed record SendOutcome(bool Ok, string? Error = null);

/// <summary>
/// The desktop's two senders (WhatsAppService, EmailService): a voucher's PDF to a WhatsApp number through Meta's template
/// "manishee_invoice" ({{1}} number, {{2}} amount, {{3}} company; the PDF as the document header), or by email from the voucher
/// type's Gmail account.
/// </summary>
public sealed class VoucherSender(HttpClient http, Microsoft.Extensions.Options.IOptions<SendOptions> options, ILogger<VoucherSender> logger)
{
    /// <summary>WhatsAppService.TemplateName / TemplateLanguage: must match the template approved in Meta WhatsApp Manager.</summary>
    public const string TemplateName = "manishee_invoice";
    public const string TemplateLanguage = "en_US";

    /// <summary>WhatsAppService.FormatPhoneNumber: "+", spaces, "-", "(" and ")" removed.</summary>
    public static string FormatPhone(string phone) =>
        phone.Replace("+", "").Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim();

    /// <summary>The template message SendTemplateDocument posts (exposed for tests).</summary>
    public static object TemplateMessage(string phone, string mediaId, SendDocument doc) => new
    {
        messaging_product = "whatsapp",
        to = phone,
        type = "template",
        template = new
        {
            name = TemplateName,
            language = new { code = TemplateLanguage },
            components = new object[]
            {
                new { type = "header", parameters = new object[] { new { type = "document", document = new { id = mediaId, filename = doc.FileName } } } },
                new
                {
                    type = "body",
                    parameters = new object[]
                    {
                        new { type = "text", text = doc.InvoiceNumber },
                        new { type = "text", text = doc.Amount },
                        new { type = "text", text = doc.CompanyName }
                    }
                }
            }
        }
    };

    public async Task<SendOutcome> WhatsAppAsync(string token, string phoneNumberId, string phone, SendDocument doc, CancellationToken ct)
    {
        // SendPdf's checks.
        phone = FormatPhone(phone);
        if (phone.Length == 0)
            return new(false, "Invalid phone number.");
        if (doc.InvoiceNumber.Length == 0 || doc.Amount.Length == 0 || doc.CompanyName.Length == 0)
            return new(false, "The document number, amount or company name is empty.");
        var api = options.Value.GraphApiBase.TrimEnd('/');
        try
        {
            // 1. Upload the PDF (multipart: file + messaging_product) and take the media id.
            using var upload = new HttpRequestMessage(HttpMethod.Post, $"{api}/{Uri.EscapeDataString(phoneNumberId)}/media");
            upload.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var form = new MultipartFormDataContent();
            var file = new ByteArrayContent(doc.Pdf);
            file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(file, "file", doc.FileName);
            form.Add(new StringContent("whatsapp"), "messaging_product");
            upload.Content = form;
            using var uploaded = await http.SendAsync(upload, ct);
            var uploadBody = await uploaded.Content.ReadAsStringAsync(ct);
            if (!uploaded.IsSuccessStatusCode)
                return Failed("PDF upload failed", uploaded.StatusCode, uploadBody);
            var mediaId = JsonDocument.Parse(uploadBody).RootElement.TryGetProperty("id", out var id) ? id.GetString() : null;
            if (string.IsNullOrWhiteSpace(mediaId))
                return new(false, "Media ID was not returned.");

            // 2. The template message with the PDF as its header.
            using var send = new HttpRequestMessage(HttpMethod.Post, $"{api}/{Uri.EscapeDataString(phoneNumberId)}/messages");
            send.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            send.Content = JsonContent.Create(TemplateMessage(phone, mediaId, doc));
            using var sent = await http.SendAsync(send, ct);
            var sentBody = await sent.Content.ReadAsStringAsync(ct);
            // Accepted by Meta (delivery is reported to a webhook, which the desktop has none of either).
            return sent.IsSuccessStatusCode ? new(true) : Failed("Message failed", sent.StatusCode, sentBody);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "WhatsApp send of {Number} failed", doc.InvoiceNumber);
            return new(false, ex.Message);
        }
    }

    private SendOutcome Failed(string what, HttpStatusCode status, string body)
    {
        logger.LogWarning("WhatsApp {What}: HTTP {Status} {Body}", what, (int)status, body);
        // Meta's error message, when it gave one.
        string? message = null;
        try
        {
            if (JsonDocument.Parse(body).RootElement.TryGetProperty("error", out var e) && e.TryGetProperty("message", out var m))
                message = m.GetString();
        }
        catch (JsonException) { }
        return new(false, $"{what} (HTTP {(int)status}){(message is null ? "" : ": " + message)}");
    }

    /// <summary>EmailService.SendPdf: subject "Invoice {number}", the desktop's HTML body, the PDF attached.</summary>
    public static MailMessage EmailMessage(string from, string to, SendDocument doc)
    {
        var company = doc.CompanyName.Length > 0 ? doc.CompanyName : "Manishee Billing Software";
        string E(string s) => WebUtility.HtmlEncode(s);
        var mail = new MailMessage(new MailAddress(from), new MailAddress(to))
        {
            Subject = "Invoice " + doc.InvoiceNumber,
            IsBodyHtml = true,
            Body = "<html><body><p>Hello,</p>"
                + $"<p>Your invoice <b>{E(doc.InvoiceNumber)}</b> has been generated.</p>"
                + $"<p>Amount: <b>{E(doc.Amount)}</b></p>"
                + "<p>Please find the invoice PDF attached with this email.</p><br/>"
                + $"<p><b>{E(company)}</b><br/>Sales Team</p></body></html>"
        };
        mail.Attachments.Add(new Attachment(new MemoryStream(doc.Pdf), doc.FileName, "application/pdf"));
        return mail;
    }

    public async Task<SendOutcome> EmailAsync(string userName, string password, string to, SendDocument doc, CancellationToken ct)
    {
        if (doc.InvoiceNumber.Length == 0 || doc.Amount.Length == 0)
            return new(false, "The document number or amount is empty.");
        try
        {
            using var mail = EmailMessage(userName, to, doc);
            using var smtp = new SmtpClient(options.Value.SmtpHost, options.Value.SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(userName, password)
            };
            await smtp.SendMailAsync(mail, ct);
            return new(true);
        }
        catch (Exception ex) when (ex is SmtpException or FormatException or InvalidOperationException or IOException)
        {
            logger.LogWarning(ex, "Email send of {Number} failed", doc.InvoiceNumber);
            return new(false, ex.Message);
        }
    }
}
