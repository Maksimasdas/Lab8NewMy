using Lab8NewMy;

internal class Program //Задание 1. Коллизия имен
{
    private static void Main(string[] args) //колизия имен
    {
        Console.WriteLine("1. колизия имен");
        Car car1 = new Car();
        Car car2 = new Car("Пушка", 1200);
        Console.WriteLine(car1);
        Console.WriteLine(car2);
        Hybrid car3 = new Hybrid();
        Console.WriteLine(car3);
        Tesla car4 = new Tesla();
        Console.WriteLine(car4);
        Console.WriteLine("-------------------------------");

        car1.Drive(10);
        car1.Beep();
        Console.WriteLine();

        car2.Drive(10);
        car2.Beep();
        Console.WriteLine();

        car3.EDrive(15);
        car3.Beep();
        ((IDriving)car3).Beep();
        ((IEdriving)car3).Beep();
        Console.WriteLine("-------------------------------");
        
        car3.DrivingBeep();
        car3.EDrivingBeep();
        Console.WriteLine("--------------------------------");

   

        Console.ReadKey();
    }
}