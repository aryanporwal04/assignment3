using System;

public abstract class Notification
{
    public abstract void SendNotification(string message);
}

public class EmailNotification : Notification
{
    public override void SendNotification(string message)
    {
        Console.WriteLine($"Sending Email: {message}");
    }
}

// Specialized notification class that cannot be inherited further
public sealed class SecureEmailNotification : EmailNotification
{
    public override void SendNotification(string message)
    {
        Console.WriteLine($"[Encrypted] Sending Secure Email: {message}");
    }
}

class Program10
{
    static void Main10()
    {
        Notification email = new EmailNotification();
        email.SendNotification("Welcome to the course!");

        Notification secureEmail = new SecureEmailNotification();
        secureEmail.SendNotification("Your OTP code is 123456.");
    }
}