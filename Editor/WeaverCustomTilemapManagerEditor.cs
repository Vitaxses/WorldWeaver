using UnityEditor;
using UnityEngine;
using WorldWeaver.Data.MonoBehaviours;

namespace WorldWeaver.Editor
{
    [CustomEditor(typeof(WeaverCustomTilemapManager))]
    public class WeaverCustomTilemapManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (GUILayout.Button("Bake"))
            {
                ((WeaverCustomTilemapManager)target).Bake();
                EditorUtility.SetDirty(target);
            }
        }
    }
}
