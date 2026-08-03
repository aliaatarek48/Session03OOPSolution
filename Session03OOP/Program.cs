using Session03OOP.DiscountSystem;

namespace Session03OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Method Overloading 

            #region Example 01 

            //Calculator calc = new Calculator();
            //Console.WriteLine(calc.Add(10.10, 20.20));
            //Console.WriteLine(calc.Add(10, 20));
            //Console.WriteLine(calc.Add(10, 20, 30));
            //// Same name, different parameters → compiler decides at compile time

            #endregion

            #region Example 02

            //Logger logger = new Logger();
            //logger.Log("User logged in");                                  // → Log(string)
            //logger.Log("File not found", "WARNING");                       // → Log(string, string)
            //logger.Log("Server started", "INFO", DateTime.Now);            // → Log(string, string, DateTime)

            #endregion

            #endregion

            #region Operator Overloading
            //Money price = new Money(100.00m, "EGP");
            //Money tax = new Money(14.00m, "EGP");

            //Money total = price + tax;
            //Console.WriteLine(total);
            #endregion

            #region Method Hiding and Overriding — Employee

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(10, "Salma", 10000m, 200m);
            //Console.WriteLine(fullTimeEmployee.CalculateSalary()); // 10200 - CalcSalary Of FulltimeEmployee
            //fullTimeEmployee.PrintInfo(); //  [Full-Time] #10 Salma | 10,000.00 + 200.00 bonus - Print Info Of FullTimeEmployee


            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee(10, "Mohamed", 200, 10);
            //Console.WriteLine(partTimeEmployee.CalculateSalary()); // 2000 - CalcSalary Of PartTimeEmployee
            //partTimeEmployee.PrintInfo(); // [Employee] #10 Mohamed - Print Info Of Employee

            //Console.WriteLine("=================================================");

            //Employee emp = new FullTimeEmployee(1, "Ahmed", 12000m, 2000m);

            //Console.WriteLine(emp.CalculateSalary());   // FullTimeEmployee version  → overridden, object type wins
            //emp.PrintInfo();                            // Employee.PrintInfo()      → hidden, reference type wins


            // Binding 

            //// Same reference type, three different objects, three different results
            //Employee[] payroll =
            //{
            //    new FullTimeEmployee(1, "Ahmed", 12000m, 2000m),
            //    new PartTimeEmployee(2, "Sara", 75m, 60),
            //    new Employee(3, "Unassigned")
            //};

            //foreach (Employee emp in payroll)
            //{
            //    emp.PrintInfo(); // always the parent version
            //    Console.WriteLine($"Salary: {emp.CalculateSalary():N2} EGP");
            //}

            #endregion

            #region Discount System 
            //decimal originalPrice = 200m;

            //// One list, mixed card types
            //DiscountCard[] cards = new DiscountCard[]
            //{
            //    new GoldCard("Ahmed"),
            //    new StudentCard("Sara", 50m)
            //};

            //Console.WriteLine($"  Original price: {originalPrice} EGP");
            //Console.WriteLine("==========================================");

            //foreach (DiscountCard card in cards)
            //{
            //    Console.WriteLine($"  {card.OwnerName} ({card.Describe()}):");
            //    Console.WriteLine($"    Pays: {Checkout(card, originalPrice)} EGP");
            //}

            //// Edge case: price lower than the flat discount
            //StudentCard sara = new StudentCard("Sara", 50m);
            //Console.WriteLine($"Pays: {Checkout(sara, 30m)} EGP");

            #endregion
        }
        // Takes ANY discount card — no idea which type it holds
        public static decimal Checkout(DiscountCard card, decimal price)
        {
            return card.ApplyDiscount(price);
        }
    }
}
