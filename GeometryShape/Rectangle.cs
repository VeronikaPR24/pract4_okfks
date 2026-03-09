using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape
{
    public class Rectangle : Shape
    {
        private double width;
        private double height;

        public double Width { get; set; }
        private double Height { get; set; }

        public Rectangle(double width, double height)
        {
            try
            {
                Width = width;
                Height = height;

                if (Height <= 0 || Width <= 0)
                    throw new ArgumentException("Введена отрицательная сторона");
            }
            catch
            {
                throw new ArgumentException("Можно вводить только числа");
            }
        }

        public override double Area()
        {
            return Width * Height;
        }

        public override double Perimeter()
        {
           return  2 * (Width + Height);
        }

        public override string ToString()
        {
            return $"прямоуголник: ширина = {Width}, высота = {Height}";
        } 
    }
}