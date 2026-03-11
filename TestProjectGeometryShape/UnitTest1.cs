using GeometryShape;
namespace TestProjectGeometryShape
{
    public class UnitTest1
    {
        const double width = 3;
        const double height = 5;

        [Theory]
        [InlineData(0, 5)]
        [InlineData(5, 0)]
        [InlineData(0, 0)]
        [InlineData(-2, 5)]
        [InlineData(5, -3)]
        [InlineData(-1, -1)]
        public void CreateRectangle(double width, double height)
        {
            Assert.Throws<ArgumentException>(() => new Rectangle(width, height));
        }

        [Theory]
        [InlineData(5, 1, 2)]
        [InlineData(0, 4, 5)]
        [InlineData(-3, 4, 5)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, -2, -3)]
        public void CreateTriangle(double a, double b, double c)
        {
            Assert.Throws<ArgumentException>(() => new Triangle(a, b, c));
        }

        [Fact]
        public void CalculateTestRectangle_Area()
        {
            double expectedArea = width * height;
            Rectangle rectangle = new(width, height);
            Assert.Equal(expectedArea, rectangle.Area());
        }
        [Fact]
        public void CalculateTestRectangle_Perimeter()
        {
            double expectedPerimeter = (width * 2) + (height * 2);
            Rectangle rectangle = new(width, height);
            Assert.Equal(expectedPerimeter, rectangle.Perimeter());
        }
    }
}