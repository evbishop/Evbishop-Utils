using Evbishop.Runtime.Inspector;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    public class ShownProperty
    {
        private readonly PropertyInfo _property;
        private readonly float _size;
        private readonly string _label;

        public ShownProperty(PropertyInfo property)
        {
            _property = property;
            _size = property.GetCustomAttribute<ShowInInspectorAttribute>().Size;
            _label = ObjectNames.NicifyVariableName(property.Name);
        }

        public void Draw(Object target)
        {
            object value = _property.GetValue(target);
            if (value is not Texture texture)
            {
                EditorGUILayout.LabelField(_label, value?.ToString() ?? string.Empty);
                return;
            }

            if (texture == null)
                return;

            var line = EditorGUILayout.GetControlRect(true, _size);
            var image = EditorGUI.PrefixLabel(line, new GUIContent(_label));
            image.width = Mathf.Min(image.width, _size * texture.width / texture.height);
            GUI.DrawTexture(image, texture, ScaleMode.ScaleToFit);
        }
    }
}
