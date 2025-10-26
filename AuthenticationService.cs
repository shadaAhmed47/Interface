using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class AuthenticationService : IAuthenticationService
    {
        public string UserName { get; set; }
        public string Pass { get; set; }
        public string Allowed { get; set; }
        public AuthenticationService(string userName , string pass , string allowed)
        {
            UserName = userName;
            Pass = pass;
            Allowed = allowed;
        }
        public void Authenticate(AuthenticationService obj)
        {
            if (obj.UserName == "Shada" && obj.Pass == "1235")
                Console.WriteLine("successfully Authenticated");
            else
                Console.WriteLine("Ther is No Permission");
        }

        public void Autherioz(AuthenticationService obj)
        {
            if (obj.Allowed == "read and write")
                Console.Write("allowed");
            else
                Console.WriteLine("Not allowed");
        }
        public void CheckUser(AuthenticationService obj)
        {
            Authenticate(obj);
            Autherioz(obj);
        }
    }
}
