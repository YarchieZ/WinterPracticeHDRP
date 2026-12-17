#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class SlotUpgradeOnce
{
    const string dir="Temp/restore/SlotUpgrade/";
    const string scenePath="Assets/Game/Scenes/";
    static SlotUpgradeOnce()
    {
        EditorApplication.delayCall+=Setup;
    }
    static void Check(bool value,string label)
    {
        if(!value)throw new Exception(label);
        File.AppendAllText(dir+"log.txt","OK "+label+"\n");
    }
    static void Setup()
    {
        EditorApplication.update+=Watch;
        if(!File.Exists(dir+"build") || EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Delete(dir+"build");
        try
        {
            var current=SceneManager.GetActiveScene();
            Check(SceneManager.sceneCount==1 && (current.name=="SampleScene"||current.name=="MainBase"),"active "+current.name);
            if(current.isDirty)Check(EditorSceneManager.SaveScene(current),"saved current work");
            var other=EditorSceneManager.OpenScene(scenePath+(current.name=="SampleScene"?"MainBase":"SampleScene")+".unity",OpenSceneMode.Additive);
            var sample=SceneManager.GetSceneByName("SampleScene");
            var home=SceneManager.GetSceneByName("MainBase");
            File.Copy(sample.path,dir+"sampleBefore.unity",true);
            File.Copy(home.path,dir+"homeBefore.unity",true);
            var inv=sample.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Inventory>(true)).Single();
            var iso=new SerializedObject(inv);
            var slots=iso.FindProperty("slots");
            var list=Enumerable.Range(0,slots.arraySize).Select(i=>((Image)slots.GetArrayElementAtIndex(i).FindPropertyRelative("image").objectReferenceValue).transform.parent as RectTransform).ToList();
            var canvas=list[0].parent;
            Check(list.Count==3 && list.All(s=>s.parent==canvas && s.Find("ItemImage")&&s.Find("ItemValue")) && !canvas.Find("InventorySlots"),"three original slots");
            var panel=home.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<ControlPanel>(true)).Single();
            var so=new SerializedObject(panel);
            var frame=(RectTransform)((GameObject)so.FindProperty("menu").objectReferenceValue).transform.Find("Frame");
            var body=(RectTransform)frame.Find("Upgrades");
            Check(body.Find("Speed")&&body.Find("Flashlight")&&!body.Find("Inventory")&&so.FindProperty("slotCount")!=null,"panel ready");
            var go=new GameObject("InventorySlots",typeof(RectTransform),typeof(HorizontalLayoutGroup));
            go.layer=canvas.gameObject.layer;
            SceneManager.MoveGameObjectToScene(go,sample);
            var row=(RectTransform)go.transform;
            row.SetParent(canvas,false);
            row.SetAsFirstSibling();
            row.anchorMin=Vector2.zero;
            row.anchorMax=Vector2.right;
            row.sizeDelta=new Vector2(-24,list[0].sizeDelta.y);
            row.anchoredPosition=new Vector2(0,list[0].anchoredPosition.y);
            var group=go.GetComponent<HorizontalLayoutGroup>();
            group.childAlignment=TextAnchor.MiddleCenter;
            group.childControlWidth=true;
            group.childControlHeight=false;
            group.childForceExpandWidth=false;
            group.childForceExpandHeight=false;
            group.spacing=180-list[0].sizeDelta.x;
            foreach(var s in list)
            {
                float width=s.sizeDelta.x;
                s.SetParent(row,false);
                var el=s.gameObject.AddComponent<LayoutElement>();
                el.preferredWidth=width;
                el.minWidth=72;
                el.flexibleWidth=0;
            }
            foreach(string name in new[]{"FourthSlot","FifthSlot"})
            {
                var s=Object.Instantiate(list[2],row);
                s.name=name;
                s.gameObject.SetActive(false);
                list.Add(s);
            }
            slots.arraySize=5;
            for(int i=0;i<5;i++)
            {
                var slot=slots.GetArrayElementAtIndex(i);
                slot.FindPropertyRelative("slot").objectReferenceValue=list[i].gameObject;
                slot.FindPropertyRelative("image").objectReferenceValue=list[i].Find("ItemImage").GetComponent<Image>();
                slot.FindPropertyRelative("tmp").objectReferenceValue=list[i].Find("ItemValue").GetComponent<TextMeshProUGUI>();
            }
            iso.ApplyModifiedPropertiesWithoutUndo();
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
            frame.sizeDelta+=Vector2.up*142;
            body.sizeDelta+=Vector2.up*142;
            foreach(RectTransform t in body)
            {
                if(t.name=="Steel") t.sizeDelta=body.sizeDelta;
                else t.anchoredPosition+=Vector2.up*71;
            }
            var upgrade=Object.Instantiate((RectTransform)body.Find("Speed"),body);
            upgrade.name="Inventory";
            upgrade.anchoredPosition=((RectTransform)body.Find("Flashlight")).anchoredPosition-Vector2.up*142;
            void Link(string field,Object obj)
            {
                if(!obj)throw new Exception(field);
                so.FindProperty(field).objectReferenceValue=obj;
            }
            TMP_Text TextAt(string path,string content)
            {
                var t=upgrade.Find(path).GetComponent<TMP_Text>();
                t.text=content;
                return t;
            }
            TextAt("Name","INVENTORY");
            Link("slotCount",TextAt("Detail","SLOTS 3/5  +1"));
            Link("slotButton",upgrade.Find("Buy").GetComponent<Button>());
            Link("slotLabel",TextAt("Buy/Label","EXPAND"));
            Link("slotOrganics",TextAt("Organics","3"));
            Link("slotMetals",TextAt("Metals","2"));
            Link("slotPlastics",TextAt("Plastics","3"));
            void Cost(string field,int a,int b,int c)
            {
                var price=so.FindProperty(field);
                price.FindPropertyRelative("organics").intValue=a;
                price.FindPropertyRelative("metals").intValue=b;
                price.FindPropertyRelative("plastics").intValue=c;
            }
            Cost("fourthSlotPrice",3,2,3);
            Cost("fifthSlotPrice",5,4,5);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(sample);
            EditorSceneManager.MarkSceneDirty(home);
            Check(EditorSceneManager.SaveScene(sample)&&EditorSceneManager.SaveScene(home),"saved both");
            Check(EditorSceneManager.CloseScene(other,true),"restored "+current.name);
        }
        catch(Exception e){File.AppendAllText(dir+"log.txt",e.ToString()+"\n");}
    }
    static int stage,next;
    static ResourceManager resources;
    static GameObject overflow;
    static void Watch()
    {
        if(!File.Exists(dir+"test") || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
        File.Delete(dir+"test");
        if(SceneManager.GetActiveScene().isDirty || SceneManager.sceneCount!=1)return;
        stage=0;
        EditorApplication.playModeStateChanged+=Start;
        EditorApplication.EnterPlaymode();
    }
    static void Start(PlayModeStateChange change)
    {
        if(change!=PlayModeStateChange.EnteredPlayMode)return;
        EditorApplication.playModeStateChanged-=Start;
        next=Time.frameCount+12;
        EditorApplication.update+=Run;
    }
    static void Shot(string name)
    {
        Canvas.ForceUpdateCanvases();
        ScreenCapture.CaptureScreenshot(dir+name+".png");
    }
    static void Fill(int n)
    {
        var inv=Object.FindAnyObjectByType<Inventory>();
        var bar=(RectTransform)GameObject.Find("InventorySlots").transform;
        Check(resources.SlotCount==n && bar.childCount==5 && bar.Cast<Transform>().Count(c=>c.gameObject.activeSelf)==n,"active "+n);
        for(int i=0;i<n;i++)
        {
            if(!inv.AddItem((ResourceType)(i%3),i+1))throw new Exception("add "+i);
        }
        Check(!inv.AddItem(ResourceType.Organics,100),"capacity "+n);
        overflow=new GameObject("OverflowTest");
        var item=overflow.AddComponent<CollectableTrash>();
        item.Init(inv);
        item.Interact(resources.gameObject);
        Canvas.ForceUpdateCanvases();
        var children=bar.Cast<RectTransform>().Take(n).ToArray();
        Check(children.All(c=>c.Find("ItemImage").gameObject.activeInHierarchy && c.Find("ItemValue").gameObject.activeInHierarchy && c.rect.width>0) && Mathf.Abs((children[0].position.x+children[n-1].position.x)*.5f-Screen.width*.5f)<2,"filled and centered "+n);
        Shot("slots"+n);
    }
    static void End(int n)
    {
        Check(overflow,"overflow stays "+n);
        int a=resources.Organics,b=resources.Metals,c=resources.Plastics;
        Object.FindAnyObjectByType<Inventory>().SaveRoundInfo();
        Check(resources.Organics==a+(n>=4?5:1) && resources.Metals==b+3 && resources.Plastics==c+(n==5?7:2),"end round "+n);
        SceneManager.LoadScene("MainBase");
    }
    static Transform Open()
    {
        Check(resources && Object.FindAnyObjectByType<ResourceManager>()==resources,"same player");
        Object.FindAnyObjectByType<ControlPanel>().Interact(resources.gameObject);
        return GameObject.Find("UpgradeCanvas/Frame/Upgrades").transform;
    }
    static void Buy(int count)
    {
        var body=GameObject.Find("UpgradeCanvas/Frame/Upgrades").transform;
        var btn=body.Find("Inventory/Buy").GetComponent<Button>();
        var data=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        data.position=RectTransformUtility.WorldToScreenPoint(null,btn.transform.position);
        var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(data,hits);
        Check(btn.interactable && hits.Count>0 && hits[0].gameObject==btn.gameObject,"button "+count);
        int a=resources.Organics,b=resources.Metals,c=resources.Plastics;
        UnityEngine.EventSystems.ExecuteEvents.Execute(btn.gameObject,data,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
        int cost=count==4?3:5;
        Check(resources.SlotCount==count && resources.Organics==a-cost && resources.Metals==b-cost+1 && resources.Plastics==c-cost,"paid "+count);
        if(count==5)
        {
            btn.onClick.Invoke();
            Check(resources.SlotCount==5 && !btn.interactable && resources.Organics==a-cost && resources.Metals==b-cost+1 && resources.Plastics==c-cost,"limit");
        }
    }
    static void Leave()
    {
        GameObject.Find("UpgradeCanvas/Frame/Upgrades/Close").GetComponent<Button>().onClick.Invoke();
        SceneManager.LoadScene("SampleScene");
    }
    static void Run()
    {
        if(!EditorApplication.isPlaying){EditorApplication.update-=Run;return;}
        if(Time.frameCount<next || EditorApplication.isPaused)return;
        next=Time.frameCount+12;
        try
        {
            if(stage==0 && SceneManager.GetActiveScene().name!="SampleScene"){SceneManager.LoadScene("SampleScene");return;}
            if((stage==0||stage==2||stage==6||stage==11) && Time.timeSinceLevelLoad<2.8f)return;
            switch(stage++)
            {
                case 0:
                    resources=Object.FindAnyObjectByType<ResourceManager>();
                    Fill(3);
                    break;
                case 1:End(3);break;
                case 2:
                    var body=Open();
                    var btn=body.Find("Inventory/Buy").GetComponent<Button>();
                    btn.onClick.Invoke();
                    Check(!btn.interactable && resources.SlotCount==3 && resources.Organics==1,"insufficient");
                    Shot("poor");
                    break;
                case 3:
                    GameObject.Find("UpgradeCanvas/Frame/Upgrades/Close").GetComponent<Button>().onClick.Invoke();
                    foreach(ResourceType t in Enum.GetValues(typeof(ResourceType)))resources.SetResource(t,12);
                    var root=Open();
                    Canvas.ForceUpdateCanvases();
                    foreach(var text in root.GetComponentsInChildren<TMP_Text>())
                    {
                        text.ForceMeshUpdate();
                        if(text.isTextOverflowing || text.textInfo.lineCount>1 || text.rectTransform.rect.width<=0)throw new Exception(text.text);
                    }
                    Shot("ready");
                    break;
                case 4:Buy(4);break;
                case 5:Leave();break;
                case 6:Fill(4);break;
                case 7:End(4);break;
                case 8:Open();break;
                case 9:Buy(5);break;
                case 10:Leave();break;
                case 11:Fill(5);break;
                case 12:End(5);break;
                case 13:
                    var again=Open().Find("Inventory/Buy").GetComponent<Button>();
                    Check(!again.interactable && again.GetComponentInChildren<TMP_Text>().text=="MAX","persistent MAX");
                    break;
                default:
                    GameObject.Find("UpgradeCanvas/Frame/Upgrades/Close").GetComponent<Button>().onClick.Invoke();
                    Check(true,"DONE");
                    EditorApplication.update-=Run;
                    EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch(Exception e)
        {
            File.AppendAllText(dir+"log.txt",e.ToString()+"\n");
            EditorApplication.update-=Run;
            EditorApplication.ExitPlaymode();
        }
    }
}
#endif
