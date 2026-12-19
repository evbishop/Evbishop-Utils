using System;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ColumnAttribute : Attribute
    {
        public int Column { get; }

        public ColumnAttribute(int column)
        {
            Column = column;
        }
    }
}
