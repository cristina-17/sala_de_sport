using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using sala_de_sport.Mobile.Models;
using Microsoft.Maui.Devices;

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
                // pt emulator android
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
            try
            {
                var response = await client.GetAsync(BaseAddress);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Booking>>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare RefreshData: {ex.Message}");
            }
            return new List<Booking>();
        }

        public async Task<List<GymClass>> GetGymClassesAsync()
        {
            string gymClassUrl = BaseAddress.Replace("Bookings/", "GymClasses");

            try
            {
                var response = await client.GetAsync(gymClassUrl);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    if (content == "[]")
                    {
                        Console.WriteLine("Info: Lista de clase primita de la server este goala.");
                        return new List<GymClass>();
                    }

                    return JsonConvert.DeserializeObject<List<GymClass>>(content);
                }
                else
                {
                    throw new Exception($"Eroare Server {response.StatusCode} la adresa: {gymClassUrl}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Nu s-au incarcat clasele: {ex.Message}");
            }
        }

        public async Task SaveBookingAsync(Booking item)
        {
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(BaseAddress, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Eroare la salvare: {response.StatusCode}");
            }
        }

        public async Task DeleteBookingAsync(int id)
        {
            var response = await client.DeleteAsync($"{BaseAddress}{id}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Eroare la stergere: {response.StatusCode}");
            }
        }
    }
}