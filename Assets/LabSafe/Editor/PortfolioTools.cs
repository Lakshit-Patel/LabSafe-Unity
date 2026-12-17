using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LabSafe.Editor
{
    public static class PortfolioTools
    {
        [MenuItem("LabSafe/Generate V3 and Run QA")]
        public static void GenerateAndQA()
        {
            LabBuilder.Build();
            GeometryOptimizer.Optimize();
            Validate();
        }
        [MenuItem("LabSafe/Validate Scene")]
        public static void Validate()
        {
            var stations=UnityEngine.Object.FindObjectsByType<Hazard>();
            var player=UnityEngine.Object.FindAnyObjectByType<TraineeController>();
            var cart=GameObject.Find("Utility Cart | Imported OBJ asset");
            bool ok=stations.Length==4 && stations.All(h=>!string.IsNullOrWhiteSpace(h.choiceA) && !string.IsNullOrWhiteSpace(h.choiceB) && h.GetComponent<Collider>()!=null)
                && player!=null && player.eyes!=null && player.stations!=null && player.stations.Length==4 && cart!=null;
            Debug.Log($"LabSafe V3 structural QA: {(ok?"PASS":"FAIL")} | checkpoints {stations.Length}/4 | camera {player?.eyes!=null} | imported cart {cart!=null}");
            if(!ok) throw new Exception("LabSafe V3 structural QA failed.");
        }
        [MenuItem("LabSafe/Build Windows Desktop")]
        public static void BuildWindows()
        {
            Validate();
            string path=Path.Combine("Builds","Windows","LabSafe.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var options=new BuildPlayerOptions
            {
                scenes=new[]{"Assets/LabSafe/Scenes/LabSafe.unity"},
                locationPathName=path,
                target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.None
            };
            var report=BuildPipeline.BuildPlayer(options);
            Debug.Log("LabSafe Windows build result: "+report.summary.result);
            if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Windows build failed.");
        }
        public static void BatchGenerateBuild()
        {
            GenerateAndQA();
            BuildWindows();
        }
    }
}

