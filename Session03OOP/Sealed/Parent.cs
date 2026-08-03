namespace Session03OOP.Sealed
{
    internal class Parent
    {
        public virtual int X { get; set; }
        public virtual void Display() => Console.WriteLine("This is Parent Class");

    }
    class Child : Parent
    {
        public sealed override int X { get => base.X; set => base.X = value; }
        public sealed override void Display()
        {
            Console.WriteLine("This Is Child Class");
        }

    }
    sealed class GrandChild : Child
    {

    }
}
