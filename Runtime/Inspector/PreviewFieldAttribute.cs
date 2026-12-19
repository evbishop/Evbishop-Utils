using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class PreviewFieldAttribute : PropertyAttribute
    {
        public float Size { get; }

        public PreviewFieldAttribute(float size)
        {
            Size = size;
        }
    }
}
