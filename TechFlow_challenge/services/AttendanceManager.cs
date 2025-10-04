using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechFlow_challenge.interfaces;

namespace TechFlow_challenge.services
{
    public class AttendanceManager : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void Notify(string message)
        {
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
        }

        // action
        public void MarkAttendance(string employeeName)
        {
            Console.WriteLine($"{employeeName} checked in.");
            Notify($"{employeeName} marked attendance.");
        }
    }
}
