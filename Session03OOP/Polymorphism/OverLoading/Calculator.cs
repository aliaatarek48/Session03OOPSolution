namespace Session03OOP.Polymorphism.OverLoading
{
    internal class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }

        public double Add(double a, double b)
        {
            return a + b;
        }

        //// This would NOT compile — you CANNOT overload by return type alone:
        //public double Add(int a, int b)
        //{
        //    return a + b;
        //}  // Error! Same params as Version 1
    }
}
