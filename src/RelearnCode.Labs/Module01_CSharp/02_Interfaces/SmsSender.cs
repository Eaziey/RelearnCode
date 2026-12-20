namespace RelearnCode.Labs.Module01_CSharp._02_Interfaces;

public class SmsSender: INotificationSender
{
    public void Send(string to, string message)
    {
        Console.WriteLine($"SMS To: {to}");
        Console.WriteLine($"Message: {message}");
    }
}

