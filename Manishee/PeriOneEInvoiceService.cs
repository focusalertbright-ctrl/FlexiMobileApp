using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Windows.Forms;

namespace Manishee
{
    public class PeriOneEInvoiceService
    {
        private readonly HttpClient client;

        // PeriOne Sandbox URL
        private const string BaseUrl = "https://staging.perione.in";

        // Replace these with your actual sandbox details
        private const string Email = "selvamani@teraerp.com";
        private const string Username = "Btn";
        private const string Password = "Btn@123";
        private const string IpAddress = "203.0.113.2";
        private const string ClientId = "PEINVS4b3201f176e96bc83410e9c59b7980e3";
        private const string ClientSecret = "PEINVS76074b369c6b9687a2cbdf47b71bf929";
        private const string Gstin = "33AARFB4347G034";

        private string authToken = "";
        //private static DateTime tokenExpiry = DateTime.MinValue;

        public PeriOneEInvoiceService()
        {
            client = new HttpClient();
        }

        // =====================================================
        // 1. AUTHENTICATE
        // =====================================================

        public string Authenticate()
        {
            string url = BaseUrl + "/einvoice/authenticate?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("username", Username);
                request.Headers.Add("password", Password);
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("gstin", Gstin);

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                response.EnsureSuccessStatusCode();

                // Parse authentication response
                JObject json = JObject.Parse(result);

                string status = json["status_cd"]?.ToString();

                if (status != "Success")
                {
                    throw new Exception("PeriOne Authentication Failed:\n" + result);
                }

                // Get AuthToken from data.AuthToken
                authToken = json["data"]?["AuthToken"]?.ToString();
                //
                //tokenExpiry = DateTime.Now.AddHours(5);   // token lasts about 6 hours
                //

                if (string.IsNullOrWhiteSpace(authToken))
                {
                    throw new Exception("Authentication succeeded, but AuthToken was not returned.");
                }

                return authToken;
            }
        }

        // =====================================================
        // 2. GET GSTIN DETAILS
        // =====================================================

        public string GetGstinDetails()
        {
            string url = BaseUrl +
                "/einvoice/type/GSTNDETAILS/version/V1_03" +
                "?param1=" + Uri.EscapeDataString(Gstin) +
                "&email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                response.EnsureSuccessStatusCode();

                Console.WriteLine("GSTIN Details Response:");
                Console.WriteLine(result);

                return result;
            }
        }

        // =====================================================
        // 3. GENERATE IRN
        // =====================================================

        /*public string GenerateIrn()
        {
            string url = BaseUrl +
                "/einvoice/type/GENERATE/version/V1_03" +
                "?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                // Sample invoice JSON
                string jsonPayload = @"{
  ""Version"": ""1.1"",
  ""TranDtls"": {
    ""TaxSch"": ""GST"",
    ""SupTyp"": ""B2B""
  },
  ""DocDtls"": {
    ""Typ"": ""INV"",
    ""No"": ""FLINV-00020"",
    ""Dt"": ""14/09/2026""
  },
  ""SellerDtls"": {
    ""Gstin"": ""33AARFB4347G034"",
    ""LglNm"": ""Manishee Solutions"",
    ""Addr1"": ""5th block"",
    ""Loc"": ""Chennai"",
    ""Pin"": 600040,
    ""Stcd"": ""33""
  },
  ""BuyerDtls"": {
    ""Gstin"": ""29AWGPV7107B1Z1"",
    ""LglNm"": ""XYZ company pvt ltd"",
    ""Addr1"": ""7th block"",
    ""Loc"": ""BENGALURU"",
    ""Pin"": 562160,
    ""Pos"": ""29"",
    ""Stcd"": ""29""
  },
  ""ShipDtls"": {
    ""Gstin"": ""29AWGPV7107B1Z1"",
    ""LglNm"": ""ABC Engineering Factory"",
    ""TrdNm"": ""ABC Factory"",
    ""Addr1"": ""Industrial Area"",
    ""Addr2"": ""Peelamedu"",
    ""Loc"": ""Coimbatore"",
    ""Pin"": 641004,
    ""Stcd"": ""33""
  },
  ""ItemList"": [
    {
      ""SlNo"": ""1"",
      ""PrdDesc"": ""Rice"",
      ""IsServc"": ""N"",
      ""HsnCd"": ""100630"",
      ""Qty"": 10,
      ""Unit"": ""BAG"",
      ""UnitPrice"": 100,
      ""TotAmt"": 1000,
      ""Discount"": 0,
      ""AssAmt"": 1000,
      ""GstRt"": 5,
      ""CgstAmt"": 0,
      ""SgstAmt"": 0,
      ""IgstAmt"": 50,
      ""TotItemVal"": 1050
    }
  ],
  ""ValDtls"": {
    ""AssVal"": 1000,
    ""CgstVal"": 0,
    ""SgstVal"": 0,
    ""IgstVal"": 50,
    ""TotInvVal"": 1050
  }}";

                var content = new StringContent(
                    jsonPayload,
                    Encoding.UTF8,
                    "application/json");

                request.Content = content;

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                response.EnsureSuccessStatusCode();

                Console.WriteLine("IRN Response:");
                Console.WriteLine(result);

                return result;
            }
        }*/


        public string GenerateIrn(string invoiceNo, string invoiceDate, JArray itemListJson, decimal totalAssVal, decimal totalTaxVal, decimal totalInvVal,String SellerDtlsgst, String SellerDtlsname, String SellerDtlsaddress, String SellerDtlslocation, String SellerDtlspin, String SellerDtlsstcd,String BuyerDtlsGstin, String BuyerDtlsLglNm, String BuyerDtlsAddr1, String BuyerDtlsLoc, String BuyerDtlsPin, String BuyerDtlsPos, String BuyerDtlsStcd,String ShipDtlsGstin, String ShipDtlsLglNm, String ShipDtlsTrdNm, String ShipDtlsAddr1, String ShipDtlsAddr2, String ShipDtlsLoc, String ShipDtlsPin, String ShipDtlsStcd,decimal totalcgstTaxVal, decimal totalsgstTaxVal,int exportflg, JObject expDtls,Decimal rndoff)
        {
            string url = BaseUrl +
                "/einvoice/type/GENERATE/version/V1_03" +
                "?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                // Build the payload dynamically using LINQ JObject
                JObject payload = new JObject(
                    new JProperty("Version", "1.1"),
                    new JProperty("TranDtls", new JObject(
                        new JProperty("TaxSch", "GST"),
                        new JProperty("SupTyp", "B2B")
                    )),
                    new JProperty("DocDtls", new JObject(
                        new JProperty("Typ", "INV"),
                        new JProperty("No", invoiceNo),
                        new JProperty("Dt", invoiceDate)
                    )),
                    new JProperty("SellerDtls", new JObject(
                        new JProperty("Gstin", SellerDtlsgst),
                        new JProperty("LglNm", SellerDtlsname),
                        new JProperty("Addr1", SellerDtlsaddress),
                        new JProperty("Loc", SellerDtlslocation),
                        new JProperty("Pin", SellerDtlspin),
                        new JProperty("Stcd", SellerDtlsstcd)
                    )),
                    new JProperty("BuyerDtls", new JObject(
                        new JProperty("Gstin", BuyerDtlsGstin),
                        new JProperty("LglNm", BuyerDtlsLglNm),
                        new JProperty("Addr1", BuyerDtlsAddr1),
                        new JProperty("Loc", BuyerDtlsLoc),
                        new JProperty("Pin", BuyerDtlsPin),
                        new JProperty("Pos", BuyerDtlsPos),
                        new JProperty("Stcd", BuyerDtlsStcd)
                    )),
                    new JProperty("ShipDtls", new JObject(
                        new JProperty("Gstin", ShipDtlsGstin),
                        new JProperty("LglNm", ShipDtlsLglNm),
                        new JProperty("TrdNm", ShipDtlsTrdNm),
                        new JProperty("Addr1", ShipDtlsAddr1),
                        new JProperty("Addr2", ShipDtlsAddr2),
                        new JProperty("Loc", ShipDtlsLoc),
                        new JProperty("Pin", ShipDtlsPin),
                        new JProperty("Stcd", ShipDtlsStcd)
                    )),
                    new JProperty("ItemList", itemListJson),
                    new JProperty("ValDtls", new JObject(
                        new JProperty("AssVal", totalAssVal),
                        new JProperty("CgstVal", totalcgstTaxVal),
                        new JProperty("SgstVal", totalsgstTaxVal),
                        new JProperty("IgstVal", totalTaxVal),
                        new JProperty("RndOffAmt", rndoff),
                        new JProperty("TotInvVal", totalInvVal)
                    ))
                );

                // Add ExpDtls ONLY for export
                if (exportflg == 1)
                {
                    payload.Add(new JProperty("ExpDtls", expDtls));
                }

                var content = new StringContent(payload.ToString(), Encoding.UTF8, "application/json");
                request.Content = content;

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;
                response.EnsureSuccessStatusCode();

                return result;
            }
        }



        // =====================================================
        // 4. E-WAY BILL
        // =====================================================

        public string GenerateEwayBill(string irn,String distance,String transMode,String transId,String transName,String transDocNo,String transDocDt,String vehNo,int transpflag)
        {
            string url = BaseUrl +
                "/einvoice/type/GENERATE_EWAYBILL/version/V1_03" +
                "?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                // E-Way Bill request JSON
                string jsonPayload = "";
                if (transpflag == 1)
                {
                    jsonPayload = $@"{{
    ""Irn"": ""{irn}"",
    ""Distance"": ""{distance}"",
    ""TransMode"": ""{transMode}"",
    ""VehNo"": ""{vehNo}"",
    ""VehType"": ""R""}}";
                }
                else
                {
                    jsonPayload = $@"{{
    ""Irn"": ""{irn}"",
    ""Distance"": ""{distance}"",
    ""TransMode"": ""{transMode}"",
    ""TransId"": ""{transId}"",
    ""TransName"": ""{transName}"",
    ""TransDocNo"": ""{transDocNo}"",
    ""TransDocDt"": ""{transDocDt}"",
    ""VehNo"": ""{vehNo}"",
    ""VehType"": ""R""}}";
                }

                var content = new StringContent(
                    jsonPayload,
                    Encoding.UTF8,
                    "application/json");

                request.Content = content;

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                Console.WriteLine("E-Way Bill Response:");
                Console.WriteLine(result);

                response.EnsureSuccessStatusCode();

                return result;
            }
        }


        // =====================================================
        // 4. CANCEL IRN
        // =====================================================

        public string CancelIrn(string irn, string cancelReason, string cancelRemarks)
        {
            string url = BaseUrl +
                "/einvoice/type/CANCEL/version/V1_03" +
                "?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                // Cancellation request
                JObject payload = new JObject(
                    new JProperty("Irn", irn),
                    new JProperty("CnlRsn", cancelReason),
                    new JProperty("CnlRem", cancelRemarks)
                );

                


                var content = new StringContent(
                    payload.ToString(),
                    Encoding.UTF8,
                    "application/json");

                request.Content = content;

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                Console.WriteLine("Cancel IRN Response:");
                Console.WriteLine(result);

                response.EnsureSuccessStatusCode();

                return result;
            }
        }


        public string CancelEwayBill(string Ewaybillno, string cancelReason, string cancelRemarks)
        {
            string url = BaseUrl +
                "/einvoice/type/CANCEL/version/V1_03" +
                "?email=" + Uri.EscapeDataString(Email);

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("ip_address", IpAddress);
                request.Headers.Add("client_id", ClientId);
                request.Headers.Add("client_secret", ClientSecret);
                request.Headers.Add("username", Username);
                request.Headers.Add("auth-token", authToken);
                request.Headers.Add("gstin", Gstin);

                // Cancellation request
                JObject payload = new JObject(
                    new JProperty("ewbNo", Ewaybillno),
                    new JProperty("cancelRsnCode", cancelReason),
                    new JProperty("cancelRmrk", cancelRemarks)
                );

                


                var content = new StringContent(
                    payload.ToString(),
                    Encoding.UTF8,
                    "application/json");

                request.Content = content;

                HttpResponseMessage response = client.SendAsync(request).Result;
                string result = response.Content.ReadAsStringAsync().Result;

                Console.WriteLine("Cancel Ewaybill Response:");
                Console.WriteLine(result);

                response.EnsureSuccessStatusCode();

                return result;
            }
        }



        // =====================================================
        // 5. TEST COMPLETE FLOW
        // =====================================================

        public string TestEInvoiceFlow(string invoiceNo, string invoiceDate, JArray itemListJson, decimal totalAssVal, decimal totalTaxVal, decimal totalInvVal, String SellerDtlsgst, String SellerDtlsname, String SellerDtlsaddress, String SellerDtlslocation, String SellerDtlspin, String SellerDtlsstcd, String BuyerDtlsGstin, String BuyerDtlsLglNm, String BuyerDtlsAddr1, String BuyerDtlsLoc, String BuyerDtlsPin, String BuyerDtlsPos, String BuyerDtlsStcd, String ShipDtlsGstin, String ShipDtlsLglNm, String ShipDtlsTrdNm, String ShipDtlsAddr1, String ShipDtlsAddr2, String ShipDtlsLoc, String ShipDtlsPin, String ShipDtlsStcd, decimal totalcgstTaxVal, decimal totalsgstTaxVal, int exportflg, JObject expDtls, Decimal rndoff)
        {
            Authenticate();

            //MessageBox.Show(authToken);

            GetGstinDetails();

            string result = GenerateIrn(invoiceNo, invoiceDate, itemListJson, totalAssVal, totalTaxVal, totalInvVal, SellerDtlsgst, SellerDtlsname, SellerDtlsaddress, SellerDtlslocation, SellerDtlspin, SellerDtlsstcd, BuyerDtlsGstin, BuyerDtlsLglNm, BuyerDtlsAddr1, BuyerDtlsLoc, BuyerDtlsPin, BuyerDtlsPos, BuyerDtlsStcd, ShipDtlsGstin, ShipDtlsLglNm, ShipDtlsTrdNm, ShipDtlsAddr1, ShipDtlsAddr2, ShipDtlsLoc, ShipDtlsPin, ShipDtlsStcd, totalcgstTaxVal, totalsgstTaxVal, exportflg, expDtls, rndoff);

            return result;
        }
    }
}