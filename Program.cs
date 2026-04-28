//Home Task
//1
// Car car = new Car(0);
// int x = int.Parse(Console.ReadLine());
// car.Refuel(x);
// car.Drive();
// interface IVehicle
// {
//     void Drive();
//     bool Refuel(int amount);
// }
// class Car : IVehicle
// {
//     public int fuel;
//     public Car(int f)
//     {
//         fuel = f;
//     }
//     public void Drive()
//     {
//         if (fuel > 0)
//             System.Console.WriteLine("Driving");
//     }
//     public bool Refuel(int amount)
//     {
//         fuel += amount;
//         return true;
//     }
// }

//2
// Dog dog = new Dog();
// string name = Console.ReadLine();
// dog.SetName(name);
// System.Console.WriteLine(dog.GetName());
// dog.Eat();
// abstract class Animal
// {
//     public string Name;
//     public void SetName(string name)
//     {
//         Name = name;
//     }
//     public string GetName()
//     {
//         return Name;
//     }
//     public abstract void Eat();
// }
// class Dog : Animal
// {
//     public override void Eat()
//     {
//         System.Console.WriteLine("Eating");
//     }
// }