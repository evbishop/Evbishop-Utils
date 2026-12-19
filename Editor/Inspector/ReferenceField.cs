using Evbishop.Runtime.Inspector;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    public class ReferenceField
    {
        private readonly SerializedProperty _property;
        private readonly GUIContent _label;
        private readonly ShowIfAttribute _showIf;

        public ReferenceField(SerializedProperty property, FieldInfo field)
        {
            _property = property;
            _label = new GUIContent(property.displayName, property.tooltip);
            _showIf = field?.GetCustomAttribute<ShowIfAttribute>();
            Column = field?.GetCustomAttribute<ColumnAttribute>()?.Column ?? -1;
        }

        public int Column { get; }
        public float Height => EditorGUI.GetPropertyHeight(_property, _label, true);
        public bool IsShown => _showIf == null || ShowIfDrawer.IsShown(_showIf, _property);

        public void Draw(Rect rect) => EditorGUI.PropertyField(rect, _property, _label, true);
    }
}
