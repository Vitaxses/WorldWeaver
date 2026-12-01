using TeamCherry.SharedUtils;
using UnityEditor;
using UnityEngine;

namespace WorldWeaver.Editor
{
    [CustomPropertyDrawer(typeof(PlayerDataFieldAttribute))]
    public class PlayerDataFieldEditor : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attr = (PlayerDataFieldAttribute)attribute;
            bool valid = IsValid(attr, property.stringValue, out string msg);

            var fieldRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(fieldRect, property, label);

            if (valid)
                return;

            var helpRect = new Rect(position.x, fieldRect.yMax + 2, position.width, position.height - fieldRect.height - 2);
            EditorGUI.HelpBox(helpRect, msg, MessageType.Warning);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var attr = (PlayerDataFieldAttribute)attribute;
            var h = EditorGUIUtility.singleLineHeight;

            if (property.propertyType == SerializedPropertyType.String && !IsValid(attr, property.stringValue, out _))
                h += 2 + EditorGUIUtility.singleLineHeight * 2;

            return h;
        }

        private static bool IsValid(PlayerDataFieldAttribute attr, string value, out string error)
        {
            error = string.Empty;

            if (string.IsNullOrEmpty(value))
            {
                if (attr.IsRequired)
                {
                    error = "This field is required.";
                    return false;
                }
                return true;
            }

            if (!VariableExtensions.VariableExists<PlayerData>(value, attr.FieldType))
            {
                error = $"{value} is not a valid {attr.FieldType.Name.ToLower()} variable.";
                return false;
            }

            return true;
        }
    }   
}