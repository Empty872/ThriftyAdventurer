using UnityEngine;
using UnityEditor;
using System.Collections;

[CustomPropertyDrawer(typeof(FixedSizeListAttribute))]
public class FixedSizeListDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Получение атрибута
        FixedSizeListAttribute fixedSize = (FixedSizeListAttribute)attribute;

        // Проверяем, что это массив или список
        if (
            // property.isArray
            // && 
            property.propertyType == SerializedPropertyType.Generic
            )
        {
            // Обновляем размер массива
            property.arraySize = fixedSize.Size;

            // Рисуем массив как обычно
            EditorGUI.PropertyField(position, property, label, true);
        }
        else
        {
            EditorGUI.LabelField(position, label.text, "Используйте [FixedSizeList] только с массивами или списками.");
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, true);
    }
}