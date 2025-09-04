using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDPrinciplesDemo
{
    public class DIP
    {
        public static void Dependency_Inversion_Principle() // High-level modules should not depend on low-level modules. Both should depend on abstractions.
        {
            IMessageService email = new EmailService();
            IMessageService sms = new SmsService();

            Notification notifyEmail = new Notification(email);
            Notification notifySms = new Notification(sms);

            notifyEmail.Send("Invoice processed successfully.");
            notifySms.Send("Your OTP is 123456.");
        }
    }

    public interface IMessageService
    {
        void Send(string message);
    }

    public class EmailService : IMessageService
    {
        public void Send(string message) =>
            Console.WriteLine($"Email sent: {message}");
    }

    public class SmsService : IMessageService
    {
        public void Send(string message) =>
            Console.WriteLine($"SMS sent: {message}");
    }

    public class Notification
    {
        private readonly IMessageService _service;
        public Notification(IMessageService service) => _service = service;
        public void Send(string message) => _service.Send(message);
    }
}
