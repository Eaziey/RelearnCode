using RelearnCode.Labs.Module01_CSharp._02_Interfaces;

INotificationSender[] notifactionSenders = [new EmailSender(), new SmsSender(), new WhatsAppSender()];

foreach(var sender in notifactionSenders)
{
    sender.Send("Thabo", "Setup complete!");
}
