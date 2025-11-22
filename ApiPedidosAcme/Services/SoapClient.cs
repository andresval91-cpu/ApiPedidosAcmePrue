namespace ApiPedidosAcme.Services
{
    using System.Text;
    public class SoapClient
    {
        private readonly HttpClient _http;
        public SoapClient(HttpClient http)
        {
            _http = http;
        }
        public async Task<string> SendSoapRequestAsync(string xml)
        {
            var content = new StringContent(xml, Encoding.UTF8, "application/xml");

            var response = await _http.PostAsync("https://smb2b095807450.free.beeceptor.com", content);

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }

}
