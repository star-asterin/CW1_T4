using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyAi))]
public class EnemyAIEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EnemyAi enemyAI = (EnemyAi)target;

        // Live FSM Status Banner
        EditorGUILayout.Space(4);
        string statusText = Application.isPlaying
            ? $"Active FSM State: {enemyAI.currentState}"
            : "Active FSM State: (Enter Play Mode to observe)";
        EditorGUILayout.HelpBox(statusText, MessageType.Info);

        // Validation Warning if Waypoints are missing
        if (enemyAI.waypoints == null || enemyAI.waypoints.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No waypoints assigned! The AI will stand idle during Patrol until waypoints are added.",
                MessageType.Warning
            );
        }

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Waypoint Automation Tools", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Add Waypoint at Enemy"))
        {
            CreateWaypoint(enemyAI);
        }

        if (GUILayout.Button("Clear All Waypoints"))
        {
            ClearWaypoints(enemyAI);
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);

        // Draw standard serialized fields underneath
        DrawDefaultInspector();
    }

    private void CreateWaypoint(EnemyAi enemyAI)
    {
        Undo.RecordObject(enemyAI, "Add AI Waypoint");

        GameObject wpObj = new GameObject($"{enemyAI.gameObject.name}_Waypoint_{enemyAI.waypoints.Count + 1}");
        Undo.RegisterCreatedObjectUndo(wpObj, "Create Waypoint Object");

        wpObj.transform.position = enemyAI.transform.position;
        enemyAI.waypoints.Add(wpObj.transform);

        EditorUtility.SetDirty(enemyAI);
        Selection.activeGameObject = wpObj;
    }

    private void ClearWaypoints(EnemyAi enemyAI)
    {
        Undo.RecordObject(enemyAI, "Clear AI Waypoints");

        for (int i = enemyAI.waypoints.Count - 1; i >= 0; i--)
        {
            if (enemyAI.waypoints[i] != null)
            {
                Undo.DestroyObjectImmediate(enemyAI.waypoints[i].gameObject);
            }
        }

        enemyAI.waypoints.Clear();
        EditorUtility.SetDirty(enemyAI);
    }
}