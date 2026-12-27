using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using static Brass;

internal sealed partial class CaravanPanel
{
    void MapPage()
    {
        Key("Route plan", 24, 78, 172, () => { showingTop = false; Redraw(); }, true, !showingTop);
        Key("Top 5 profitable", 206, 78, 204, () => { showingTop = true; Redraw(); }, true, showingTop);
        var f = Trip.State;
        if (showingTop)
        {
            var top = Market.BestRoutes(Trip.Built, f.Storm, data.Margins);
            Label(Market.Count == 0 ? "Estimated using one lot of " + Market.Rows[0].Item.Name : "Estimated using your cargo", 442, 81, 480);
            string[] columns = { "RANK", "ORIGIN", "DESTINATION", "LINE", "NET GOLD" };
            for (int i = 0; i < 5; i++) Txt(page, "Column", columns[i], 44 + 176 * i, 144, 168, 28, 15, Gold);
            for (int i = 0; i < top.Length; i++)
            {
                var route = top[i]; int y = 182 + i * 58;
                Fill(page, "Offer", 24, y, 900, 51, Coal);
                Label("#" + (i + 1), 44, y + 7, 80); Label(data.Station(0), 220, y + 7, 166);
                Label(data.Station(route.Destination), 396, y + 7, 166);
                Label(data.Lines[route.Line], 572, y + 7, 164);
                Label(route.Profit.ToString(), 748, y + 7, 146).color = Gold;
            }
            Label("Estimates include line fees. Sales settle at the terminal.", 30, 474, 880);
            return;
        }
        Fill(page, "Chart", 24, 141, 552, 310, new Color32(32, 43, 41, 255));
        for (int i = 1; i < 9; i++) Fill(page, "Grid", 24 + i * 61, 141, 1, 310, new Color(1, 1, 1, .05f));
        for (int i = 1; i < 5; i++) Fill(page, "Grid", 24, 141 + i * 62, 552, 1, new Color(1, 1, 1, .05f));
        Color RouteColor(int route) => route == f.Route ? Gold : route == 2 && !Trip.Built ? Wine : Green;
        Line(page, 79, 296, 187, 296, 5, Gold); Line(page, 417, 296, 521, 296, 5, Gold);
        Line(page, 187, 296, 417, 296, 5, RouteColor(0));
        for (int i = 1; i <= 2; i++)
        {
            int y = i == 1 ? 192 : 394;
            Line(page, 187, 296, 300, y, 5, RouteColor(i)); Line(page, 300, y, 417, 296, 5, RouteColor(i));
        }
        int[] xs = { 79, 187, 300, 300, 417, 521 }, ys = { 296, 296, 192, 394, 296, 296 };
        for (int i = 0; i < 6; i++)
        {
            int x = xs[i], y = ys[i];
            Fill(page, "Station", x - 10, y - 10, 20, 20, Gold).rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            Fill(page, "Pin", x - 5, y - 5, 10, 10, Wine);
            Txt(page, "Name", data.Station(i), x - 52, y + (i == 2 ? -43 : 15), 104, 28, 16, Ivory, true);
        }
        bool unlocked = f.Position < Game.Simulation.ValleyRoutes.Lock;
        int fastest = Trip.Routes.Fastest(f.Storm, Trip.Built);
        Label("Fastest   /   " + data.Lines[fastest], 605, 143, 320).color = Gold;
        Label("Fewest links   /   " + Trip.Routes.FewestStops(), 605, 183, 320);
        Key("Automatic", 605, 233, 307, () => SelectLine(-1), unlocked, f.Automatic);
        for (int i = 0; i < 3; i++)
        {
            int id = i;
            bool open = i != 2 || Trip.Built;
            Key(data.Lines[i] + (!open ? "  /  Build rails" : i == f.Route ? "  /  Selected" : ""), 605, 287 + 53 * i, 307,
                () => SelectLine(id), unlocked && open, !f.Automatic && i == f.Route);
        }
        Label(unlocked ? "Gold marks the selected route. Automatic routing follows the weather." : "Switch locked. The train has reached the junction.", 24, 469, 870);
    }

    void SelectLine(int route) { Trip.Select(route); line.text = data.Lines[Trip.State.Route]; Redraw(); }

    void TrainPage()
    {
        Label("BLACK DEVOTION    /    " + (Trip.Train.Split ? "Coupling open" : "Coupled"), 28, 86, 720, 40, 20).color = Gold;
        int k = 0;
        void DrawCars(Node<int> n, bool loose)
        {
            for (; n != null; n = n.sonraki)
            {
                int x = 28 + 222 * k++;
                Fill(page, "Coach", x, 145, 206, 117, loose ? Wine : Coal);
                Icon(page, x + 86, 164, 1);
                Txt(page, "Wagon", cars[n.veri], x, 209, 206, 38, 19, Ivory, true);
                if (k > 1) Line(page, x - 16, 204, x, 204, 4, loose && n.onceki == null ? Wine : Gold);
            }
        }
        DrawCars(Trip.Train.First, false); DrawCars(Trip.Train.Detached, true);
        bool edit = Home && !Trip.Train.Split && !Boarding;
        int price = data.Car(1).price;
        Key("Add cargo  /  " + price, 28, 291, 205, () => Upgrade(0), edit && Trip.Train.Count == 3 && Market.Money >= price, true);
        Key("Insert armor", 250, 291, 205, () => { Trip.Train.InsertArmor(); Redraw(); }, edit);
        Key("Reverse", 472, 291, 205, () => Upgrade(2), edit);
        Key("Auto-Arrange", 694, 291, 205, () => Upgrade(1), edit);
        Key(Trip.Train.Split ? "Recouple" : "Decouple", 28, 354, 205, SwitchCoupling,
            !Boarding && !Trip.Arrived && (Trip.Train.Split || Trip.Train.Count > 1) && (!Trip.Train.Split || Trip.State.Position <= Trip.State.CutAt + .05f), true);
        Key("Passengers", 250, 354, 205, () => Open(Tab.Passengers));
        Key("Inventory", 472, 354, 205, () => Open(Tab.Inventory));
        Label(Trip.State.Ambush ? "Recouple before the countdown expires. Hold R to rewind." : Trip.Train.Split ? "Hold S until the train reaches the detached wagons, then recouple." :
            Boarding ? "Boarding in progress. Shunting resumes after boarding." : Home ? "Insert the armored wagon behind the lead car. Reverse flips the entire consist." :
            "The consist can be rearranged at the departure station.", 28, 426, 865, 74);
    }

    void PassengerPage()
    {
        var q = station.QueueState;
        Label("PLATFORM    /    " + data.Station(0), 24, 82, 421).color = Gold;
        Label("Regular queue", 24, 133, 240); Label((q.Remaining - q.VipCount).ToString(), 371, 133, 64);
        Label("VIP priority", 24, 179, 240); Label(q.VipCount.ToString(), 371, 179, 64).color = Gold;
        Label("On board", 24, 225, 230); Label(OnBoard + " / " + data.Car(0).capacity, 370, 225, 82);
        Fill(page, "Capacity", 24, 276, 420, 9, Coal);
        Fill(page, "Occupied", 24, 276, 420f * OnBoard / data.Car(0).capacity, 9, Green);
        Label(!Home ? "Platform closed" : q.Remaining == 0 ? "Boarding complete" : (q.Boarding ? "Boarding   /   " : "Next   /   ") + (q.VipCount > 0 ? "VIP" : "Regular") + " passenger", 24, 301, 420);
        if (Home)
        {
            Key("Board passengers", 24, 362, 243, station.BeginBoarding, !q.Boarding && q.Remaining > 0 && !Trip.Train.Split, true);
            Key("Cancel ticket", 277, 362, 166, station.Cancel, q.CanCancel);
            Key(station.Platform ? "Train view" : "Platform view", 24, 424, 419, () => { station.ToggleView(); Redraw(); });
        }
    }

    void TrackPage()
    {
        Label("CANYON    /    " + (game.Canyon.Ready ? "Line open" : "Track incomplete"), 24, 86, 421).color = Gold;
        Label("Connect all four spans to open the shortcut.", 24, 127, 418, 60);
        for (int i = 0; i < 4; i++)
        {
            int cell = i;
            bool placed = (game.Canyon.Mask & (1 << i)) != 0;
            Key((placed ? "Remove " : "Place ") + (i + 1) + (placed ? "  /  +25 gold" : "  /  25 gold"), 24 + 214 * (i % 2), 201 + 60 * (i / 2), 204, () => Edit(cell), true, !placed);
        }
        Key("Undo   Ctrl+Z", 24, 338, 204, () => Edit(-1), game.Canyon.CanUndo);
        Key("Redo   Ctrl+Y", 238, 338, 204, () => Edit(-2), game.Canyon.CanRedo);
        Key("View routes", 24, 446, 418, () => Open(Tab.Map));
    }
    public void Edit(int cell)
    {
        if (!Active || Current != Tab.Track) return;
        if (!game.Edit(cell))
        {
            if (cell >= 0 || (cell == -1 ? game.Canyon.CanUndo : game.Canyon.CanRedo))
                Note("Not enough gold   /   Each span costs 25 gold");
            return;
        }
        Note("Track updated   /   25 gold per span");
        view.ShowRails(game.Canyon.Mask); line.text = data.Lines[Trip.State.Route]; Redraw();
    }
    void Upgrade(int id)
    {
        game.Workshop(id, data.Car(id == 3 ? 2 : 1).price, data.Car(1).capacity);
        Redraw();
    }
    void WorkshopPage()
    {
        Label("UPGRADES     /     " + Market.Money + " gold", 28, 84, 750).color = Gold;
        string[] names = { "Extra freight wagon", "Reinforced couplings", "Engine upgrade" };
        string[] details = { "Increase total payload to 100 kg", "Repel bandit attacks", "Raise top speed from 38 to 46 m/s" };
        for (int i = 0; i < 3; i++)
        {
            int id = i == 0 ? 0 : i + 2, y = 146 + i * 102, cost = i == 2 ? 30 : data.Car(i + 1).price;
            bool owned = i == 0 ? Trip.Train.Count == 4 : i == 1 ? Trip.Protected : Trip.Upgraded;
            Fill(page, "Upgrade", 26, y, 895, 89, Coal); Icon(page, 45, y + 28, i == 0 ? 1 : 7);
            Label(names[i], 99, y + 7, 535, 36, 21);
            Label(details[i], 99, y + 43, 560, 34, 16).color = Gold;
            Key(owned ? "Installed" : "Buy  /  " + cost + " gold", 690, y + 22, 205, () => Upgrade(id),
                !owned && !Trip.Train.Split && !Boarding && Market.Money >= cost, true);
        }
        Label(Trip.Train.Split ? "Recouple first." : Boarding ? "Finish boarding before shunting." : "Installed upgrades carry over to the next service.", 28, 460, 840);
    }
}
