using Circle=Interface__shallow_and_deep_copy_Assignment05.Question01.Circle;
using Rectangle=Interface__shallow_and_deep_copy_Assignment05.Question01.Rectangle;
using Interface__shallow_and_deep_copy_Assignment05.Question02;
using Interface__shallow_and_deep_copy_Assignment05.Question03;
using Interface__shallow_and_deep_copy_Assignment05.Question04;
using Interface__shallow_and_deep_copy_Assignment05.Question05.using_inheritance;
using Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface;
using Shape= Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface.Shape;



namespace Interface__shallow_and_deep_copy_Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            Circle c1 = new Circle(5);
            c1.DisplayShapeInfo();
            Rectangle r1 = new Rectangle(4, 6);
            r1.DisplayShapeInfo();

            //Q2
            IAuthenticationService authService = new BasicAuthenticationService();
            Console.WriteLine(authService.AuthenticateUser("Ahmed", "123"));
            Console.WriteLine(authService.AuthorizeUser("Ahmed", "User"));

            //Q3
            INotificationService emailService = new EmailNotificationService();
            emailService.SendNotification("ahmeddsamirr77@gmail.com", "Hello via Email!");
            INotificationService smsService = new SmsNotificationService();
            smsService.SendNotification("+201000349539", "Hello via SMS!");
            INotificationService pushService = new PushNotificationService();
            pushService.SendNotification("Device", "Hello via Push Notification!");

            //Q4
            IPayment paypal = new PayPalPayment();
            OrderService order = new OrderService(paypal);
            order.PlaceOrder(100);
            IPayment stripe = new StripePayment();
            order = new OrderService(stripe);
            order.PlaceOrder(200);
            IPayment Cash = new CashPayment();
            order = new OrderService(Cash);
            order.PlaceOrder(300);

            //Q5
            List<Shape> shapes = new List<Shape>();
            shapes.Add(new Shape(new RectangleBehavior() { _height = 10, _width = 5 }) { HasArea=true});
            shapes.Add(new Shape(new SquareBehavior() { _side = 7 }) { HasArea=true});
            shapes.Add(new Shape(new CircleBehavior() { _radius = 3 }) { HasArea=true});
            shapes.Add(new Shape(new LineBehavior() { _length=12}) { HasLength=true});
            double totalArea = 0;
            foreach (var shape in shapes)
            {
                Console.WriteLine(shape.ToString());
                if (shape.HasArea)
                {
                    totalArea +=(double)(shape.Area()??0);
                }            
            }
            Console.WriteLine($"The total shapes area = {totalArea}");


        }
    }
}
