using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class EmailNotificationService : INotificationService
    {
        public void SendNotification(string recipent, string message)
        {
            Console.WriteLine($"This is message from Email says {message} from {recipent}");
        }
    }
}
