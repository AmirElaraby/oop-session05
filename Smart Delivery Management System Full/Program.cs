using Smart_Delivery_Management_System_Full;
namespace SmartDelivery.Final;

internal class Program
{
    private static void Main()
    {
        var center = new DeliveryCenter("Cairo Center");
        var report = new DeliveryReport();

        var addr1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);

        var addr2 = new DeliveryAddress("Giza", "Haram Street", 10);
        var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, addr2, 30m);

        var addr3 = new DeliveryAddress("Berlin", "Alexanderplatz", 5);
        var international = new InternationalShipment("SH003", "Television", 8m, 120m, addr3, "Germany", 100m);

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        center.PrintAllShipments();
        center.PrintTrackingStatuses();

        Console.WriteLine("Insurance");
        Console.WriteLine($"Standard Shipment Insurance: {standard.CalculateInsurance():0.00} EGP");
        Console.WriteLine($"Express Shipment Insurance: {express.CalculateInsurance():0.00} EGP");
        Console.WriteLine($"International Shipment Insurance: {international.CalculateInsurance():0.00} EGP");

        ITrackable[] trackables = { standard, express, international };
        foreach (var t in trackables)
            report.PrintShipment(t);

        IInsurable[] insurables = { standard, express, international };
        foreach (var ins in insurables)
            report.PrintInsurance(ins);

        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }
}