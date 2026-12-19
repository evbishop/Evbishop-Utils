using System;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class FoldoutGroupAttribute : Attribute
    {
        public string Name { get; }

        public FoldoutGroupAttribute(string name)
        {
            Name = name;
        }
    }
}
