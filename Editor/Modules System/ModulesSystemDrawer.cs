using Evbishop.Editor.Inspector;
using Evbishop.Runtime.ModulesSystem;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.ModulesSystem
{
    [CustomPropertyDrawer(typeof(ModulesSystem<>), true)]
    public class ModulesSystemDrawer : PropertyDrawer
    {
        private readonly ReferenceList _list = new(ModuleComponents.Assign);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => _list.GetHeight(GetModules(property), label, GetModuleType());

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
            => _list.Draw(position, GetModules(property), label, GetModuleType());

        private static SerializedProperty GetModules(SerializedProperty property)
            => property.FindPropertyRelative(ModuleComponents.ModulesField);

        private System.Type GetModuleType()
            => ReferenceTypes.GetElementType(InspectorMembers.FindField(fieldInfo.FieldType, ModuleComponents.ModulesField).FieldType);
    }
}
