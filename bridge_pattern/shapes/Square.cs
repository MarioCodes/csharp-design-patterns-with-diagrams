using System;
using bridgePattern.colors;
using bridgePattern.shapes.abstraction;

namespace bridgePattern.shapes
{
    public class Square : Shape
    {
        public Square(IColor color) : base(color) { }

        public override void Draw()
        {
            Console.WriteLine("Drawing Square");
            color.ApplyColor();
        }
    }
}
