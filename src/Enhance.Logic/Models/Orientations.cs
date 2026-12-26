using System.Collections.Generic;

namespace Enhance.Logic.Models
{
    public static class Orientations
    {
        public static readonly Orientation Portrait = new Orientation("Portrait", 0);
        public static readonly Orientation Landscape = new Orientation("Landscape", 1);

        public static List<Orientation> List
        {
            get { return new List<Orientation> { Portrait, Landscape };}
        }
    }

    public class Orientation
    {
        public Orientation(string name, int direction)
        {
            Name = name;
            Direction = direction;
        }

        public string Name { get; private set; }
        public int Direction { get; private set; }
    }
}
