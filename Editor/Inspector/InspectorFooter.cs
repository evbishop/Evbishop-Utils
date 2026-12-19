using Evbishop.Runtime.Inspector;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    public class InspectorFooter
    {
        private readonly SerializedObject _serializedObject;
        private readonly ShownProperty[] _properties;
        private readonly MethodButton[] _buttons;

        public InspectorFooter(SerializedObject serializedObject)
        {
            _serializedObject = serializedObject;
            var type = serializedObject.targetObject.GetType();
            _properties = InspectorMembers.GetProperties<ShowInInspectorAttribute>(type)
                .Select(property => new ShownProperty(property)).ToArray();
            _buttons = InspectorMembers.GetMethods<ButtonAttribute>(type)
                .Select(method => new MethodButton(method)).ToArray();
        }

        public bool IsEmpty => _properties.Length == 0 && _buttons.Length == 0;

        public void Draw()
        {
            if (!_serializedObject.isEditingMultipleObjects)
            {
                foreach (var property in _properties)
                    property.Draw(_serializedObject.targetObject);
            }

            EditorGUI.BeginChangeCheck();
            foreach (var button in _buttons)
                button.Draw(_serializedObject.targetObjects);
            if (EditorGUI.EndChangeCheck())
                _serializedObject.Update();
        }
    }
}
