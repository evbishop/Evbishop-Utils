using Evbishop.Runtime.Inspector;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(SubclassSelectorAttribute))]
    public class SubclassSelectorDrawer : PropertyDrawer
    {
        private readonly ReferenceList _list = new();

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => _list.GetHeight(property, label, ReferenceTypes.GetElementType(fieldInfo.FieldType));

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
            => _list.Draw(position, property, label, ReferenceTypes.GetElementType(fieldInfo.FieldType));
    }
}
