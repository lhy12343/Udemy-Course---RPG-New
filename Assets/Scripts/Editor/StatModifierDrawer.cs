using UnityEditor;
using UnityEngine;

// 让 Inspector 里 StatModifier 的每条加成清晰分开显示
// （Unity 6 默认渲染 List<StatModifier> 时常把元素挤成一团，这里强制每行一个）
[CustomPropertyDrawer(typeof(StatModifier))]
public class StatModifierDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty valueProp = property.FindPropertyRelative("value");
        SerializedProperty sourceProp = property.FindPropertyRelative("source");

        const float labelWidth = 52f;
        const float gap = 8f;

        // 数值：Label + 输入框
        Rect valueLabelRect = new Rect(position.x, position.y, labelWidth, position.height);
        Rect valueRect = new Rect(position.x + labelWidth, position.y, 55f, position.height);
        EditorGUI.LabelField(valueLabelRect, "Value");
        EditorGUI.PropertyField(valueRect, valueProp, GUIContent.none);

        // 来源：Label + 输入框
        float srcX = valueRect.xMax + gap;
        Rect srcLabelRect = new Rect(srcX, position.y, labelWidth, position.height);
        Rect srcRect = new Rect(srcX + labelWidth, position.y, position.xMax - (srcX + labelWidth), position.height);
        EditorGUI.LabelField(srcLabelRect, "Source");
        EditorGUI.PropertyField(srcRect, sourceProp, GUIContent.none);

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }
}
