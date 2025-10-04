using TechFlow_challenge.services;

namespace TechFlow_challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var config = ConfigurationManager.Instance;
            //config.Set("NewSetting", "NewValue");
            //Console.WriteLine(config.Get("NewSetting"));



            var attendanceManager = new AttendanceManager();

            // Attach observers
            attendanceManager.Attach(new PayrollService());
            attendanceManager.Attach(new RewardService());
            attendanceManager.Attach(new NotificationService());
            // Trigger event
            attendanceManager.MarkAttendance("Alice");

            var dataService = fakedataservice.Instance;
            dataService.Attach(new PayrollService());
            dataService.Attach(new RewardService());
            dataService.Attach(new NotificationService());
            var data = dataService.GetDataAsync().Result;
            Console.WriteLine(data);

        }
    }
}
