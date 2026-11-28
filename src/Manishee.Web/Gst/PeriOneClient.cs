using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Manishee.Web.Gst;

/// <summary>
/// The PeriOne GSP account the e-invoice / e-way bill requests use (desktop PeriOneEInvoiceService). The desktop keeps these
/// in its source; the web reads them from configuration ("PeriOne" section: user-secrets or environment variables, never
/// appsettings). BaseUrl defaults to the desktop's sandbox.
/// </summary>
public sealed class PeriOneOptions
{
    public string BaseUrl { get; set; } = "https://staging.perione.in";
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string IpAddress { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string Gstin { get; set; } = "";

    /// <summary>
    /// The e-way bill API's login (its own authenticate), when it differs from the e-invoice one (the NIC e-way bill API
    /// user); empty uses Username / Password.
    /// </summary>
    public string EwbUsername { get; set; } = "";
    public string EwbPassword { get; set; } = "";

    public bool Configured => new[] { Email, Username, Password, ClientId, ClientSecret, Gstin }.All(v => !string.IsNullOrWhiteSpace(v));
}

/// <summary>A GSP answer: the "data" object when status_cd is "1", else the error text (status_desc).</summary>
public sealed record PeriOneResult(bool Ok, JsonNode? Data, string Error, string Raw);

/// <summary>PeriOneEInvoiceService: authenticate, GSTIN details, generate / cancel the IRN and the e-way bill.</summary>
public sealed class PeriOneClient(HttpClient http, Microsoft.Extensions.Options.IOptions<PeriOneOptions> options)
{
    private string authToken = "";
    private PeriOneOptions O => options.Value;
    private string Url(string type) => $"{O.BaseUrl.TrimEnd('/')}/einvoice/type/{type}/version/V1_03?email={Uri.EscapeDataString(O.Email)}";

    private HttpRequestMessage Request(HttpMethod method, string url, bool withToken = true)
    {
        var request = new HttpRequestMessage(method, url);
        if (!withToken)
        {
            request.Headers.Add("username", O.Username);
            request.Headers.Add("password", O.Password);
        }
        request.Headers.Add("ip_address", O.IpAddress);
        request.Headers.Add("client_id", O.ClientId);
        request.Headers.Add("client_secret", O.ClientSecret);
        if (withToken)
        {
            request.Headers.Add("username", O.Username);
            request.Headers.Add("auth-token", authToken);
        }
        request.Headers.Add("gstin", O.Gstin);
        return request;
    }

    /// <summary>Authenticate: status_cd "Success" with data.AuthToken.</summary>
    public async Task AuthenticateAsync(CancellationToken ct)
    {
        using var request = Request(HttpMethod.Get, $"{O.BaseUrl.TrimEnd('/')}/einvoice/authenticate?email={Uri.EscapeDataString(O.Email)}", withToken: false);
        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        response.EnsureSuccessStatusCode();
        var json = JsonNode.Parse(body);
        if (json?["status_cd"]?.ToString() != "Success")
            throw new InvalidOperationException("PeriOne Authentication Failed: " + body);
        authToken = json["data"]?["AuthToken"]?.ToString() ?? "";
        if (authToken.Length == 0)
            throw new InvalidOperationException("Authentication succeeded, but AuthToken was not returned.");
    }

    /// <summary>GetGstinDetails (GSTNDETAILS for the account's GSTIN); the desktop calls it before every request.</summary>
    public async Task GstinDetailsAsync(CancellationToken ct)
    {
        var url = $"{O.BaseUrl.TrimEnd('/')}/einvoice/type/GSTNDETAILS/version/V1_03?param1={Uri.EscapeDataString(O.Gstin)}&email={Uri.EscapeDataString(O.Email)}";
        using var request = Request(HttpMethod.Get, url);
        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Authenticate + GetGstinDetails, as each desktop request starts.</summary>
    public async Task StartAsync(CancellationToken ct)
    {
        await AuthenticateAsync(ct);
        await GstinDetailsAsync(ct);
    }

    public Task<PeriOneResult> GenerateIrnAsync(JsonObject payload, CancellationToken ct) => PostAsync("GENERATE", payload, ct);
    public Task<PeriOneResult> GenerateEwayBillAsync(JsonObject payload, CancellationToken ct) => PostAsync("GENERATE_EWAYBILL", payload, ct);

    /// <summary>CancelIrn: { Irn, CnlRsn, CnlRem }.</summary>
    public Task<PeriOneResult> CancelIrnAsync(string irn, string reason, string remarks, CancellationToken ct) =>
        PostAsync("CANCEL", new JsonObject { ["Irn"] = irn, ["CnlRsn"] = reason, ["CnlRem"] = remarks }, ct);

    // ---- The e-way bill API (PeriOne /ewaybillapi/v1.03, separate from the e-invoice API): GET authenticate with email,
    // username and password in the query, then each request with email in the query and the account headers, no auth token.

    private string EwbUrl(string path, string query = "") =>
        $"{O.BaseUrl.TrimEnd('/')}/ewaybillapi/v1.03/{path}?email={Uri.EscapeDataString(O.Email)}{query}";

    private HttpRequestMessage EwbRequest(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("ip_address", O.IpAddress);
        request.Headers.Add("client_id", O.ClientId);
        request.Headers.Add("client_secret", O.ClientSecret);
        request.Headers.Add("gstin", O.Gstin);
        return request;
    }

    /// <summary>The e-way bill API's authenticate (status_cd "1" / "Success").</summary>
    public async Task EwayBillAuthenticateAsync(CancellationToken ct)
    {
        var user = string.IsNullOrWhiteSpace(O.EwbUsername) ? O.Username : O.EwbUsername;
        var password = string.IsNullOrWhiteSpace(O.EwbPassword) ? O.Password : O.EwbPassword;
        using var request = EwbRequest(HttpMethod.Get, EwbUrl("authenticate", $"&username={Uri.EscapeDataString(user)}&password={Uri.EscapeDataString(password)}"));
        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"e-Way Bill API authentication failed: HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {RefusalText(body)}");
        var json = JsonNode.Parse(body);
        if (json?["status_cd"]?.ToString() is not ("1" or "Success"))
            throw new InvalidOperationException("e-Way Bill API authentication failed: " + ErrorText(json?["status_desc"]));
    }

    /// <summary>
    /// Cancel e-Way Bill (POST ewayapi/canewb): { ewbNo, cancelRsnCode, cancelRmrk } after the e-way bill API's authenticate.
    /// Reason codes (NIC): 1 Duplicate, 2 Order Cancelled, 3 Data Entry mistake, 4 Others. data.cancelDate is the portal's date.
    /// </summary>
    public async Task<PeriOneResult> CancelEwayBillAsync(string ewbNo, int reason, string remarks, CancellationToken ct)
    {
        await EwayBillAuthenticateAsync(ct);
        var payload = new JsonObject
        {
            ["ewbNo"] = long.TryParse(ewbNo, out var number) ? number : ewbNo,
            ["cancelRsnCode"] = reason,
            ["cancelRmrk"] = remarks
        };
        return await SendAsync(EwbRequest(HttpMethod.Post, EwbUrl("ewayapi/canewb")), payload, ct);
    }

    private Task<PeriOneResult> PostAsync(string type, JsonObject payload, CancellationToken ct) =>
        SendAsync(Request(HttpMethod.Post, Url(type)), payload, ct);

    private async Task<PeriOneResult> SendAsync(HttpRequestMessage message, JsonObject payload, CancellationToken ct)
    {
        using var request = message;
        request.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        // A refused request (HTTP 4xx / 5xx): a failure with what the GSP said, not an exception without it.
        if (!response.IsSuccessStatusCode)
            return new PeriOneResult(false, null, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {RefusalText(body)}", body);
        var json = JsonNode.Parse(body);
        if (json?["status_cd"]?.ToString() == "1")
            return new PeriOneResult(true, json["data"], "", body);
        return new PeriOneResult(false, null, ErrorText(json?["status_desc"]), body);
    }

    /// <summary>The body of a refused request: its status_desc (or message / error) when it is JSON, else the text, shortened.</summary>
    private static string RefusalText(string body)
    {
        try
        {
            if (JsonNode.Parse(body) is JsonObject o && (o["status_desc"] ?? o["message"] ?? o["Message"] ?? o["error"]) is { } desc)
                return ErrorText(desc);
        }
        catch (JsonException) { }
        var text = body.Trim();
        return text.Length == 0 ? "No details were returned." : text.Length > 500 ? text[..500] + "…" : text;
    }

    /// <summary>status_desc: text, or an array of { ErrorCode, ErrorMessage } listed as "• [code] message".</summary>
    public static string ErrorText(JsonNode? desc)
    {
        if (desc is JsonArray errors)
            return string.Join("\n", errors.Select(e => $"• [{e?["ErrorCode"]}] {e?["ErrorMessage"]}"));
        if (desc is JsonValue v && v.TryGetValue<string>(out var text))
        {
            // Some answers carry the array as JSON text.
            if (text.TrimStart().StartsWith('['))
                try { return ErrorText(JsonNode.Parse(text)); } catch (JsonException) { }
            return text;
        }
        return desc?.ToJsonString() ?? "No details were returned.";
    }
}
