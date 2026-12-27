#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class DeliveryTests
{
    const string Scene="Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity";
    static void Press(CaravanController c,string name)
    {
        foreach(var button in c.GetComponentsInChildren<Button>())
            if(button.name==name && button.IsInteractable()){button.onClick.Invoke();return;}
        Assert.Fail(name);
    }

    static IEnumerator Capture(string name)
    {
        yield return null;
        if(System.IO.Directory.Exists("MountainValley_Previews/Routes"))
            ScreenCapture.CaptureScreenshot("MountainValley_Previews/Routes/"+name+".png",2);
        yield return null;
        yield return null;
    }

    [UnityTest]
    public IEnumerator RescueAcrossLossUsingRealClockAndInput()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var c=Object.FindAnyObjectByType<CaravanController>();
        var g=c.Game;
        var t=g.Trip;
        var keyboard=InputSystem.AddDevice<Keyboard>();
        float scale=Time.timeScale;
        try
        {
            Press(c,"Play");
            Press(c,"Inventory"); Press(c,"Auto-Load"); Press(c,"Back");
            int kg=g.Market.Inventory.yuk_ogren(), gold=g.Market.Money;
            Assert.Greater(kg,0);
            Press(c,"Depart");
            for(int i=0;i<880;i++)t.Step(1,false);
            float deadline=Time.realtimeSinceStartup+18;
            while(t.State.Tick<940 && Time.realtimeSinceStartup<deadline) yield return null;
            Assert.IsTrue(t.State.Ambush);
            Assert.That(t.Remaining,Is.InRange(1,210));
            yield return Capture("RescueClock");
            Press(c,"Recouple");
            Assert.IsFalse(t.State.Split);
            Assert.AreEqual(3,t.Train.Count);
            Assert.AreEqual(kg,g.Market.Inventory.yuk_ogren());
            yield return Capture("Saved");
            while(t.State.Tick<2230)t.Step(1,false);
            while(t.State.Tick<2504 && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.AreEqual(2,t.State.LostMask);
            Assert.AreEqual(0,g.Market.Count);
            Assert.AreEqual(2,t.Train.Count);
            Assert.IsNull(GameObject.Find("Freight"));
            yield return Capture("Lost");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.R));
            while(t.State.Tick>2440 && Time.realtimeSinceStartup<deadline) yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.IsTrue(t.State.Ambush);
            Assert.Greater(t.Remaining,0);
            Assert.AreEqual(kg,g.Market.Inventory.yuk_ogren());
            Assert.IsNotNull(GameObject.Find("Freight"));
            yield return Capture("RewindRescue");
            Press(c,"Recouple");
            Assert.IsFalse(t.State.Split);
            Assert.AreEqual(3,t.Train.Count);
            Assert.AreEqual(gold,g.Market.Money);
            Assert.AreEqual(kg,g.Market.Inventory.yuk_ogren());
            yield return Capture("Restored");
        }
        finally {Time.timeScale=scale; InputSystem.RemoveDevice(keyboard);}
    }

    [UnityTest] public IEnumerator MotionMain()=>Motion(0);
    [UnityTest] public IEnumerator MotionPass()=>Motion(1);
    [UnityTest] public IEnumerator MotionBridge()=>Motion(2);
    static IEnumerator Motion(int route)
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var c=Object.FindAnyObjectByType<CaravanController>();
        var t=c.Game.Trip;
        Press(c,"Play");
        if(route==2)for(int i=0;i<4;i++)c.Game.Edit(i);
        if(route==2){Press(c,"Track"); Press(c,"Undo   Ctrl+Z"); Press(c,"Redo   Ctrl+Y"); Press(c,"Back");}
        t.Protected=true;
        t.Select(route);
        Press(c,"Depart");
        var engine=GameObject.Find("BlackDevotion(Clone)").transform;
        Assert.AreEqual(1,GameObject.FindObjectsByType<CaravanController>(FindObjectsSortMode.None).Length);
        Assert.IsNull(engine.GetComponent<LocomotiveController>());
        int samples=0;
        float maxError=0;
        foreach(float target in new[]{300f,1140f,1340f,1550f})
        {
            for(int j=0;j<4000 && t.State.Position<target;j++)t.Step(1,false);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return null;
            var car=GameObject.Find("Passenger").transform;
            var cargo=GameObject.Find("Freight").transform;
            Vector3 previous=car.position;
            float previousSpeed=t.State.Speed;
            for(int i=0;i<18;i++)
            {
                // Coroutine resumes before LateUpdate: this transform belongs to the preceding frame.
                float frameSeconds=Time.deltaTime;
                yield return null;
                Assert.AreEqual(route,t.State.Route);
                float gap=Vector3.Distance(car.position,cargo.position);
                Assert.That(gap,Is.InRange(17.5f,19.1f));
                Assert.That(Camera.main.transform.eulerAngles.x,Is.InRange(43f,45f));
                float moved=Vector3.Distance(previous,car.position);
                float expected=previousSpeed*frameSeconds;
                if(expected>.01f && Mathf.Abs(t.State.Speed-previousSpeed)<.01f)
                {
                    samples++;
                    float error=Mathf.Abs(moved-expected);
                    maxError=Mathf.Max(maxError,error);
                    Assert.Less(error,.12f+expected*.03f,"Distance error at "+t.State.Position);
                }
                previous=car.position;
                previousSpeed=t.State.Speed;
            }
        }
        Assert.Greater(samples,40);
        TestContext.WriteLine("frames="+samples+" max distance error="+maxError);
    }
}
#endif
