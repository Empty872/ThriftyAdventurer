using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ShaderLoadTest : MonoBehaviour
{
    public List<Shader> requiredShaders;
    
#if UNITY_EDITOR
    [MenuItem("Tools/Include Required Shaders")]
    public static void IncludeShaders()
    {
        var graphicsSettings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
        var serializedObject = new SerializedObject(graphicsSettings);
        var arrayProp = serializedObject.FindProperty("m_AlwaysIncludedShaders");
        
        // Добавляем только стандартные шейдеры
        string[] shaderNames = {
            "Sprites/Default",
            "UI/Default",
            "UI/Lit/Bumped",
            "Unlit/Texture",
            "Standard"
        };
        
        foreach (string shaderName in shaderNames)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader != null)
            {
                bool alreadyIncluded = false;
                for (int i = 0; i < arrayProp.arraySize; i++)
                {
                    if (arrayProp.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    {
                        alreadyIncluded = true;
                        break;
                    }
                }
                
                if (!alreadyIncluded)
                {
                    arrayProp.arraySize++;
                    arrayProp.GetArrayElementAtIndex(arrayProp.arraySize - 1).objectReferenceValue = shader;
                }
            }
        }
        
        serializedObject.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }
#endif
}
