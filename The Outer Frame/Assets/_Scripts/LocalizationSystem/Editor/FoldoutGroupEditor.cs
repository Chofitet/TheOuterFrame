using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Reflection;

[CustomEditor(typeof(DataType), true)]
public class FoldoutGroupEditor : Editor
{
    private bool showLocalizeNotes = false;

    public override void OnInspectorGUI()
    {

        Debug.Log("FoldoutGroupEditor está dibujando: " + target.GetType().Name);

        serializedObject.Update();

        var normalProperties = new List<SerializedProperty>();
        var groupedProperties = new List<SerializedProperty>();

        SerializedProperty iterator = serializedObject.GetIterator();

        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (iterator.propertyPath == "m_Script")
            {
                normalProperties.Add(iterator.Copy());
                continue;
            }

            FieldInfo field = GetField(target.GetType(), iterator.name);

            if (field != null &&
                field.GetCustomAttribute<FoldoutGroupAttribute>() != null)
            {
                groupedProperties.Add(iterator.Copy());
            }
            else
            {
                normalProperties.Add(iterator.Copy());
            }
        }

        // Draw Localize Notes first
        if (groupedProperties.Count > 0)
        {
            showLocalizeNotes = EditorGUILayout.Foldout(
                showLocalizeNotes,
                "Localize Notes",
                true
            );

            if (showLocalizeNotes)
            {
                EditorGUI.indentLevel++;

                foreach (var property in groupedProperties)
                    EditorGUILayout.PropertyField(property, true);

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space();
        }

        // Draw regular properties
        foreach (var property in normalProperties)
        {
            if (property.name == "m_Script")
                GUI.enabled = false;

            EditorGUILayout.PropertyField(property, true);

            GUI.enabled = true;
        }

        serializedObject.ApplyModifiedProperties();
    }

    private FieldInfo GetField(System.Type type, string fieldName)
    {
        while (type != null)
        {
            FieldInfo field = type.GetField(
                fieldName,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly
            );

            if (field != null)
                return field;

            type = type.BaseType;
        }

        return null;
    }
}