using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SeeBoxColliders : MonoBehaviour
{
    public List<BoxCollider> colliders;
    
    public bool debug, seeColliders = true;
    
    void Refresh()
    {
        colliders = new();
        colliders = GetComponentsInChildren<BoxCollider>().ToList();
    }

    void OnDrawGizmos()
    {
        if(colliders.Count <= 0 || !seeColliders) return;
        
        Gizmos.color = Color.green;

        foreach (var col in colliders)
        {
            if (col == null)
            {
                Refresh();
                return;
            }
            Gizmos.matrix = col.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(col.center, col.size);
        }
    }

    [ContextMenu("Debug")]
    void Debug()
    {
        debug = !debug;
    }
    
    #if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(SeeBoxColliders))]
    class SeeBoxCollidersEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            SeeBoxColliders sbc = (SeeBoxColliders)target;
            
            UnityEditor.EditorGUILayout.HelpBox("You cna right click and click on 'Debug' to see the list", UnityEditor.MessageType.Info);
            
            sbc.seeColliders = UnityEditor.EditorGUILayout.Toggle("See Colliders", sbc.seeColliders);
            
            if(sbc.debug)
                using (new UnityEditor.EditorGUI.DisabledGroupScope(true))
                    UnityEditor.EditorGUILayout.PropertyField(serializedObject.FindProperty("colliders"), true);
            
            if(GUILayout.Button("Refresh"))
                sbc.Refresh();
        }
    }
    #endif
}
