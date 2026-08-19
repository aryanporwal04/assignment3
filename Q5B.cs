using System;

public partial class Vehicle
{
    public void DisplayVehicleInfo()
    {
        Console.WriteLine($"Vehicle: {Brand} {Model} (Reg No: {RegistrationNumber})");
    }

    public void StartEngine()
    {
        Console.WriteLine($"{Model}'s engine has started.");
    }
}
class Program5
{
    static void Main5()
    {
        Vehicle myVehicle = new Vehicle
        {
            RegistrationNumber = "AB-123-CD",
            Brand = "Toyota",
            Model = "Camry"
        };

        myVehicle.DisplayVehicleInfo();
        myVehicle.StartEngine();
    }
}