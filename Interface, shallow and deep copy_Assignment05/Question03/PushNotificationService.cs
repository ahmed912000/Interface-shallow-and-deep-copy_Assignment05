namespace Interface__shallow_and_deep_copy_Assignment05.Question03
{
    internal class PushNotificationService: INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            if(!string.IsNullOrWhiteSpace(recipient) && !string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine($"Push Notification sent to {recipient} with message: {message}");
            }
            else
            {
                Console.WriteLine("Recipient and message cannot be empty.");
            }
        }
    }
}
