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
        private string BaseAddress;
        private HttpClient client;

        public RestService()
        {
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                // pt android
                BaseAddress = "https://10.0.2.2:7295/api/Bookings/";
            }
            else
            {
                // pt windows
                BaseAddress = "https://localhost:7295/api/Bookings/";
            }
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

        public async Task SaveBookingAsync(Booking item)
        {
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(BaseAddress, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Serverul a raspuns cu eroare la salvare.");
            }
        }
        public async Task DeleteBookingAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"{BaseAddress}{id}");
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Eroare la stergerea de pe server.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
                throw;
            }
        }
    }
}