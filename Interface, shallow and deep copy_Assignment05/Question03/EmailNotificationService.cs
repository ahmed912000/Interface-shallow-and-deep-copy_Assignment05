namespace Interface__shallow_and_deep_copy_Assignment05.Question03
{
    internal class EmailNotificationService: INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            if(!string.IsNullOrWhiteSpace(recipient) && !string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine($"Email sent to {recipient} with message: {message}");
            }
            else
            {
                Console.WriteLine("Recipient and message cannot be empty.");
            }
        }
    }
}
