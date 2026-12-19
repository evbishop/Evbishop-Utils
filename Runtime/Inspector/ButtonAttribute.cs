using System;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ButtonAttribute : Attribute
    {
        public bool PlayModeOnly { get; set; }
    }
}
