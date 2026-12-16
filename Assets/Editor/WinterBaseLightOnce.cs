using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

static class WinterBaseLightOnce
{
    const string Dir = "Library/BaseLight-bc205d42/";
    const string Phase = "d";
    const string TempCopy = "Assets/Editor/MainBaseBeforeBC205D42.unity";
    [InitializeOnLoadMethod]
    static void Queue()
    {
        if (!File.Exists(Dir + Phase + ".txt"))
            EditorApplication.delayCall += Setup;
    }

    static void Setup()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Game/Scenes/MainBase.unity" || EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1)
            return;
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/_Presentation/Settings/SampleSceneProfile.asset");
        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Presentation/Winter/Polar Night.mat");
        var lamp = scene.GetRootGameObjects().Single(o=>o.name=="Point Light").GetComponent<Light>();
        if (!profile || !sky || !lamp) return;
        if (!File.Exists(Dir + Phase + "Start.unity") && !File.Exists(TempCopy) && EditorSceneManager.SaveScene(scene, TempCopy, true))
        {
            File.Copy(TempCopy, Dir + Phase + "Start.unity");
            AssetDatabase.DeleteAsset(TempCopy);
        }
        if (!File.Exists(Dir + "live.unity"))
        {
            if (File.Exists(TempCopy) || !EditorSceneManager.SaveScene(scene, TempCopy, true)) return;
            File.Copy(TempCopy, Dir + "live.unity");
            AssetDatabase.DeleteAsset(TempCopy);
            Capture("before");
        }
        var root = GameObject.Find("Underground Lighting");
        if (!root)
        {
            root = new GameObject("Underground Lighting");
            Undo.RegisterCreatedObjectUndo(root, "MainBase lighting");
        }
        var volume = Child(root, "Global Volume").GetComponent<Volume>();
        if (!volume) volume = Child(root, "Global Volume").AddComponent<Volume>();
        volume.sharedProfile = profile;
        volume.isGlobal = true;
        volume.weight = 1;
        volume.priority = 0;
        volume.blendDistance = 0;

        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.145f,.19f,.26f);
        RenderSettings.ambientEquatorColor = new Color(.091f,.123f,.185f);
        RenderSettings.ambientGroundColor = new Color(.058f,.082f,.134f);
        RenderSettings.reflectionIntensity = .095f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .048f;
        RenderSettings.fogColor = new Color(.126f,.17f,.235f);

        var sun = SetLight(root, "Directional Light", LightType.Directional, new Vector3(0,3,0), new Color(.61f,.78f,1), .045f);
        sun.transform.rotation = Quaternion.Euler(-95.465f,-195,0);
        sun.shadowStrength = .95f;
        RenderSettings.sun = sun;
        Undo.RecordObject(lamp,"Elevator lighting");
        lamp.color = new Color(1,.94f,.765f);
        lamp.intensity = .84f;
        lamp.shadows = LightShadows.Soft;
        lamp.shadowStrength = .9f;
        EditorUtility.SetDirty(lamp);
        var wash = SetLight(root, "Cold overhead", LightType.Spot, new Vector3(2.3f,1.88f,3.5f),new Color(.61f,.78f,1),2.1f);
        wash.transform.LookAt(new Vector3(1.25f,-1f,4.35f));
        wash.range = 6.25f;
        wash.spotAngle = 81;
        wash.innerSpotAngle = 28;
        var chute = SetLight(root, "Chute light", LightType.Spot, GameObject.Find("Garbage chute").transform.position + new Vector3(1.63f,3.55f,1.3f),new Color(.845f,.91f,1),2.65f);
        chute.transform.LookAt(GameObject.Find("Garbage chute").transform.position + new Vector3(.1f,1.2f,.12f));
        chute.range = 5.65f;
        chute.spotAngle = 57;
        chute.innerSpotAngle = 23;
        var fill = SetLight(root, "Reflected light", LightType.Point, new Vector3(-.48f,1.52f,0.35f), new Color(.68f,.815f,1),.6f);
        fill.range = 8.5f;
        fill.shadows = LightShadows.None;
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) return;
        File.WriteAllText(Dir + Phase + ".txt",profile.name + " " + sky.name + " " + scene.path);
        SceneView.RepaintAll();
        EditorApplication.delayCall += () => Capture(Phase);
    }

    static GameObject Child(GameObject root,string name)
    {
        var t = root.transform.Find(name);
        if (t) return t.gameObject;
        var go = new GameObject(name);
        go.transform.SetParent(root.transform,false);
        return go;
    }

    static Light SetLight(GameObject root,string name,LightType type,Vector3 pos,Color color,float power)
    {
        var obj = Child(root,name);
        var light = obj.GetComponent<Light>();
        if (!light) light = obj.AddComponent<Light>();
        var data = light.GetUniversalAdditionalLightData();
        data.usePipelineSettings = true;
        data.softShadowQuality = SoftShadowQuality.UsePipelineSettings;
        light.type = type;
        light.transform.position = pos;
        light.color = color;
        light.intensity = power;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = .9f;
        EditorUtility.SetDirty(light);
        return light;
    }

    static void Capture(string label)
    {
        var original = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player/Player.prefab").GetComponentInChildren<Camera>();
        var go = new GameObject("Preview camera") {hideFlags=HideFlags.HideAndDontSave};
        var camera = go.AddComponent<Camera>();
        camera.CopyFrom(original);
        camera.enabled = false;
        var data = camera.GetUniversalAdditionalCameraData();
        EditorUtility.CopySerialized(original.GetComponent<UniversalAdditionalCameraData>(),data);
        var rt = RenderTexture.GetTemporary(960,540,24,RenderTextureFormat.ARGB32);
        var old = RenderTexture.active;
        var tex = new Texture2D(960,540,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture = rt;
            foreach (int angle in new[] {0,-80,-135,115,-107,180})
            {
                go.transform.SetPositionAndRotation(new Vector3(0,-.22f,-.033f),Quaternion.Euler(6,angle,0));
                camera.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0,0,960,540),0,0);
                tex.Apply();
                File.WriteAllBytes(Dir + label + angle + ".png",tex.EncodeToPNG());
            }
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = old;
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(tex);
            RenderTexture.ReleaseTemporary(rt);
        }
    }
}
