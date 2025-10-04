using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using TechFlow_challenge.interfaces;

namespace TechFlow_challenge.services
{
    public class fakedataservice
    {
        private static fakedataservice _instance = null!;

        private HttpClient _httpClient = new HttpClient();

        private string _baseUrl = "https://catfact.ninja/fact";

        private List<IObserver> _observers = new List<IObserver>();

        private static readonly object _lock = new object();

        public static fakedataservice Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new fakedataservice();
                        }
                    }
                }
                return _instance;
            }
        }
        private  fakedataservice()
        {
            
        }

        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void Notify(string message)
        {
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
        }

        public async Task<string> GetDataAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                response.EnsureSuccessStatusCode();
                var data = await response.Content.ReadAsStringAsync();

                Notify($"Data fetched from {_baseUrl}");
                return data;
            }
            catch (Exception ex)
            {
                Notify($"Error fetching data from {_baseUrl}: {ex.Message}");
                return string.Empty;
            }
        }

    }
}
