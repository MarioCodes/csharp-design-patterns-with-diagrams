using bridgePattern.colors;

namespace bridgePattern.shapes.abstraction
{
    // abstraction side of the bridge. each shape CONTAINS its color instead of having a class per combination (RedCircle, BlueSquare...)
    public abstract class Shape
    {
        protected readonly IColor color;

        protected Shape(IColor color)
        {
            this.color = color;
        }

        public abstract void Draw();
    }
}
