 static void Main(string[] args)
    {
        Gadget laptop1 = new Gadget("Acer", "Aspire Lite 15", 85);
        Gadget phone1 = new Gadget("Apple", "iPhone 14", 92);

        laptop1.DisplaySpecs();
        laptop1.UseGadget();

        phone1.BatteryLevel = 60;

        phone1.DisplaySpecs();
        phone1.UseGadget();

        Gadget testDrive = new Gadget();
        testDrive.DisplaySpecs();
    }