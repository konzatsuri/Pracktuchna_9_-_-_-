using System;

namespace StudentGroupManagement2;
    public abstract class Shape : IDrawable, IPrintable
    {
        public string Name { get; set; }
        public string Color { get; set; }

        protected Shape(string name, string color)
        {
            Name = name;
            Color = color;
        }

        public virtual double CalculateArea()
        {
            return 0;
        }

        public virtual double CalculatePerimeter()
        {
            return 0;
        }

        public abstract string GetDescription();

        public virtual void Draw()
        {
            Console.WriteLine($"[Drawing Simulation] {Name} ({Color}) at (x,y)");
        }

        public virtual string GetPrintInfo()
        {
            return $"[Printable Info] {GetDescription()} - Area: {CalculateArea():F2}";
        }

        public override string ToString()
        {
            return $"{Name} ({Color}) - Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}";
        }
    }
