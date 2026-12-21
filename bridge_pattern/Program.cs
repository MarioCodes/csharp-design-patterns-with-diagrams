using bridgePattern.colors;
using bridgePattern.shapes;
using bridgePattern.shapes.abstraction;

namespace bridgePattern
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 2 shapes x 2 colors without 4 classes. a new color or shape is just one more class
            Shape redCircle = new Circle(new RedColor());
            redCircle.Draw();

            Shape blueSquare = new Square(new BlueColor());
            blueSquare.Draw();
        }
    }
}
