using Evbishop.Runtime.Inspector;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer
    {
        private const float NumberWidth = 40f;
        private const float Gap = 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var limits = (MinMaxSliderAttribute)attribute;
            using var scope = new EditorGUI.PropertyScope(position, label, property);
            var line = EditorGUI.PrefixLabel(position, scope.content);
            var minRect = new Rect(line.x, line.y, NumberWidth, line.height);
            var maxRect = new Rect(line.xMax - NumberWidth, line.y, NumberWidth, line.height);
            var sliderRect = Rect.MinMaxRect(minRect.xMax + Gap, line.y, maxRect.x - Gap, line.yMax);

            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            var value = property.vector2IntValue;
            EditorGUI.BeginChangeCheck();
            float min = EditorGUI.IntField(minRect, value.x);
            float max = EditorGUI.IntField(maxRect, value.y);
            EditorGUI.MinMaxSlider(sliderRect, ref min, ref max, limits.Min, limits.Max);
            if (EditorGUI.EndChangeCheck())
            {
                int newMin = Mathf.Clamp(Mathf.RoundToInt(min), limits.Min, limits.Max);
                int newMax = Mathf.Clamp(Mathf.RoundToInt(max), newMin, limits.Max);
                property.vector2IntValue = new Vector2Int(newMin, newMax);
            }
            EditorGUI.indentLevel = indent;
        }
    }
}
