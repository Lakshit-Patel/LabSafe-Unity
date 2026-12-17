using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace LabSafe.Editor
{
    public static class GeometryOptimizer
    {
        const string MeshFolder = "Assets/LabSafe/OptimizedMeshes";
        const string BatchRoot = "Optimized render batches";

        [MenuItem("LabSafe/Optimize Static Geometry")]
        public static void Optimize()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("Stop Play mode first."); return; }
            var room = GameObject.Find("LABSAFE | Training Laboratory");
            if (room == null) { Debug.LogError("Open the LabSafe scene first."); return; }
            if (GameObject.Find(BatchRoot) != null) { Debug.LogWarning("Geometry is already optimized."); return; }
            if (!AssetDatabase.IsValidFolder(MeshFolder))
                AssetDatabase.CreateFolder("Assets/LabSafe", "OptimizedMeshes");
            var groups = new Dictionary<(Material, int, int), List<MeshFilter>>();
            foreach(var mf in room.GetComponentsInChildren<MeshFilter>(false))
            {
                var mr=mf.GetComponent<MeshRenderer>();
                if(mr==null || !mr.enabled || mf.sharedMesh==null || !mf.sharedMesh.isReadable ||
                    mf.sharedMesh.subMeshCount!=1 || mr.sharedMaterials.Length!=1 || mr.sharedMaterial==null)
                    continue;
                if(mf.GetComponentInParent<Hazard>()!=null ||
                   PrefabUtility.IsPartOfPrefabInstance(mf.gameObject) ||
                   mf.gameObject.name.StartsWith("Reviewed marker")) continue;
                Vector3 pos=mf.transform.position;
                int x=pos.x < -1.5f ? -1 : pos.x > 1.5f ? 1 : 0;
                int z=Mathf.Clamp(Mathf.FloorToInt((pos.z+6)/4),0,2);
                var key=(mr.sharedMaterial,x,z);
                if(!groups.TryGetValue(key,out var filters)) groups.Add(key,filters=new List<MeshFilter>());
                filters.Add(mf);
            }
            var parent=new GameObject(BatchRoot);
            parent.transform.SetParent(room.transform,false);
            var state=parent.AddComponent<BatchSourceState>();
            var sources=new List<Renderer>();
            int batches=0;
            foreach(var entry in groups)
            {
                var filters=entry.Value;
                if(filters.Count<2) continue;
                var combined=new Mesh { name=entry.Key.Item1.name+" batch",indexFormat=IndexFormat.UInt32 };
                var data=new CombineInstance[filters.Count];
                for(int i=0;i<filters.Count;i++)
                {
                    data[i].mesh=filters[i].sharedMesh;
                    data[i].transform=parent.transform.worldToLocalMatrix*filters[i].transform.localToWorldMatrix;
                    data[i].subMeshIndex=0;
                }
                combined.CombineMeshes(data,true,true,false);
                combined.RecalculateBounds();
                string clean=entry.Key.Item1.name.Replace(" ","_");
                string path=$"{MeshFolder}/{clean}_{entry.Key.Item2}_{entry.Key.Item3}.asset";
                var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(existing!=null)
                {
                    EditorUtility.CopySerialized(combined,existing);
                    Object.DestroyImmediate(combined);
                    combined=existing;
                }
                else AssetDatabase.CreateAsset(combined,path);
                var go=new GameObject(combined.name);
                go.transform.SetParent(parent.transform,false);
                go.AddComponent<MeshFilter>().sharedMesh=combined;
                var renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=entry.Key.Item1;
                foreach(var mf in filters)
                {
                    var mr=mf.GetComponent<MeshRenderer>();
                    mr.enabled=false;
                    sources.Add(mr);
                }
                batches++;
            }
            state.sourceRenderers=sources.ToArray();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Debug.Log($"LabSafe optimization: {sources.Count} source renderers grouped into {batches} spatial/material mesh batches. Colliders and hazard scripts remain intact. Compare Game Stats before and after.");
        }

        [MenuItem("LabSafe/Restore Original Renderers")]
        public static void Restore()
        {
            if(EditorApplication.isPlaying) return;
            var parent=GameObject.Find(BatchRoot);
            if(parent==null) return;
            var state=parent.GetComponent<BatchSourceState>();
            if(state!=null && state.sourceRenderers!=null)
                foreach(var source in state.sourceRenderers) if(source!=null) source.enabled=true;
            Object.DestroyImmediate(parent);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }
    }
}
