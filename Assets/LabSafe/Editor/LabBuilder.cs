using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LabSafe.Editor
{
    public static class LabBuilder
    {
        const string Base = "Assets/LabSafe";
        static Transform room;
        static Material floor, wall, steel, dark, glass, teal, white, amber, red, rubber, blue;
        static readonly List<Hazard> hazards = new List<Hazard>();

        [MenuItem("LabSafe/Build Training Laboratory")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureFolder(Base, "Materials");
            EnsureFolder(Base, "Scenes");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            hazards.Clear();
            floor = Mat("Epoxy floor",new Color(.32f,.40f,.43f),.38f);
            wall = Mat("Warm porcelain",new Color(.80f,.84f,.81f),.16f);
            steel = Mat("Brushed equipment",new Color(.44f,.49f,.52f),.50f);
            dark = Mat("Graphite",new Color(.055f,.085f,.095f),.32f);
            glass = Mat("Opaque blue glass",new Color(.23f,.58f,.69f),.70f);
            teal = Mat("Teal signage",new Color(.03f,.38f,.39f),.30f);
            white = Mat("Clean white",new Color(.89f,.94f,.94f),.30f);
            amber = Mat("Warning amber",new Color(.98f,.62f,.12f),.30f);
            red = Mat("Hazard red",new Color(.76f,.12f,.11f),.20f);
            rubber = Mat("Rubber",new Color(.08f,.10f,.11f),.10f);
            blue = Mat("Blue equipment",new Color(.10f,.25f,.52f),.35f);

            room = new GameObject("LABSAFE | Training Laboratory").transform;
            Box("Floor", 0,-.10f,0, 10,.20f,12, floor);
            Box("Ceiling",0,3.4f,0,10,.12f,12,wall);
            Box("Back wall",0,1.7f,6,10,3.4f,.18f,wall);
            Box("Entrance wall",0,1.7f,-6,10,3.4f,.18f,wall);
            Box("Left wall",-5,1.7f,0,.18f,3.4f,12,wall);
            Box("Right wall",5,1.7f,0,.18f,3.4f,12,wall);
            foreach(int side in new[]{-1,1})
            {
                Box("Wall base",side*4.87f,.12f,0,.10f,.24f,12,dark);
                Box("Wall accent",side*4.86f,2.72f,0,.06f,.11f,12,teal);
            }
            Box("Back accent",0,2.72f,5.87f,10,.11f,.06f,teal);
            Box("Aisle guide left",-1.55f,.015f,0,.055f,.025f,10,teal,false);
            Box("Aisle guide right",1.55f,.015f,0,.055f,.025f,10,teal,false);
            Box("Exit door",3.25f,1.05f,5.87f,1.25f,2.10f,.10f,dark);
            Box("Door window",3.25f,1.48f,5.80f,.58f,.55f,.04f,glass);
            Box("Exit sign panel",3.25f,2.43f,5.78f,1.35f,.36f,.08f,teal);
            Label("EXIT",3.25f,2.43f,5.72f,.24f,Color.white);
            Box("Main sign panel",-1.1f,2.48f,5.78f,5.0f,.52f,.08f,dark);
            Label("LABSAFE  /  LAB 01",-1.1f,2.48f,5.72f,.32f,Color.white);
            Label("REVIEW ALL FOUR SAFETY STATIONS",-1.1f,2.08f,5.77f,.15f,dark.color);

            for(int i=0;i<3;i++)
            {
                float z=-3.4f+i*3.4f;
                Bench(-3.55f,z,1.65f,2.7f);
                Bench(3.55f,z,1.65f,2.7f);
            }
            Bench(-1.1f,4.65f,3.2f,1.5f);
            // Apparatus: deliberately simplified original geometry, all dimensions in metres.
            Microscope(-3.55f,-3.7f);
            Microscope(-3.55f,-.30f);
            Instrument(3.55f,-3.7f,"CENTRIFUGE");
            Instrument(3.55f,-.30f,"ANALYZER");
            Sink(-3.55f,3.4f);
            Instrument(-1.1f,4.65f,"PCR");
            for(int i=0;i<5;i++) Bottle(-3.43f+i*.20f,1.05f,1.15f, i%2==0?blue:teal);
            Box("Storage cabinet",4.25f,1.0f,4.12f,1.05f,2f,.92f,steel);
            Box("Cabinet door",4.25f,1.02f,3.64f,.91f,1.88f,.06f,white);
            Box("Cabinet handle",4.53f,1.05f,3.58f,.04f,.26f,.06f,dark);
            Cylinder("Waste bin",-2.27f,.33f,-4.95f,.31f,.66f,dark);
            Cylinder("Waste lid",-2.27f,.69f,-4.95f,.34f,.08f,teal);

            // Each station has a dedicated interactable collider and a green reviewed marker.
            GameObject spill = Box("Spill station",-.40f,.04f,-2.3f,.95f,.05f,.70f,amber);
            AddHazard(spill,"01  Unreported spill","Liquid on the walking surface.","Finding recorded: notify the appropriate lab supervisor.");
            GameObject carton = Box("Obstructing carton",3.25f,.38f,5.28f,.89f,.76f,.72f,amber);
            AddHazard(carton,"02  Obstructed exit","A carton is blocking the marked exit route.","Finding recorded: keep emergency routes unobstructed.");
            GameObject bottle = Bottle(3.50f,1.05f,2.90f,amber);
            AddHazard(bottle,"03  Unidentified container","A container has no identification label.","Finding recorded: flag the unidentified container for authorized review.");
            GameObject equipment = Box("Unattended sample rack",-3.45f,1.15f,-4.4f,.62f,.20f,.39f,amber);
            AddHazard(equipment,"04  Unsecured sample rack","The sample rack is sitting at the edge of the work surface.","Finding recorded: ask the lab owner to secure the sample rack.");

            DetailPass();
            ImportedCart();
            Lighting();
            var trainee = new GameObject("Trainee");
            trainee.transform.position = new Vector3(0,0,-4.8f);
            var cc = trainee.AddComponent<CharacterController>();
            cc.height=1.75f; cc.radius=.25f; cc.center=new Vector3(0,.875f,0); cc.stepOffset=.2f;
            var eyeObject = new GameObject("First person camera");
            eyeObject.tag = "MainCamera";
            eyeObject.transform.SetParent(trainee.transform,false);
            eyeObject.transform.localPosition=new Vector3(0,1.65f,0);
            var eyes=eyeObject.AddComponent<Camera>();
            eyes.fieldOfView=66; eyes.nearClipPlane=.05f; eyes.farClipPlane=55;
            eyeObject.AddComponent<AudioListener>();
            var controller=trainee.AddComponent<TraineeController>();
            var so=new SerializedObject(controller);
            so.FindProperty("eyes").objectReferenceValue=eyes;
            var arr=so.FindProperty("stations"); arr.arraySize=hazards.Count;
            for(int i=0;i<hazards.Count;i++) arr.GetArrayElementAtIndex(i).objectReferenceValue=hazards[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            string scenePath=Base+"/Scenes/LabSafe.unity";
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),scenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
            AssetDatabase.SaveAssets();
            Selection.activeGameObject=room.gameObject;
            Debug.Log("LabSafe scene generated. Press Play, then use WASD/mouse and E.");
        }

        static void EnsureFolder(string parent,string name)
        {
            if(!AssetDatabase.IsValidFolder(parent+"/"+name)) AssetDatabase.CreateFolder(parent,name);
        }
        static Material Mat(string name,Color color,float smoothness)
        {
            string path=Base+"/Materials/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null)
            {
                Shader shader=Shader.Find("Universal Render Pipeline/Lit");
                if(shader==null) shader=Shader.Find("Standard");
                m=new Material(shader);
                AssetDatabase.CreateAsset(m,path);
            }
            m.color=color;
            if(m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness",smoothness);
            if(m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness",smoothness);
            EditorUtility.SetDirty(m);
            return m;
        }
        static GameObject Primitive(PrimitiveType type,string name,float x,float y,float z,float sx,float sy,float sz,Material mat,bool collider=true)
        {
            var g=GameObject.CreatePrimitive(type);
            g.name=name; g.transform.SetParent(room,false);
            g.transform.localPosition=new Vector3(x,y,z);
            g.transform.localScale=new Vector3(sx,sy,sz);
            g.GetComponent<Renderer>().sharedMaterial=mat;
            if(!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }
        static GameObject Box(string n,float x,float y,float z,float sx,float sy,float sz,Material m,bool c=true)
            => Primitive(PrimitiveType.Cube,n,x,y,z,sx,sy,sz,m,c);
        static GameObject Cylinder(string n,float x,float y,float z,float r,float height,Material m)
            => Primitive(PrimitiveType.Cylinder,n,x,y,z,2*r,height/2,2*r,m);
        static void Label(string text,float x,float y,float z,float size,Color c)
        {
            var g=new GameObject("Sign | "+text);
            g.transform.SetParent(room,false);
            g.transform.position=new Vector3(x,y,z);
            var t=g.AddComponent<TextMesh>(); t.text=text; t.fontSize=64;
            t.characterSize=size/10; t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center;
            t.color=c;
        }
        static void Bench(float x,float z,float w,float d)
        {
            Box("Work surface",x,1.00f,z,w,.10f,d,dark);
            Box("Cabinet base",x,.45f,z,w-.12f,.87f,d-.12f,steel);
            Box("Toe kick",x,.07f,z,w-.20f,.14f,d-.2f,rubber);
            float front=x>0?x-w/2-.02f:x+w/2+.02f;
            for(int i=-1;i<=1;i++)
            {
                Box("Cabinet drawer",front,.61f,z+i*d/3,.065f,.46f,d/3-.06f,white);
                Box("Drawer pull",front+(x>0?-.05f:.05f),.70f,z+i*d/3,.05f,.04f,.32f,dark);
            }
        }
        static GameObject Bottle(float x,float y,float z,Material m)
        {
            var b=Cylinder("Container",x,y+.12f,z,.07f,.24f,m);
            var cap=Cylinder("Container cap",x,y+.255f,z,.05f,.035f,dark);
            cap.transform.SetParent(b.transform,true);
            return b;
        }
        static void Instrument(float x,float z,string name)
        {
            Box(name+" housing",x,1.35f,z,.68f,.60f,.62f,white);
            Box(name+" panel",x,1.43f,z-.33f,.54f,.23f,.045f,dark);
            Box(name+" display",x-.10f,1.44f,z-.36f,.22f,.12f,.025f,glass);
            Label(name,x,1.71f,z-.34f,.12f,Color.white);
        }
        static void Microscope(float x,float z)
        {
            Box("Microscope base",x,1.11f,z,.42f,.12f,.53f,white);
            Box("Microscope arm",x,1.40f,z+.15f,.12f,.47f,.14f,white);
            Box("Stage",x,1.34f,z-.03f,.36f,.05f,.29f,dark);
            Cylinder("Optical barrel",x,1.58f,z-.04f,.075f,.35f,steel);
            Cylinder("Eyepiece",x,1.80f,z-.04f,.065f,.13f,dark);
        }
        static void Sink(float x,float z)
        {
            Box("Sink rim",x,1.08f,z,.7f,.08f,.55f,steel);
            Box("Sink interior",x,1.13f,z,.55f,.035f,.42f,dark);
            Cylinder("Tap stem",x,1.22f,z+.31f,.025f,.28f,steel);
            Box("Tap spout",x,1.36f,z+.18f,.055f,.05f,.29f,steel);
        }
        static void AddHazard(GameObject g,string station,string issue,string correction)
        {
            var h=g.AddComponent<Hazard>(); h.station=station; h.issue=issue; h.correction=correction;
            if(station.StartsWith("01")) { h.choiceA="Report the spill through the laboratory procedure."; h.choiceB="Leave it unattended."; h.correctIsA=true; }
            else if(station.StartsWith("02")) { h.choiceA="Leave the carton in the exit route."; h.choiceB="Report the obstruction and request authorized removal."; h.correctIsA=false; }
            else if(station.StartsWith("03")) { h.choiceA="Flag the unidentified container for authorized review."; h.choiceB="Use it without identifying the contents."; h.correctIsA=true; }
            else { h.choiceA="Ignore the unsecured rack."; h.choiceB="Ask the lab owner to secure the rack."; h.correctIsA=false; }
            Vector3 p=g.transform.position;
            var marker=Cylinder("Reviewed marker | "+station,p.x,p.y+1f,p.z,.13f,.07f,teal);
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.SetActive(false); h.resolvedVisual=marker; hazards.Add(h);
        }
        static void DetailPass()
        {
            var joint=Mat("Floor joints",new Color(.27f,.34f,.36f),.25f);
            var pale=Mat("Pale blue wall panels",new Color(.67f,.79f,.82f),.24f);
            for(int x=-4;x<=4;x+=2) Box("Floor tile seam",x,.008f,0,.011f,.008f,11.7f,joint,false);
            for(int z=-4;z<=4;z+=2) Box("Floor tile seam",0,.008f,z,9.7f,.008f,.011f,joint,false);
            for(int side=-1;side<=1;side+=2)
            {
                for(int z=-3;z<=3;z+=3)
                    Box("Washable wall panel",side*4.86f,1.84f,z,.045f,1.27f,2.75f,pale,false);
                for(int z=-3;z<=3;z+=3)
                {
                    float x=side*3.65f;
                    Box("Under bench drawer divider",x,.47f,z,.78f,.035f,2.35f,dark,false);
                }
            }
            Box("Exit route band",3.25f,.014f,5.42f,1.20f,.01f,.12f,amber,false);
            Box("Safety board",-.95f,1.93f,5.78f,2.70f,.50f,.08f,teal,false);
            Label("LAB SAFETY  |  REPORT FINDINGS",-.95f,1.98f,5.72f,.17f,Color.white);
            Label("INSPECT  /  SELECT RESPONSE  /  REVIEW",-.95f,1.79f,5.72f,.11f,Color.white);
            for(int n=0;n<4;n++)
            {
                var tube=Cylinder("Sample tube",-3.65f+n*.10f,1.23f,-4.38f,.027f,.17f,blue);
                Object.DestroyImmediate(tube.GetComponent<Collider>());
                Cylinder("Tube cap",-3.65f+n*.10f,1.325f,-4.38f,.031f,.025f,white);
            }
            for(int n=0;n<3;n++)
            {
                float x=-3.85f+n*.28f;
                Box("Equipment display base",x,1.18f,3.80f,.20f,.25f,.33f,white);
                Box("Equipment display",x,1.24f,3.62f,.14f,.12f,.025f,glass,false);
            }
            Box("Safety equipment cabinet",-.25f,1.42f,5.73f,.56f,.62f,.18f,red);
            Label("SAFETY",-.25f,1.42f,5.62f,.13f,Color.white);
            for(int n=0;n<4;n++) Box("Ceiling panel trim",-3+n*2,3.32f,0,.026f,.02f,11.2f,dark,false);
        }
        static void ImportedCart()
        {
            const string modelPath = Base + "/Models/UtilityCart.obj";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if(model == null) { Debug.LogWarning("Utility cart OBJ not found; continuing without cart."); return; }
            var cart = (GameObject)PrefabUtility.InstantiatePrefab(model);
            if(cart == null) cart = Object.Instantiate(model);
            cart.name = "Utility Cart | Imported OBJ asset";
            cart.transform.SetParent(room,false);
            cart.transform.localPosition = new Vector3(2.12f,0,-3.0f);
            cart.transform.localRotation = Quaternion.Euler(0,90,0);
            var renderers = cart.GetComponentsInChildren<Renderer>();
            foreach(var r in renderers)
            {
                var mats = r.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    string n = mats[i]==null ? "" : mats[i].name.ToLowerInvariant();
                    mats[i]=n.Contains("rubber")? rubber : n.Contains("porcelain")? white : n.Contains("teal")? teal : steel;
                }
                r.sharedMaterials=mats;
            }
            var collider=cart.AddComponent<BoxCollider>();
            collider.center=new Vector3(0,.57f,0);
            collider.size=new Vector3(.78f,1.17f,.46f);
        }
        static void Lighting()
        {
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight=new Color(.46f,.53f,.57f);
            for(int x=-1;x<=1;x+=2)
                for(int z=-1;z<=1;z++)
                {
                    Box("Ceiling light housing",x*2.5f,3.27f,z*3.6f,1.45f,.12f,.48f,white,false);
                    var go=new GameObject("Ceiling fixture light"); go.transform.SetParent(room,false);
                    go.transform.position=new Vector3(x*2.5f,3.09f,z*3.6f);
                    var light=go.AddComponent<Light>();
                    light.type=LightType.Point; light.range=7; light.intensity=1.35f;
                    light.color=new Color(.97f,.98f,1f); light.shadows=LightShadows.Soft;
                }
            var sun=new GameObject("Soft fill");
            sun.transform.rotation=Quaternion.Euler(55,-25,0);
            var l=sun.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=.30f; l.shadows=LightShadows.None;
        }
    }
}



