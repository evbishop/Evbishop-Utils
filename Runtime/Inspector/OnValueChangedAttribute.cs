using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class OnValueChangedAttribute : PropertyAttribute
    {
        public string Method { get; }

        public OnValueChangedAttribute(string method) : base(true)
        {
            Method = method;
            order = -80;
        }
    }
}
