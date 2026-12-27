#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

public class ValleyPlayTests
{
    [UnityTest]
    public IEnumerator BoardingMarketCanyonRewindAndArrival()
    {
        const string scene="Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity";
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(scene,new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;
        var controller=Object.FindAnyObjectByType<CaravanController>();
        Assert.IsNotNull(controller);
        var game=controller.Game;
        var host=controller.transform;
        var root=host.Find("Safe Area");
        var hud=root.Find("HUD");
        void Press(string name)
        {
            foreach(var button in root.GetComponentsInChildren<Button>())
                if(button.name==name)
                {
                    Assert.IsTrue(button.isActiveAndEnabled && button.IsInteractable(),name);
                    button.onClick.Invoke();
                    return;
                }
            Assert.Fail("Button not accessible: "+name);
        }
        Assert.IsFalse(hud.gameObject.activeSelf);
        Press("Play");
        Press("Train"); Press("Passengers");
        Press("Back"); Assert.IsTrue(hud.Find("Train Management").gameObject.activeSelf);
        Press("Back");
        Assert.IsNull(hud.Find("Train Management"));
        Press("Workshop");Press("Back");
        Press("Scores");Press("Back");
        Press("Events");Press("Back");
        Press("Train");Press("Insert armor");
        Assert.AreEqual(2,game.Trip.Train.First.sonraki.veri);
        Press("Reverse");Press("Auto-Arrange");
        Assert.AreEqual(0,game.Trip.Train.First.veri);
        Press("Decouple");Assert.IsTrue(game.Trip.State.Split);
        Assert.IsFalse(game.Trip.State.Ambush);
        Press("Recouple");Press("Back");
        Press("Passengers");
        var boarding=Object.FindAnyObjectByType<StationBoarding>();
        Assert.IsNotNull(boarding);
        float speed=Time.timeScale;
        try
        {
            Time.timeScale=10;
            Press("Board passengers");
            float limit=Time.time+70;
            while(Time.time<limit && hud.Find("Instrument rail/ON BOARD").GetComponent<Text>().text!="9 / 9")
                yield return null;
            Assert.AreEqual("9 / 9",hud.Find("Instrument rail/ON BOARD").GetComponent<Text>().text);
            Press("Back"); Press("Market"); Press("Rarity"); Press("Weight"); Press("Price");
            Press("Inventory"); Press("Auto-Load"); Press("Back"); Press("Back");
            Assert.Greater(game.Market.Inventory.yuk_ogren(),0);
            Press("Routes"); Press("Top 5 profitable");
            Assert.AreEqual(5,System.Array.FindAll(hud.GetComponentsInChildren<Image>(),i=>i.name=="Offer").Length);
            Press("Back"); Press("Track");
            for(int i=1;i<=4;i++) Press("Place "+i+"  /  25 gold");
            Assert.IsTrue(game.Canyon.Ready);
            Press("Undo   Ctrl+Z"); Assert.IsFalse(game.Canyon.Ready);
            Press("Redo   Ctrl+Y"); Press("Back"); Press("Depart");
            Assert.IsTrue(game.Running);
            Assert.AreEqual(9,game.Passengers);
            Assert.AreEqual(2,game.Trip.State.Route);
            Assert.IsFalse(hud.Find("Routes").gameObject.activeSelf);
            Press("Toggle navigation");
            Press("Compass");
            Assert.IsNotNull(hud.Find("Time Compass/Seconds"));
            Press("Back");
            Time.timeScale=0;
            var engine=GameObject.Find("BlackDevotion(Clone)").transform;
            var before=engine.position;
            for(int i=0;i<900;i++) game.Trip.Step(1,false);
            yield return null;
            Assert.IsTrue(game.Trip.Train.Split);
            Assert.IsTrue(game.Trip.State.Ambush);
            Assert.Greater(Vector3.Distance(before, engine.position),100);
            for(int i=0;i<500;i++) game.Trip.Step(0,true);
            yield return null;
            Assert.AreEqual(400,game.Trip.State.Tick);
            Assert.IsFalse(game.Trip.Train.Split);
            Assert.AreEqual(3,game.Trip.Train.Count);
            for(int i=0;i<4000 && !game.Trip.Arrived;i++)
            {
                game.Trip.Step(1,false);
                if(game.Trip.Train.Split)
                {
                    game.Trip.Step(-1,false);
                    game.Trip.Couple(false);
                }
            }
            Assert.IsTrue(game.Trip.Arrived);
            Assert.IsFalse(game.Trip.Train.Split);
            yield return null;
            Assert.Less(Vector3.Distance(engine.position,new Vector3(82,0,-1693)),50);
            int funds=game.Market.Money;
            game.Sell();
            Assert.Greater(game.Market.Money,funds);
            Assert.AreEqual(0,game.Market.Inventory.yuk_ogren());
        }
        finally { Time.timeScale=speed; }
    }
}
#endif
