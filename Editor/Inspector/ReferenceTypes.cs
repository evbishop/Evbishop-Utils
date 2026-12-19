using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace Evbishop.Editor.Inspector
{
    public static class ReferenceTypes
    {
        public static Type GetElementType(Type listType)
            => listType.IsArray ? listType.GetElementType() : listType.GetGenericArguments()[0];

        public static IEnumerable<Type> GetCreatableTypes(Type baseType)
            => TypeCache.GetTypesDerivedFrom(baseType)
                .Append(baseType)
                .Where(type => !type.IsAbstract && !type.IsGenericType && type.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(GetLabel);

        public static string GetLabel(Type type)
            => type.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName
                ?? ObjectNames.NicifyVariableName(type.Name);
    }
}
