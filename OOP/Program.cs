using System;
using System.Security.AccessControl;

class Car
{
    string model;

    public Car(string modelName, int yearModel)
    {
        model = modelName;
    }
    static void Main(string[] args)
    {
        Car Ford = new Car("Mustang", 1969);

        Console.WriteLine(Ford.model);
    }
}