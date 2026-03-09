using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape
{
    public class Triangle : Shape
    {
        private double sideA;
        private double sideB;
        private double sideC;

        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double sideA, double sideB, double sideC)
        {
            try
            {
                SideA = sideA;
                SideB = sideB;
                SideC = sideC;

                if (sideA <= 0 || SideB <= 0 || SideC <= 0)
                {
                    throw new ArgumentException("введена отрцаительная сторона");
                }

                TriangleChecker();
            }
            catch
            {
                throw new ArgumentException("Можно вводить только числа");
            }
        }
        public void TriangleChecker()
        {
            if (SideA + SideB <= SideC || SideA + SideC <= SideB || SideB + SideC <= SideA)
            {
                throw new ArgumentException("треугольник не сформируется");
            }
        }

        public override double Area()
        {
            double p = Perimeter() / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }

        public override double Perimeter()
        {
            return SideA + SideB + SideC;
        }

        public override string ToString()
        {
            return $"стороны (a, b, c) = {SideA}, {SideB}, {SideC}";
        } 
    }
}
