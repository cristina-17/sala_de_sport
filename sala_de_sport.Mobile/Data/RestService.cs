using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using sala_de_sport.Mobile.Models;

namespace sala_de_sport.Mobile.Data
{
    public class RestService
    {
        private readonly string BaseAddress = "https://10.0.2.2:7295/api/Bookings";
        private HttpClient client;

        public RestService()
        {
#if DEBUG
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            client = new HttpClient(handler);
#else
        client = new HttpClient();
#endif
        }

        public async Task<List<Booking>> RefreshDataAsync()
        {
            var response = await client.GetAsync(BaseAddress);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Booking>>(content);
            }
            return new List<Booking>();
        }
    }
}
