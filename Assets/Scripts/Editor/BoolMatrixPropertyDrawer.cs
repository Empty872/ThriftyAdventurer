using UnityEngine;
using UnityEditor;

namespace UnityEditor
{
[CustomPropertyDrawer(typeof(BoolMatrix))]
public class BoolMatrixPropertyDrawer : PropertyDrawer
{
    private int _height;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        Rect newPosition = position;
        SerializedProperty data = property.FindPropertyRelative("_matrix");
        SerializedProperty width = property.FindPropertyRelative("_width");
        SerializedProperty height = property.FindPropertyRelative("_height");
        _height = height.intValue;
        EditorGUI.PropertyField(new Rect(newPosition.x, newPosition.y, position.width, 18), width,
            new GUIContent("Width"));
        newPosition.y += 20f;
        EditorGUI.PropertyField(new Rect(newPosition.x, newPosition.y, position.width, 18), height,
            new GUIContent("Height"));
        newPosition.y += 20f;
        EditorGUI.PrefixLabel(newPosition, new GUIContent("Grid"));
        newPosition.y += 20f;
        data.arraySize = width.intValue;
        var matrixPosition = newPosition;
        for (int x = 0; x < width.intValue; x++)
        {
            SerializedProperty column = data.GetArrayElementAtIndex(x)
                .FindPropertyRelative("_column");
            newPosition.height = 18f;
            newPosition.width = (position.width - 18) / (width.intValue > 1 ? width.intValue - 1 : 0);
            column.arraySize = height.intValue;

            for (int y = 0; y < height.intValue; y++)
            {
                EditorGUI.PropertyField(newPosition, column.GetArrayElementAtIndex(height.intValue - 1 -y), GUIContent.none);
                newPosition.y += 18;
            }

            newPosition.y = matrixPosition.y;
            newPosition.x += 18f;
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return 18f * _height + 60f;
    }
}
}