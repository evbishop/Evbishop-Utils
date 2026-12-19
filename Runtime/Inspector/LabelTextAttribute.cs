using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class LabelTextAttribute : PropertyAttribute
    {
        public string Label { get; }

        public LabelTextAttribute(string label) : base(true)
        {
            Label = label;
            order = -70;
        }
    }
}
