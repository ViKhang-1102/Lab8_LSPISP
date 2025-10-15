namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPaymentMethod creditCardPayment = new CreditCardPayment();
            ILogger fileLogger = new FileLogger();
            INotifier emailNotifier = new EmailNotify();
            PaymentService paymentService = new PaymentService(creditCardPayment, fileLogger, emailNotifier);
            paymentService.ProcessPayment(100.00m);
        }
    }
}
