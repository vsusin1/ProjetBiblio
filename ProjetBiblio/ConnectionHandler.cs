using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetBiblio
{
    class ConnectionHandler
    {
        private static ConnectionHandler _instance;

        private User? currentUser = null;

        public User CurrentUser
        {
            get => currentUser;
        }

        public bool IsConnected
        {
            get => currentUser != null;
        }

        public static ConnectionHandler Instance
        {
            get => _instance ?? (_instance = new ConnectionHandler());
        }

        public async Task TryLogin(string username, string password)
        {
            HttpClient client = new HttpClient();
            var restURL = $"http://localhost:5227/api/login/{username}/{password}";

            client.BaseAddress = new Uri(restURL);
            HttpResponseMessage response = await client.GetAsync(restURL);
            var content = await response.Content.ReadAsStringAsync();

            currentUser = JsonConvert.DeserializeObject<User>(content);
        }

        public void Disconnect()
        {
            currentUser = null;
        }
        public ConnectionHandler()
        {

        }
    }
}
