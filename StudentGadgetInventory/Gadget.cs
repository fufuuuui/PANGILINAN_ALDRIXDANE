public class Gadget
{
    public string Brand;
    public string Model;
    public int BatteryLevel;

 public Gadget(string gadgetBrand, string gadgetModel, int initialBattery)
    {
        Brand = gadgetBrand;
        Model = gadgetModel;
        BatteryLevel = initialBattery;
    }

    public Gadget()
    {
        Brand = "Generic";
        Model = "Prototype";
        BatteryLevel = 100;
    }

    public void DisplaySpecs()
    {
        Console.WriteLine($"Device: {Brand}, Model: {Model}, Battery : {BatteryLevel}%");
    }
       public void UseGadget()
    {
        Console.WriteLine($"Device: {Brand} {Model} is now active and running an app!");  
    }
}