#if UNITY_EDITOR
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using NUnit.Framework;
using System.Collections;
using System.Reflection;

public class ValleyRouteTests
{
    [UnityTest] public IEnumerator MainValley() => Ride(0);
    [UnityTest] public IEnumerator PassRidge() => Ride(1);
    [UnityTest] public IEnumerator CanyonBridge() => Ride(2);
    [UnityTest] public IEnumerator RaidAndRewind() => Ride(-1);

    [UnityTest]
    public IEnumerator NavigationZoomAndInsufficientFunds()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var c=Object.FindAnyObjectByType<CaravanController>();
        var kb=InputSystem.AddDevice<Keyboard>();
        var mouse=InputSystem.AddDevice<Mouse>();
        void Click(string id)
        {
            foreach(var button in c.GetComponentsInChildren<Button>())
                if(button.name==id && button.IsInteractable())
                {
                    button.onClick.Invoke();
                    return;
                }
            Assert.Fail("Unavailable button " + id);
        }
        IEnumerator Tab()
        {
            InputSystem.QueueStateEvent(kb,new KeyboardState(Key.Tab));
            yield return null;
            InputSystem.QueueStateEvent(kb,new KeyboardState());
            yield return null;
        }
        try
        {
            Click("Play");
            yield return null;
            var cam=Camera.main;
            float size=cam.orthographicSize;
            InputSystem.QueueStateEvent(mouse,new MouseState{scroll=new Vector2(0,120)});
            yield return new WaitForSecondsRealtime(.55f);
            Assert.AreEqual(size-2,cam.orthographicSize,.1f);
            Click("Train"); Click("Track");
            yield return Tab();
            Assert.IsNull(GameObject.Find("Routes"));
            Assert.IsNull(GameObject.Find("Track Editor"));
            yield return Tab();
            Assert.IsNotNull(GameObject.Find("Track Editor"));
            Click("Back");
            Assert.IsNotNull(GameObject.Find("Train Management"));
            Assert.IsTrue(c.Game.Market.Spend(216));
            Click("Track");
            Click("Place 1  /  25 gold");
            Assert.AreEqual(24,c.Game.Market.Money);
            Assert.AreEqual(0,c.Game.Canyon.Mask);
            Assert.IsFalse(c.Game.Canyon.CanUndo);
            StringAssert.Contains("Not enough gold",c.transform.Find("Safe Area/HUD/Service/Telegraph").GetComponent<Text>().text);
            yield return null;
            if(System.IO.Directory.Exists("MountainValley_Previews/Routes"))
                ScreenCapture.CaptureScreenshot("MountainValley_Previews/Routes/Insufficient.png",2);
            yield return null;
            Click("Depart");
            yield return null;
            Assert.IsNull(GameObject.Find("Routes"));
            Assert.IsNull(GameObject.Find("Track Editor"));
            Assert.AreEqual(size-2,cam.orthographicSize,.1f);
        }
        finally
        {
            InputSystem.RemoveDevice(mouse);
            InputSystem.RemoveDevice(kb);
        }
    }

    IEnumerator Ride(int line)
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var c=Object.FindAnyObjectByType<CaravanController>();
        var panel=typeof(CaravanController).GetField("panel",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(c);
        var trip=c.Game.Trip;
        void Press(string name)
        {
            foreach(var b in c.GetComponentsInChildren<Button>())
                if(b.name==name && b.IsInteractable()){b.onClick.Invoke();return;}
            Assert.Fail(name);
        }
        IEnumerator Shot(string name)
        {
            panel.GetType().GetMethod("Dashboard").Invoke(panel,new object[]{false});
            yield return null;
            yield return new WaitForSecondsRealtime(.65f);
            if(System.IO.Directory.Exists("MountainValley_Previews/Routes"))
                ScreenCapture.CaptureScreenshot("MountainValley_Previews/Routes/"+name+".png",2);
            yield return null;
            yield return null;
        }
        float old=Time.timeScale;
        try
        {
            Time.timeScale=0;
            Press("Play");
            if(line==2)
            {
                yield return null;
                var angle=Camera.main.transform.rotation;
                float size=Camera.main.orthographicSize;
                Press("Track");
                yield return Shot("Prices");
                Press("Toggle navigation");
                yield return null;
                Assert.IsNull(GameObject.Find("Track Editor"));
                Press("Toggle navigation");
                Assert.IsNotNull(GameObject.Find("Track Editor"));
                for(int j=1;j<=4;j++) Press("Place "+j+"  /  25 gold");
                yield return Shot("Editor");
                Press("Back");
                yield return null;
                Assert.Less(Quaternion.Angle(angle,Camera.main.transform.rotation),.1f);
                Assert.AreEqual(size,Camera.main.orthographicSize,.01f);
                Assert.AreEqual(140,c.Game.Market.Money);
            }
            trip.Protected=line>=0;
            Press("Routes");
            Press(line==2?"Canyon  /  Selected":line==1?"Pass":"Main  /  Selected");
            Press("Back");
            Press("Depart");
            Assert.IsTrue(c.Game.Running);
            yield return null;
            Assert.IsNull(GameObject.Find("Routes"));
            var cam=Camera.main;
            float normal=cam.orthographicSize;
            void CheckFollow()
            {
                Assert.AreEqual(normal,cam.orthographicSize,.05f);
                Assert.That(cam.transform.eulerAngles.x,Is.InRange(35f,45f));
                var enginePoint=GameObject.Find("BlackDevotion(Clone)").transform.position;
                var screen=cam.WorldToViewportPoint(enginePoint);
                Assert.That(screen.x,Is.InRange(.02f,.98f));
                Assert.That(screen.y,Is.InRange(.1f,.9f));
                var terrain=Terrain.activeTerrain;
                for(int k=1;k<116;k+=2)
                {
                    Vector3 point=enginePoint+Vector3.up*3-cam.transform.forward*k;
                    Assert.Greater(point.y,terrain.SampleHeight(point)+terrain.transform.position.y,"Terrain blocks locomotive at "+trip.State.Position);
                }
                Assert.Greater(cam.transform.position.y,Terrain.activeTerrain.SampleHeight(cam.transform.position)+Terrain.activeTerrain.transform.position.y);
            }
            if(line>=0)
            {
                bool entry=false;
                for(int i=0;i<5000 && trip.State.Position<1375;i++)
                {
                    trip.Step(1,false);
                    if(trip.State.Position>=1160 && !entry)
                        { entry=true; yield return Shot("Entry"+line); CheckFollow(); }
                }
                Assert.AreEqual(line,trip.State.Route);
                Assert.That(trip.State.Position,Is.InRange(1375f,1377f));
                yield return Shot(new[]{"Main","Pass","Canyon"}[line]);
                CheckFollow();
                var engine=GameObject.Find("BlackDevotion(Clone)").transform;
                Assert.Less(Vector3.Distance(engine.position,new[]{new Vector3(140,0,-1100),new Vector3(250,0,-1225),new Vector3(32,0,-1000)}[line]),48);
                for(int i=0;i<1800 && trip.State.Position<1570;i++)trip.Step(1,false);
                yield return Shot("Exit"+line); CheckFollow();
                for(int i=0;i<2500 && !trip.Arrived;i++)trip.Step(1,false);
                Assert.IsTrue(trip.Arrived);
            }
            else
            {
                for(int i=0;i<690;i++)trip.Step(1,false);
                yield return Shot("Before");
                CheckFollow();
                for(int i=690;i<860;i++)trip.Step(1,false);
                Assert.IsTrue(trip.State.Storm);
                yield return Shot("Approach");
                Assert.IsNotNull(Object.FindAnyObjectByType<AudioListener>());
                Assert.IsTrue(RenderSettings.fog);
                Assert.Greater(GameObject.Find("Windblown salt").GetComponent<ParticleSystem>().particleCount,0);
                Assert.IsNotNull(GameObject.Find("Bandit(Clone)"));
                Assert.IsTrue(System.Array.Exists(GameObject.Find("Bandit(Clone)").GetComponentsInChildren<Transform>(),t=>t.name.EndsWith("LeftUpLeg")));
                for(int i=0;i<60;i++)trip.Step(0,false);
                Assert.IsTrue(trip.State.Ambush && trip.Train.Split);
                yield return Shot("Strike");
                Assert.Less(cam.orthographicSize,normal);
                Assert.Greater(GameObject.Find("Broken coupling").GetComponent<ParticleSystem>().particleCount,0);
                for(int i=0;i<125;i++)trip.Step(0,false);
                yield return Shot("After");
                CheckFollow();
                Assert.IsNull(GameObject.Find("Bandit(Clone)"));
                Assert.IsNotNull(GameObject.Find("Event banner"));
                for(int i=0;i<350;i++)trip.Step(0,true);
                yield return Shot("Storm");
                Assert.IsFalse(trip.Train.Split);
            }
        }
        finally{Time.timeScale=old;}
    }
}
#endif
