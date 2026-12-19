using Evbishop.Runtime.Inspector;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(OnValueChangedAttribute))]
    public class OnValueChangedDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => EditorGUI.GetPropertyHeight(property, label, true);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(position, property, label, true);
            if (!EditorGUI.EndChangeCheck())
                return;

            var serializedObject = property.serializedObject;
            serializedObject.ApplyModifiedProperties();
            foreach (var target in serializedObject.targetObjects)
            {
                var owner = InspectorMembers.GetParent(property, target);
                var method = InspectorMembers.FindMethod(owner.GetType(), ((OnValueChangedAttribute)attribute).Method);
                Undo.RecordObject(target, $"Change {property.displayName}");
                method.Invoke(owner, null);
                EditorUtility.SetDirty(target);
            }
            serializedObject.Update();
        }
    }
}
