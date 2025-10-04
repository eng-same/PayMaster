using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechFlow_challenge.interfaces;

namespace TechFlow_challenge.services
{
    public class PayrollService : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"[PayrollService] : {message}");
        }
    }
}
