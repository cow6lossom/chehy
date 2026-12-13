#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace StraightSlashVFX
{
    [CustomEditor(typeof(StraightSlashController))]
    public class StraightSlashControllerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(10);
            StraightSlashController controller = (StraightSlashController)target;

            GUI.backgroundColor = new Color(0.95f, 0.35f, 0.4f);
            if (GUILayout.Button("Play Slash (미리보기 재생)", GUILayout.Height(32)))
            {
                controller.PlaySlash();
                SceneView.RepaintAll();
            }

            GUI.backgroundColor = Color.white;
            if (GUILayout.Button("Apply Settings (설정 즉시 반영)", GUILayout.Height(24)))
            {
                controller.ApplySettings();
                EditorUtility.SetDirty(controller);
            }
        }
    }
}
#endif
