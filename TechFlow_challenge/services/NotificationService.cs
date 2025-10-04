using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechFlow_challenge.interfaces;

namespace TechFlow_challenge.services
{
    public class NotificationService : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"[NotificationService] : {message}");
        }
    }
}
