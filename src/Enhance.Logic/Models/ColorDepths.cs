using System.Collections.Generic;

namespace Enhance.Logic.Models
{
    public static class ColorDepths
    {
        public static readonly ColorDepth BlackAndWhite = new ColorDepth("Black and White", 4, 1);
        public static readonly ColorDepth Greyscale = new ColorDepth("Greyscale", 2, 8);
        public static readonly ColorDepth Color = new ColorDepth("Color", 1, 24);

        public static List<ColorDepth> List
        {
            get { return new List<ColorDepth> { BlackAndWhite, Greyscale, Color };}
        }
    }

    public class ColorDepth
    {
        public ColorDepth(string name, int value, int bpp)
        {
            Name = name;
            Value = value;
            BitsPerPixel = bpp;
        }

        public string Name { get; private set; }
        public int Value { get; private set; }
        public int BitsPerPixel { get; private set; }
    }
}
