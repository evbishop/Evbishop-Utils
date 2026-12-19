using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ShowIfAttribute : PropertyAttribute
    {
        public string Member { get; }
        public object[] Values { get; }

        public ShowIfAttribute(string member, params object[] values) : base(true)
        {
            Member = member;
            Values = values.Length > 0 ? values : new object[] { true };
            order = -100;
        }
    }
}
