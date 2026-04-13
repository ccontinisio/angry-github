using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelManager))]
public class LevelManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var levelManager = (LevelManager)target;

        ValidateScene("Next Level", levelManager.nextLevelName);
        ValidateScene("Previous Level", levelManager.previousLevelName);
    }

    private void ValidateScene(string label, string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
            return;

        bool found = false;
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && System.IO.Path.GetFileNameWithoutExtension(scene.path) == sceneName)
            {
                found = true;
                break;
            }
        }

        if (!found)
        {
            EditorGUILayout.HelpBox(
                $"{label} \"{sceneName}\" is not in the Scene List. Add it via File > Build Profile > Scene List.",
                MessageType.Error);
        }
    }
}
