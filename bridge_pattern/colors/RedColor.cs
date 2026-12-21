using System;

namespace bridgePattern.colors
{
    public class RedColor : IColor
    {
        public void ApplyColor()
        {
            Console.WriteLine("Applying Red Color");
        }
    }
}
