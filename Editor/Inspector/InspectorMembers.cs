using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Evbishop.Editor.Inspector
{
    public static class InspectorMembers
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public
            | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private const string ArrayElement = ".Array.data[";

        public static object GetParent(SerializedProperty property, Object target)
        {
            string path = property.propertyPath;
            if (path.EndsWith("]"))
                path = path[..path.LastIndexOf(ArrayElement, StringComparison.Ordinal)];
            var tokens = path.Replace(ArrayElement, ".[").Split('.');
            object current = target;
            foreach (string token in tokens.SkipLast(1))
            {
                current = token[0] == '['
                    ? ((IList)current)[int.Parse(token[1..^1])]
                    : GetValue(current, token);
            }
            return current;
        }

        public static object GetValue(object owner, string name)
        {
            foreach (var type in GetHierarchy(owner.GetType()))
            {
                var field = type.GetField(name, Flags);
                if (field != null)
                    return field.GetValue(owner);

                var property = type.GetProperty(name, Flags);
                if (property != null)
                    return property.GetValue(owner);
            }
            throw new MissingMemberException(owner.GetType().FullName, name);
        }

        public static FieldInfo FindField(Type type, string name)
            => GetHierarchy(type).Select(declaring => declaring.GetField(name, Flags)).FirstOrDefault(field => field != null);

        public static MethodInfo FindMethod(Type type, string name)
            => GetHierarchy(type)
                .Select(declaring => declaring.GetMethod(name, Flags, null, Type.EmptyTypes, null))
                .FirstOrDefault(method => method != null);

        public static IEnumerable<MethodInfo> GetMethods<T>(Type type) where T : Attribute
            => GetHierarchy(type).Reverse()
                .SelectMany(declaring => declaring.GetMethods(Flags))
                .Where(method => method.IsDefined(typeof(T), false));

        public static IEnumerable<PropertyInfo> GetProperties<T>(Type type) where T : Attribute
            => GetHierarchy(type).Reverse()
                .SelectMany(declaring => declaring.GetProperties(Flags))
                .Where(property => property.IsDefined(typeof(T), false));

        private static IEnumerable<Type> GetHierarchy(Type type)
        {
            for (; type != null; type = type.BaseType)
                yield return type;
        }
    }
}
