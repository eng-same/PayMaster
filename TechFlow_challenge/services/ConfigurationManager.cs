using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechFlow_challenge.services
{
    public class ConfigurationManager
    {
        private static ConfigurationManager _instance = null!;

        private Dictionary<string, string> settings;

        private string _connectionString;

        private static readonly object _lock = new object();
        
        private ConfigurationManager()
        {
            settings = new Dictionary<string, string>();
            settings["WorkingHoursStart"] = "08:00";
            settings["WorkingHoursEnd"] = "16:00";

            _connectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";
        }

        public static ConfigurationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigurationManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public string ConnectionString
        {
            get { return _connectionString; }
        }

        public string Get(string key)
        {
            return settings.ContainsKey(key) ? settings[key] : "not found";
        }

        public void Set(string key, string value)
        {
            settings[key] = value;
        }
    }
}
