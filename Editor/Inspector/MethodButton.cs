using Evbishop.Runtime.Inspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Evbishop.Editor.Inspector
{
    public class MethodButton
    {
        private readonly MethodInfo _method;
        private readonly ParameterInfo[] _parameters;
        private readonly object[] _arguments;
        private readonly string _label;

        public MethodButton(MethodInfo method)
        {
            _method = method;
            _parameters = method.GetParameters();
            _arguments = _parameters.Select(GetDefault).ToArray();
            _label = ObjectNames.NicifyVariableName(method.Name);
        }

        public static bool IsAvailable(MethodInfo method)
            => Application.isPlaying || !method.GetCustomAttribute<ButtonAttribute>().PlayModeOnly;

        public void Draw(IEnumerable<Object> targets)
        {
            if (!IsAvailable(_method))
                return;

            for (int i = 0; i < _parameters.Length; i++)
                _arguments[i] = DrawArgument(ObjectNames.NicifyVariableName(_parameters[i].Name), _arguments[i]);
            if (!GUILayout.Button(_label))
                return;

            foreach (var target in targets)
            {
                Undo.RecordObject(target, _label);
                _method.Invoke(target, _arguments);
                if (EditorUtility.IsPersistent(target) || !Application.isPlaying)
                    EditorUtility.SetDirty(target);
            }
        }

        private static object GetDefault(ParameterInfo parameter)
        {
            if (parameter.HasDefaultValue)
                return parameter.DefaultValue;
            if (parameter.ParameterType == typeof(string))
                return string.Empty;
            return parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null;
        }

        private static object DrawArgument(string label, object value) => value switch
        {
            string text => EditorGUILayout.TextField(label, text),
            bool flag => EditorGUILayout.Toggle(label, flag),
            int number => EditorGUILayout.IntField(label, number),
            float number => EditorGUILayout.FloatField(label, number),
            _ => value,
        };
    }
}
