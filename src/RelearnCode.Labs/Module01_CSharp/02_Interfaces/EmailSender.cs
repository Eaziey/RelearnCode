
namespace RelearnCode.Labs.Module01_CSharp._02_Interfaces;

public class EmailSender: INotificationSender
{
    public void Send(string to, string message)
    {
        Console.WriteLine($"Email To: {to}");
        Console.WriteLine($"Message: {message}");
    }
}

