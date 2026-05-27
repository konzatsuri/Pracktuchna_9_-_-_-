using System;

namespace StudentGroupManagement2;
    public class Circle : Shape, IResizable
    {
        public double Radius { get; set; }

        public Circle(string color, double radius) : base("Circle", color)
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        public override string GetDescription()
        {
            return $"A round shape with radius {Radius:F2}";
        }

        public void Resize(double factor)
        {
            Radius *= factor;
        }
    }

    public class Rectangle : Shape, IResizable
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string color, double width, double height) : base("Rectangle", color)
        {
            Width = width;
            Height = height;
        }

        public Rectangle(string name, string color, double width, double height) : base(name, color)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }

        public override string GetDescription()
        {
            return $"A quadrilateral with width {Width:F2} and height {Height:F2}";
        }

        public void Resize(double factor)
        {
            Width *= factor;
            Height *= factor;
        }
    }

    public class Square : Rectangle
    {
        public double Side => Width;

        public Square(string color, double side) : base("Square", color, side, side)
        {
        }

        public override string GetDescription()
        {
            return $"A regular quadrilateral with side {Side:F2}";
        }
    }

    public class Triangle : Shape, IResizable
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(string color, double a, double b, double c) : base("Triangle", color)
        {
            SideA = a;
            SideB = b;
            SideC = c;
        }

        public override double CalculateArea()
        {
            double s = CalculatePerimeter() / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }

        public override string GetDescription()
        {
            return $"A polygon with three sides: {SideA:F2}, {SideB:F2}, {SideC:F2}";
        }

        public void Resize(double factor)
        {
            SideA *= factor;
            SideB *= factor;
            SideC *= factor;
        }
    }
