using Evbishop.Runtime.Inspector;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public static bool IsShown(ShowIfAttribute condition, SerializedProperty property)
        {
            var parent = InspectorMembers.GetParent(property, property.serializedObject.targetObject);
            return condition.Values.Contains(InspectorMembers.GetValue(parent, condition.Member));
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => IsShown((ShowIfAttribute)attribute, property)
                ? EditorGUI.GetPropertyHeight(property, label, true)
                : -EditorGUIUtility.standardVerticalSpacing;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsShown((ShowIfAttribute)attribute, property))
                EditorGUI.PropertyField(position, property, label, true);
        }
    }
}
