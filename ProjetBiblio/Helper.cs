using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetBiblio
{
    class Helper
    {
        static HttpClient? client = null;

        public static async Task<T?> GetHttp<T>(string url)
        {
            if (client == null)
                client = new HttpClient();

            using var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            T? obj = JsonConvert.DeserializeObject<T>(content);

            return obj;
        }
    }
}
