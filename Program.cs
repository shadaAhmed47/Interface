namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Circle c=new Circle();
            //Rectangle r=new Rectangle();
            //c.ShowShapeInho();
            //r.ShowShapeInho();

            //AuthenticationService obj = new AuthenticationService("Shada", "123", "read And write");
            //obj.CheckUser(obj);

            EmailNotificationService email = new EmailNotificationService();
            SmsNotificationService sms = new SmsNotificationService();
            PushNotificationService push = new PushNotificationService();
            email.SendNotification("Ali", "Hello ");
            sms.SendNotification("Salma", "Hi");
            push.SendNotification("Mona", "Bye");
        }
    }
}
