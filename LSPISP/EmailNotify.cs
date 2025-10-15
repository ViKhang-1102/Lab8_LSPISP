using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class EmailNotify: INotifier
    {
        public void Notify(string to, string subject, string body)
        {
            // Simulate sending an email
            Console.WriteLine($"Sending Email to: {to}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Body: {body}");
        }
    }
}
