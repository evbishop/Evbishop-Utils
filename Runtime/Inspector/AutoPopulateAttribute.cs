using System;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class AutoPopulateAttribute : Attribute
    {
        public string Folder { get; }

        public AutoPopulateAttribute(string folder)
        {
            Folder = folder;
        }
    }
}
