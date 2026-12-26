using System;
using System.Collections.Generic;
using System.Linq;

namespace Enhance.Logic.Models
{
    /// <summary>
    /// The values that a scanner accepts for one of its settings
    /// </summary>
    public class SupportedValues
    {
        private readonly Func<double, int> getNearest;

        private SupportedValues(Func<double, int> getNearest)
        {
            this.getNearest = getNearest;
        }

        /// <summary>
        /// For settings where the scanner does not say what it accepts
        /// </summary>
        public static SupportedValues Any()
        {
            return new SupportedValues(Round);
        }

        public static SupportedValues Range(int minimum, int maximum, int step)
        {
            step = Math.Max(1, step);
            var lastStep = Math.Max(0, (maximum - minimum) / step);

            return new SupportedValues(value =>
            {
                var steps = Round((value - minimum) / step);
                return minimum + Math.Max(0, Math.Min(lastStep, steps)) * step;
            });
        }

        public static SupportedValues List(IEnumerable<int> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            if (sorted.Count == 0) return Any();

            return new SupportedValues(value => sorted.OrderBy(v => Math.Abs(v - value)).First());
        }

        public int Nearest(double value)
        {
            return getNearest(value);
        }

        private static int Round(double value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }
    }
}
