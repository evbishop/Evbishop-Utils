using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MinMaxSliderAttribute : PropertyAttribute
    {
        public int Min { get; }
        public int Max { get; }

        public MinMaxSliderAttribute(int min, int max)
        {
            Min = min;
            Max = max;
        }
    }
}
