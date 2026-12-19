using System;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ShowInInspectorAttribute : Attribute
    {
        public float Size { get; }

        public ShowInInspectorAttribute(float size = 64f)
        {
            Size = size;
        }
    }
}
