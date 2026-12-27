using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using static Brass;

internal sealed partial class CaravanPanel
{
    void MarketPage()
    {
        Label("GOODS", 31, 82, 160).color = Gold;
        Key("Price", 214, 78, 130, () => Order(0));
        Key("Weight", 354, 78, 130, () => Order(1));
        Key("Rarity", 494, 78, 130, () => Order(2));
        Label("SALE", 647, 84, 88).color = Gold;
        for (int i = 0; i < Market.Rows.Length; i++)
        {
            int y = 134 + i * 49; var r = Market.Rows[i];
            Fill(page, "Lot", 23, y, 901, 45, i % 2 == 0 ? Coal : new Color32(33, 33, 39, 255));
            Icon(page, 35, y + 6, 5);
            Label(r.Item.Name, 84, y + 4, 127);
            Label(r.Price + " g", 251, y + 4, 96);
            Label(r.Item.Weight + " kg", 392, y + 4, 103);
            Label(r.Rarity.ToString(), 551, y + 4, 65);
            Label(r.Item.Value + " g", 647, y + 4, 97);
            bool owned = Market.Owns(r.Item.Name);
            if (Home) Key(owned ? "Loaded" : "Buy", 759, y, 147, () => { Market.Buy(r); Redraw(); },
                !owned && Market.Money >= r.Price && Market.Inventory.yuk_ogren() + r.Item.Weight <= Market.Capacity, true);
            else Label(owned ? "On board" : "-", 766, y + 4, 148);
        }
        Key("Inventory", 26, 457, 169, () => Open(Tab.Inventory));
        if (Trip.Arrived && !game.Settled)
            Key("Sell all & unload", 657, 457, 247, Sell, true, true);
        else Label(game.Settled ? "Sale complete" : "Sales open at the arrival terminal.", 239, 462, 652);
    }
    void Order(int column) { Market.Order(column); Redraw(); }
    void InventoryPage()
    {
        Label("PAYLOAD     /     " + Weight, 27, 83, 590, 40, 20).color = Gold;
        Fill(page, "Limit", 27, 135, 890, 10, Coal);
        Fill(page, "Load", 27, 135, Market.Capacity == 0 ? 0 : 890f * Market.Inventory.yuk_ogren() / Market.Capacity, 10, Green);
        for (int i = 0; i < Market.Count; i++)
        {
            var row = Market.Hold[i]; int x = 28 + 299 * (i % 3), y = 169 + 124 * (i / 3);
            Fill(page, "Goods", x, y, 282, 109, Coal); Icon(page, x + 17, y + 18, 5);
            Label(row.Item.Name, x + 66, y + 15, 203, 39, 22);
            Label(row.Item.Weight + " kg   /   " + row.Item.Value + " gold", x + 19, y + 60, 250);
        }
        if (Market.Count == 0) Label("Your freight wagon is empty.", 28, 203, 620);
        bool canLoad = false;
        foreach (var r in Market.Rows)
            if (!Market.Owns(r.Item.Name) && r.Price <= Market.Money && r.Item.Weight + Market.Inventory.yuk_ogren() <= Market.Capacity) canLoad = true;
        Key("Market", 26, 447, 190, () => Open(Tab.Market));
        if (Home) Key("Auto-Load", 713, 447, 190, () => { Market.AutoLoad(); Redraw(); }, canLoad, true);
        if (Trip.Arrived && !game.Settled) Key("Sell all & unload", 667, 447, 236, Sell, true, true);
    }
    void Sell()
    {
        if (game.Settled || !Trip.Arrived) return;
        game.Sell();
        int n = PlayerPrefs.GetInt("Trips");
        PlayerPrefs.SetInt("Trip" + n, Market.Score);
        PlayerPrefs.SetInt("Trips", n + 1);
        PlayerPrefs.Save();
        Receive("Cargo sold   /   Passengers disembarked");
        Open(Tab.Scores);
    }
    void RankingPage()
    {
        int count = PlayerPrefs.GetInt("Trips");
        int[] scores = new int[count];
        for (int i = 0; i < count; i++) scores[i] = PlayerPrefs.GetInt("Trip" + i);
        int rank = Market.Rank(scores);
        Label("LOCAL SERVICES    /    " + count + " completed", 28, 84, 740).color = Gold;
        if (count == 0) Label("Complete a sale to record your first score.", 28, 169, 850);
        for (int i = 0; i < Mathf.Min(count, 6); i++)
        {
            int y = 140 + i * 46;
            Fill(page, "Result", 26, y, 890, 42, Coal);
            Label("#" + (i + 1), 52, y + 2, 130).color = Gold;
            Label(scores[count - 1 - i] + " gold", 276, y + 2, 390);
        }
        if (game.Settled)
        {
            Label("Your rank   #" + rank + "   /   " + Market.Score + " gold", 28, 449, 510);
            Key("Next service", 668, 447, 236, Next, true, true);
        }
    }

    void Next()
    {
        CaravanController.ContinueWith(game);
        hud.gameObject.SetActive(false);
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(SceneManager.GetActiveScene().path,new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
#endif
    }

    void EventPage()
    {
        Label("TELEGRAPH    /    Latest first", 26, 86, 770).color = Gold;
        if (eventCount == 0) Label("No dispatches yet. Messages arrive during travel.", 29, 162, 848);
        for (int i = 0; i < Mathf.Min(eventCount, messages.Length); i++)
        {
            int y = 137 + 54 * i;
            Fill(page, "Dispatch", 26, y, 890, 51, Coal); Icon(page, 45, y + 9, 9);
            Label(messages[(eventCount - i - 1) % messages.Length], 100, y + 7, 740);
        }
        if (Trip.Train.Split) Key("Train management", 29, 461, 258, () => Open(Tab.Train), true, true);
        else Key("Route map", 29, 461, 226, () => Open(Tab.Map));
    }

    void CompassPage()
    {
        Label("AVAILABLE REWIND", 34, 98, 395).color = Gold;
        timeLeft = Txt(page, "Seconds", times[Trip.Recorded], 30, 141, 407, 112, 65, Ivory, true);
        Fill(page, "Buffer", 34, 270, 400, 12, Coal);
        sand = Fill(page, "History", 34, 270, 0, 12, Gold);
        sand.rectTransform.pivot = new Vector2(0, .5f);
        sand.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Trip.Recorded * .8f);
        Label("Hold R or press and hold below.\nRelease to resume the journey.", 34, 304, 401, 87);
        hold = Key("Hold to rewind", 34, 421, 400, () => requestStep = !heldStep, Trip.Recorded > 0 && !game.Settled, true);
        if (!hold.TryGetComponent<EventTrigger>(out var trigger)) trigger = hold.gameObject.AddComponent<EventTrigger>();
        void Bind(EventTriggerType kind, bool state)
        {
            var entry = new EventTrigger.Entry { eventID = kind };
            entry.callback.AddListener(_ =>
            {
                if (state) heldStep = false;
                Holding = state && Trip.Recorded > 0 && !game.Settled;
            });
            trigger.triggers.Add(entry);
        }
        Bind(EventTriggerType.PointerDown, true);
        Bind(EventTriggerType.PointerUp, false);
        Bind(EventTriggerType.PointerExit, false);
    }

    bool heldStep, requestStep;
    internal bool ReadCompass()
    {
        bool value = Holding || requestStep;
        if (Holding) heldStep = true;
        requestStep = false;
        return value;
    }
}
