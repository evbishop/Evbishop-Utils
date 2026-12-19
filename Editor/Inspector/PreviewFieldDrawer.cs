using Evbishop.Runtime.Inspector;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(PreviewFieldAttribute))]
    public class PreviewFieldDrawer : PropertyDrawer
    {
        private float Size => ((PreviewFieldAttribute)attribute).Size;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => Mathf.Max(Size, EditorGUIUtility.singleLineHeight);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using var scope = new EditorGUI.PropertyScope(position, label, property);
            var field = EditorGUI.PrefixLabel(position, scope.content);
            field.width = Size;
            var type = fieldInfo.FieldType;
            if (type.IsArray)
                type = type.GetElementType();
            else if (type.IsGenericType)
                type = type.GetGenericArguments()[0];

            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            EditorGUI.BeginChangeCheck();
            EditorGUI.showMixedValue = property.hasMultipleDifferentValues;
            var value = EditorGUI.ObjectField(field, property.objectReferenceValue, type, false);
            EditorGUI.showMixedValue = false;
            if (EditorGUI.EndChangeCheck())
                property.objectReferenceValue = value;
            EditorGUI.indentLevel = indent;
        }
    }
}
