using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public interface INotificationService
    {
        public void SendNotification(string recipent, string message);
    }
}
