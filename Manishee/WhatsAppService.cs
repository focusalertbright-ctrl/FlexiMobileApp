

using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Manishee
{
    public class WhatsAppService
    {
        private readonly string accessToken;
        private readonly string phoneNumberId;

        private const string GraphApiVersion = "v23.0";

        // =========================================================
        // WHATSAPP TEMPLATE SETTINGS
        // =========================================================

        // This MUST exactly match the template name
        // created and approved in Meta WhatsApp Manager.
        private const string TemplateName = "manishee_invoice";

        // This MUST exactly match the template language.
        private const string TemplateLanguage = "en_US";


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public WhatsAppService(
            string accessToken,
            string phoneNumberId)
        {
            this.accessToken = accessToken;
            this.phoneNumberId = phoneNumberId;
        }


        // =========================================================
        // MAIN METHOD
        //
        // PDF
        //   ↓
        // Upload PDF to Meta
        //   ↓
        // Get Media ID
        //   ↓
        // Send WhatsApp Template
        //
        // Template parameters:
        //
        // {{1}} = Invoice Number
        // {{2}} = Amount
        // {{3}} = Software Name
        //
        // Fixed text:
        //
        // Sales Team
        //
        // PDF = Document Header
        // =========================================================

        public async Task<string> SendPdf(
            string customerPhone,
            string pdfFilePath,
            string invoiceNumber,
            string amount,
            string softwareName)
        {
            try
            {
                // -------------------------------------------------
                // 1. Validate phone
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(customerPhone))
                    return "FAILED: Customer phone number is empty.";


                // -------------------------------------------------
                // 2. Validate PDF
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(pdfFilePath))
                    return "FAILED: PDF path is empty.";

                if (!File.Exists(pdfFilePath))
                    return
                        "FAILED: PDF file not found:\r\n" +
                        pdfFilePath;


                // -------------------------------------------------
                // 3. Validate parameters
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(invoiceNumber))
                    return "FAILED: Invoice number is empty.";

                if (string.IsNullOrWhiteSpace(amount))
                    return "FAILED: Amount is empty.";

                if (string.IsNullOrWhiteSpace(softwareName))
                    return "FAILED: Software name is empty.";


                // -------------------------------------------------
                // 4. Format phone number
                // -------------------------------------------------

                string phone =
                    FormatPhoneNumber(customerPhone);

                if (string.IsNullOrWhiteSpace(phone))
                    return "FAILED: Invalid phone number.";


                // -------------------------------------------------
                // 5. Upload PDF to Meta
                // -------------------------------------------------

                string mediaId =
                    await UploadPdfToMeta(pdfFilePath);

                if (string.IsNullOrWhiteSpace(mediaId))
                    return
                        "FAILED: Media ID was not returned.";


                // -------------------------------------------------
                // 6. Get PDF filename
                // -------------------------------------------------

                string fileName =
                    Path.GetFileName(pdfFilePath);


                // -------------------------------------------------
                // 7. Send template message
                // -------------------------------------------------

                return await SendTemplateDocument(
                    phone,
                    mediaId,
                    fileName,
                    invoiceNumber,
                    amount,
                    softwareName);
            }
            catch (Exception ex)
            {
                return
                    "EXCEPTION\r\n\r\n" +
                    ex.ToString();
            }
        }


        // =========================================================
        // FORMAT PHONE NUMBER
        // =========================================================

        private string FormatPhoneNumber(string phone)
        {
            return phone
                .Replace("+", "")
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("(", "")
                .Replace(")", "")
                .Trim();
        }


        // =========================================================
        // UPLOAD PDF TO META
        // =========================================================

        private async Task<string> UploadPdfToMeta(
            string pdfFilePath)
        {
            string url =
                "https://graph.facebook.com/" +
                GraphApiVersion +
                "/" +
                phoneNumberId +
                "/media";


            using (HttpClient client = new HttpClient())
            {
                // -------------------------------------------------
                // Authorization
                // -------------------------------------------------

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        accessToken);


                // -------------------------------------------------
                // Read PDF
                // -------------------------------------------------

                byte[] pdfBytes =
                    File.ReadAllBytes(pdfFilePath);

                if (pdfBytes.Length == 0)
                    throw new Exception(
                        "PDF file is empty.");


                // -------------------------------------------------
                // Multipart form
                // -------------------------------------------------

                using (MultipartFormDataContent form =
                       new MultipartFormDataContent())
                {
                    ByteArrayContent pdfContent =
                        new ByteArrayContent(pdfBytes);


                    pdfContent.Headers.ContentType =
                        new MediaTypeHeaderValue(
                            "application/pdf");


                    // -------------------------------------------------
                    // PDF
                    // -------------------------------------------------

                    form.Add(
                        pdfContent,
                        "file",
                        Path.GetFileName(pdfFilePath));


                    // -------------------------------------------------
                    // WhatsApp product
                    // -------------------------------------------------

                    form.Add(
                        new StringContent("whatsapp"),
                        "messaging_product");


                    // -------------------------------------------------
                    // Upload
                    // -------------------------------------------------

                    HttpResponseMessage response =
                        await client.PostAsync(
                            url,
                            form);


                    string result =
                        await response.Content
                            .ReadAsStringAsync();


                    // -------------------------------------------------
                    // Debug
                    // -------------------------------------------------

                    System.Diagnostics.Debug.WriteLine(
                        "=================================================");

                    System.Diagnostics.Debug.WriteLine(
                        "META PDF UPLOAD RESPONSE:");

                    System.Diagnostics.Debug.WriteLine(
                        result);

                    System.Diagnostics.Debug.WriteLine(
                        "=================================================");


                    // -------------------------------------------------
                    // Check error
                    // -------------------------------------------------

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            "PDF upload failed.\r\n\r\n" +
                            "HTTP: " +
                            (int)response.StatusCode +
                            "\r\n\r\n" +
                            result);
                    }


                    // -------------------------------------------------
                    // Parse JSON
                    // -------------------------------------------------

                    JObject json =
                        JObject.Parse(result);


                    string mediaId =
                        json["id"]?.ToString();


                    if (string.IsNullOrWhiteSpace(mediaId))
                    {
                        throw new Exception(
                            "Media ID was not returned.\r\n\r\n" +
                            result);
                    }


                    return mediaId;
                }
            }
        }


        // =========================================================
        // SEND TEMPLATE + PDF
        // =========================================================

        private async Task<string> SendTemplateDocument(
            string phone,
            string mediaId,
            string fileName,
            string invoiceNumber,
            string amount,
            string softwareName)
        {
            string url =
                "https://graph.facebook.com/" +
                GraphApiVersion +
                "/" +
                phoneNumberId +
                "/messages";


            using (HttpClient client = new HttpClient())
            {
                // -------------------------------------------------
                // Authorization
                // -------------------------------------------------

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        accessToken);


                // =================================================
                // TEMPLATE MESSAGE
                // =================================================

                var data = new
                {
                    messaging_product = "whatsapp",

                    to = phone,

                    type = "template",

                    template = new
                    {
                        // -------------------------------------------------
                        // Meta template name
                        // -------------------------------------------------

                        name = TemplateName,


                        // -------------------------------------------------
                        // Template language
                        // -------------------------------------------------

                        language = new
                        {
                            code = TemplateLanguage
                        },


                        // -------------------------------------------------
                        // Template components
                        // -------------------------------------------------

                        components = new object[]
                        {
                            // =============================================
                            // DOCUMENT HEADER
                            // =============================================

                            new
                            {
                                type = "header",

                                parameters = new object[]
                                {
                                    new
                                    {
                                        type = "document",

                                        document = new
                                        {
                                            id = mediaId,

                                            filename = fileName
                                        }
                                    }
                                }
                            },


                            // =============================================
                            // BODY PARAMETERS
                            //
                            // {{1}} = Invoice Number
                            // {{2}} = Amount
                            // {{3}} = Software Name
                            // =============================================

                            new
                            {
                                type = "body",

                                parameters = new object[]
                                {
                                    new
                                    {
                                        type = "text",

                                        text = invoiceNumber
                                    },

                                    new
                                    {
                                        type = "text",

                                        text = amount
                                    },

                                    new
                                    {
                                        type = "text",

                                        text = softwareName
                                    }
                                }
                            }
                        }
                    }
                };


                // -------------------------------------------------
                // Convert to JSON
                // -------------------------------------------------

                string json =
                    JsonConvert.SerializeObject(
                        data,
                        Formatting.Indented);


                // -------------------------------------------------
                // Debug JSON
                // -------------------------------------------------

                System.Diagnostics.Debug.WriteLine(
                    "=================================================");

                System.Diagnostics.Debug.WriteLine(
                    "WHATSAPP TEMPLATE REQUEST:");

                System.Diagnostics.Debug.WriteLine(
                    json);

                System.Diagnostics.Debug.WriteLine(
                    "=================================================");


                // -------------------------------------------------
                // Send request
                // -------------------------------------------------

                using (StringContent content =
                       new StringContent(
                           json,
                           Encoding.UTF8,
                           "application/json"))
                {
                    HttpResponseMessage response =
                        await client.PostAsync(
                            url,
                            content);


                    string result =
                        await response.Content
                            .ReadAsStringAsync();


                    // -------------------------------------------------
                    // Debug response
                    // -------------------------------------------------

                    System.Diagnostics.Debug.WriteLine(
                        "=================================================");

                    System.Diagnostics.Debug.WriteLine(
                        "WHATSAPP TEMPLATE RESPONSE:");

                    System.Diagnostics.Debug.WriteLine(
                        result);

                    System.Diagnostics.Debug.WriteLine(
                        "=================================================");


                    // -------------------------------------------------
                    // API ERROR
                    // -------------------------------------------------

                    if (!response.IsSuccessStatusCode)
                    {
                        return
                            "FAILED\r\n\r\n" +
                            "HTTP: " +
                            (int)response.StatusCode +
                            "\r\n\r\n" +
                            result;
                    }


                    // -------------------------------------------------
                    // Parse response
                    // -------------------------------------------------

                    JObject obj =
                        JObject.Parse(result);


                    string messageId = "";


                    if (obj["messages"] != null &&
                        obj["messages"].HasValues)
                    {
                        messageId =
                            obj["messages"][0]["id"]
                                ?.ToString();
                    }


                    // -------------------------------------------------
                    // IMPORTANT
                    //
                    // This means Meta accepted the message.
                    // It does NOT yet mean "delivered".
                    // Delivery status should be received
                    // through your WhatsApp webhook.
                    // -------------------------------------------------

                    return
                        /*"SUCCESS\r\n\r\n" +

                        "MESSAGE ACCEPTED BY WHATSAPP\r\n\r\n" +

                        "Template:\r\n" +
                        TemplateName +
                        "\r\n\r\n" +

                        "File:\r\n" +
                        fileName +
                        "\r\n\r\n" +

                        "Media ID:\r\n" +
                        mediaId +
                        "\r\n\r\n" +

                        "Message ID:\r\n" +
                        messageId +
                        "\r\n\r\n" +

                        "Phone:\r\n" +
                        phone +
                        "\r\n\r\n" +

                        "Invoice:\r\n" +
                        invoiceNumber +
                        "\r\n\r\n" +

                        "Amount:\r\n" +
                        amount +
                        "\r\n\r\n" +

                        "Software:\r\n" +
                        softwareName;*/
                        "1";
                }
            }
        }
    }
}
