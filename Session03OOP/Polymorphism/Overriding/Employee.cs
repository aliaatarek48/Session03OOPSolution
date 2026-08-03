namespace Session03OOP.Polymorphism.Overriding
{
    internal class Employee
    {
        public int Id { get; }
        public string Name { get; }

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // ---- NOT virtual  =>  STATIC binding ----
        // The compiler chooses the version based on the REFERENCE type.
        // Even if the object is a FullTimeEmployee, this version runs
        // when the reference is declared as Employee.
        public void PrintInfo()
        {
            Console.WriteLine($" [Employee] : {Id} {Name}");
        }

        // ---- virtual  =>  DYNAMIC binding ----
        // The runtime chooses the version based on the OBJECT type.
        // Each child replaces this with its own salary formula.
        public virtual decimal CalculateSalary()
        {
            return 0m;
        }
    }
}
