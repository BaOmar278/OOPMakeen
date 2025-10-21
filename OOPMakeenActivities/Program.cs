using OOPMakeenActivities.Models;
using OOPMakeenActivities.Models.Animals;
using OOPMakeenActivities.Models.Employees;
using OOPMakeenActivities.Models.SmartHome;
using OOPMakeenActivities.Models.Vehicles;

namespace OOPMakeenActivities
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Book Class System
            //Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925, "9780743273565");
            //Book book2 = new Book("1984", "George Orwell", 1949, "9780451524935");
            //Book book3 = new Book("To Kill a Mockingbird", "Harper Lee", 1960, "9780061120084");
            //book1.PrintBookInfo();
            //Console.WriteLine("-------");
            //book2.PrintBookInfo();
            //Console.WriteLine("-------");
            //Console.WriteLine( book3.isOlderThan(1950));




            //Student Grade Tracker 
            //Student student1 = new Student("Ali", 1);
            //student1.addGrade(85);
            //student1.addGrade(90);
            //student1.addGrade(55);
            //student1.addGrade(55);
            //student1.addGrade(99);
            //Console.WriteLine($"The Average of {student1.name} is {student1.CalculateAverage()}");
            //student1.PrintStudentReport();
            //Console.WriteLine("----------");
            //Student student2 = new Student("Abeer", 2);
            //student2.addGrade(78);
            //student2.addGrade(88);
            //student2.addGrade(88);
            //student2.addGrade(99);
            //student2.addGrade(69);
            //Console.WriteLine($"The Average of {student2.name} is {student2.CalculateAverage()}");
            //student2.PrintStudentReport();
            //Console.WriteLine("----------");
            //Student student3 = new Student("Omar", 3);
            //student3.addGrade(92);
            //student3.addGrade(95);
            //student3.addGrade(100);
            //student3.addGrade(95);
            //student3.addGrade(100);
            //Console.WriteLine($"The Average of {student3.name} is {student3.CalculateAverage()}");
            //student3.PrintStudentReport();



            ////Bank Account Management System
            //BankAccount account1 = new BankAccount(1001, "Ali", 5000);
            //account1.Deposit(1500);
            //account1.Withdraw(2000);
            //Console.WriteLine("----------");
            //BankAccount account2 = new BankAccount(1002, "Abeer", 8000);
            //account2.Deposit(2000);
            //account2.Withdraw(5000);
            //Console.WriteLine("----------");
            //BankAccount account3 = new BankAccount(1003, "Omar", 12000);
            //account3.Deposit(3000);
            //account3.Withdraw(7000);
            //Console.WriteLine("---------");
            //Console.WriteLine($"Total Bank Accounts Created: {BankAccount.GetTotalAccounts()}");


            //E-Commerce Order System
            //Product product1 = new Product("Hand Bag", 1500, 2);
            //Product product2 = new Product("Smartphone", 800, 3);
            //Product product3 = new Product("Laptop", 2500, 1);
            //Product[] products = { product1, product2, product3 };
            //Order order = new Order(products);
            //Console.WriteLine($"Order Total Amount: {order.CalculateOrderTotal()}");


            //Vehicle Hierarchy System
            //Vehicle myCar = new Car("Toyota Camry", "2020", "Toyota", 4);
            //Vehicle myTruck = new Truck("Ford F-150", "2019", "Ford", 1000);
            //myCar.DisplayInfo();
            //Console.WriteLine("----------");
            //myTruck.DisplayInfo();

            //Animal Sound Simulation
            //Animal myDog = new Dog();
            //myDog.Name = "dog";
            //Animal myCat = new Cat();
            //myCat.Name = "cat";
            //Animal myCow = new Cow();
            //myCow.Name = "cow";

            //Animal[] animals = { myDog, myCat, myCow };
            //foreach (Animal animal in animals)
            //{
            //    Console.WriteLine($"{animal.Name} says:");
            //    animal.MakeSound();
            //    Console.WriteLine("----------");


            //}


            //SmartHome Device Control

            //Thermostat myThermostat = new Thermostat();
            //myThermostat.temperature = 22.5;
            //myThermostat.TurnOn();
            //myThermostat.ShowStatus();
            //myThermostat.TurnOff();
            //myThermostat.ShowStatus();

            //Console.WriteLine("----------");

            //Light myLight = new Light();
            //myLight.TurnOn();
            //myLight.ShowStatus();
            //myLight.TurnOff();
            //myLight.ShowStatus();


            //Employee Management System with Polymorphism
            //Employee emp1 = new Employee("Ali", -5000);
            //Employee emp2 = new Mnager("Abeer", 5000);
            //Employee emp3 = new Devloper("Omar", 6000);
            //Employee[] employees = { emp1, emp2, emp3 };
            //HR hR = new HR();
            //foreach (Employee emp in employees)
            //{
            //    hR.DisplayEmployeeBonus(emp);
            //    Console.WriteLine("----------");
            //}





        }
        }
    
}