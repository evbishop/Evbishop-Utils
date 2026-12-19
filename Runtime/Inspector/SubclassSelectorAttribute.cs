using System;
using UnityEngine;

namespace Evbishop.Runtime.Inspector
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SubclassSelectorAttribute : PropertyAttribute
    {
        public SubclassSelectorAttribute() : base(true)
        {
        }
    }
}
