using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Inheritance_Practice
{
    internal class Rectangle : Shape
    {
        private double width;
        private double length;
        public double Width
        {
            get { return width; }
            set { if (value < 0) throw new ArgumentOutOfRangeException(); }
        }
        public double Length
        {
            get { return length; }
            set { if (value < 0) throw new ArgumentOutOfRangeException(); }
        }
        public Rectangle(double w, double l) : base("Rectangle")
        {
            Width = w;
            Length = l;
        }
        public override double CalculateArea()
        {
            return Width * Length;
        }
        public override double CalculatePerimeter()
        {
            return Width+Width+Length+Length;
        }
    }
}

