namespace RelearnCode.Labs.Module01_CSharp._02_Interfaces;

public class WhatsAppSender: INotificationSender
{

    public void Send(string to, string message)
    {
        Console.WriteLine($"WhatsApp Message To: {to}");
        Console.WriteLine($"Message: {message}");
    }
}
