using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LuaWindow))]
public class LuaWindowEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector (Fields, Lists, etc.)
        base.OnInspectorGUI();

        LuaWindow script = (LuaWindow)target;

        GUILayout.Space(10); // Add some spacing

        if (GUILayout.Button("Auto Bind UI Components"))
        {
            // Register Undo so the user can Ctrl+Z the changes
            Undo.RecordObject(script, "Auto Bind UI");
            
            script.AutoBind();
            
            // Mark the object as dirty to ensure changes are saved
            EditorUtility.SetDirty(script);
        }
    }
}
