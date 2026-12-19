using Evbishop.Runtime.Inspector;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(LabelTextAttribute))]
    public class LabelTextDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => EditorGUI.GetPropertyHeight(property, GetLabel(label), true);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
            => EditorGUI.PropertyField(position, property, GetLabel(label), true);

        private GUIContent GetLabel(GUIContent label) => new(((LabelTextAttribute)attribute).Label, label.tooltip);
    }
}
