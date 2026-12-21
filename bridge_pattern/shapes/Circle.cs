using System;
using bridgePattern.colors;
using bridgePattern.shapes.abstraction;

namespace bridgePattern.shapes
{
    public class Circle : Shape
    {
        public Circle(IColor color) : base(color) { }

        public override void Draw()
        {
            Console.WriteLine("Drawing Circle");
            // delegates the color part to the implementation
            color.ApplyColor();
        }
    }
}
