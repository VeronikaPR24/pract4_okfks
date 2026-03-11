using GeometryShape;
namespace TestProjectGeometryShape_2
{
    public class UnitTest1
    {
        const double sideA = 3;
        const double sideB = 4;
        const double sideC = 5;
        const double expectedPerimeterFail = 12;
        [Fact]
        public void CalculateTestTriangle_Area()
        {
            double expectedArea = (sideA + sideB + sideC) / 2;
            Triangle triangle = new(sideA, sideB, sideC);
            Assert.Equal(expectedArea, triangle.Area());
        }
        [Fact]
        public void CalculateTestTriangle_Perimeter()
        {
            double expectedPerimeter = sideA + sideB + sideC;
            Triangle triangle = new(sideA, sideB, sideC);
            Assert.Equal(expectedPerimeter, triangle.Perimeter());
        }

        [Fact]
        public void CalculateTestTriangle_PerimeterFail()
        {
            Triangle triangle = new(sideA, sideB, sideC);
            Assert.Equal(expectedPerimeterFail, triangle.Perimeter());
        }
    }
}