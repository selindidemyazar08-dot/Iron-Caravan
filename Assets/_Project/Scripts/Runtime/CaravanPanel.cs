using Game.Simulation;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static Brass;
using UnityEngine.Events;

internal sealed partial class CaravanPanel
{
    internal enum Tab { Map, Train, Passengers, Track, Market, Inventory, Compass, Workshop, Scores, Events, World }
    readonly string[] titles = { "Route Map", "Train Management", "Passengers", "Track Editor", "Market", "Inventory", "Time Compass", "Workshop", "Leaderboard", "Event Notifications" };
    readonly string[] labels = { "Routes", "Train", "Passengers", "Track", "Market", "Inventory", "Compass", "Workshop", "Scores", "Events" };
    readonly string[] cars = { "Coach", "Freight", "Armored", "Freight II" };
    readonly UIScreenStack<Tab> history = new UIScreenStack<Tab>();
    readonly Caravan game;
    readonly ValleyView view;
    readonly ValleyDefinition data;
    readonly StationBoarding station;
    readonly RectTransform canvas, hud, menu;
    readonly Button[] nav = new Button[10];
    readonly Text wallet, weight, people, line, speed, seconds, progress, alert, weather, bannerText;
    readonly RectTransform banner;
    readonly Button depart, couple, returnButton;
    readonly string[] speeds = new string[64], times = new string[501], distances = new string[101];
    readonly string[] messages = new string[6];
    readonly Image progressFill;
    RectTransform page;
    Text timeLeft;
    Image sand;
    Button hold;
    int eventCount, lastLoss;
    readonly string[] countdown = new string[51];
    int OnBoard => game.Settled ? 0 : Home ? station.Aboard : game.Passengers;
    bool arrived, editing, showingTop;
    public bool Holding { get; private set; }
    public bool Active => hud.gameObject.activeSelf;
    Journey Trip => game.Trip;
    Market Market => game.Market;
    bool collapsed;
    Tab Current => collapsed ? Tab.World : history.Current();

    public void ToggleNavigation()
    {
        if (!Active) return;
        collapsed = !collapsed;
        Redraw();
        Dashboard(false);
    }
    bool Home => !game.Running;
    bool Boarding => station.Busy;
    string Weight => Market.Inventory.yuk_ogren() + " / " + Market.Capacity + " kg";

    public CaravanPanel(Transform parent, Caravan game, ValleyView view, ValleyDefinition data,
        UnityAction start, StationBoarding station, bool continuing)
    {
        this.game = game; this.view = view; this.data = data; this.station = station;
        Begin(parent);
        canvas = Box(parent, "Safe Area", 0, 0, 1280, 720);
        canvas.anchorMin = canvas.anchorMax = new Vector2(.5f, .5f);
        canvas.anchoredPosition = Vector2.zero;
        menu = Box(canvas, "Main Menu", 0, 0, 1280, 720);
        var sign = Plate(menu, "Nameplate", 70, 138, 442, 412);
        Fill(sign, "Crest", 9, 9, 424, 214, new Color32(56, 31, 31, 255));
        Line(sign, 36, 55, 160, 55, 2, Bronze); Line(sign, 282, 55, 406, 55, 2, Bronze);
        Icon(sign, 205, 13, 1);
        Txt(sign, "Era", "1 8 8 7", 166, 45, 110, 24, 16, Gold, true);
        Txt(sign, "Iron", "I R O N", 10, 67, 422, 72, 60, Gold, true);
        Txt(sign, "Caravan", "CARAVAN", 10, 127, 422, 83, 70, Ivory, true);
        Btn(sign, "Play", "Play", 34, 254, 374, 60, Play, true);
        Btn(sign, "Exit", "Exit", 34, 330, 374, 52, Quit);
        hud = Box(canvas, "HUD", 0, 0, 1280, 720);
        banner = Plate(hud, "Event banner", 414, 102, 452, 69);
        Fill(banner, "Ribbon", 2, 3, 448, 64, Wine);
        Icon(banner, 17, 18, 9);
        bannerText = Txt(banner, "Dispatch", "", 58, 5, 378, 59, 18, Ivory, true);
        banner.gameObject.SetActive(false);
        for (int i=0;i<=50;i++) countdown[i]="RECOUPLE   /   "+(i/10)+"."+(i%10)+" s";
        history.Open(Tab.World);
        for (int i = 0; i < 64; i++) speeds[i] = (i - 10) + " m/s";
        for (int i = 0; i <= 500; i++) times[i] = (i * .02f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " s";
        for (int i = 0; i <= 100; i++) distances[i] = i + "%";
        var bar = Plate(hud, "Instrument rail", 18, 14, 1244, 65);
        Txt(bar, "Brand", "IRON CARAVAN", 18, 0, 186, 65, 21, Gold);
        Text Gauge(string name, int x, int w)
        {
            Fill(bar, "Rivet", x - 14, 12, 1, 41, Bronze);
            Txt(bar, name + " heading", name, x, 6, w, 20, 13, Gold);
            return Txt(bar, name, "", x, 25, w, 33, 19, Ivory);
        }
        wallet = Gauge("TREASURY", 218, 143); weight = Gauge("CARGO", 380, 148);
        people = Gauge("ON BOARD", 548, 124); line = Gauge("ROUTE", 686, 140);
        weather = Gauge("WEATHER", 843, 140); speed = Gauge("SPEED", 995, 105);
        seconds = Gauge("REWIND", 1122, 111);
        for (int i = 0; i < 10; i++)
        {
            int id = i;
            var b = Btn(hud, labels[i], labels[i], 18, 96 + i * 53, 186, 47, () => Open((Tab)id));
            var text = b.GetComponentInChildren<Text>();
            text.rectTransform.anchoredPosition += Vector2.right * 18;
            Icon(b.transform, 12, 7, i); nav[i] = b;
        }
        var toggle = Btn(hud, "Toggle navigation", "", 18, 88, 46, 38, ToggleNavigation);
        for (int i=0; i<3; i++) Fill(toggle.transform, "Bar", 11, 10+i*8, 24, 3, Gold);
        var footer = Plate(hud, "Service", 18, 644, 1244, 61);
        progress = Txt(footer, "Progress", "", 15, 4, 60, 52, 18, Gold);
        Fill(footer, "Track", 77, 28, 186, 7, Coal);
        progressFill = Fill(footer, "Distance", 77, 28, 0, 7, Gold);
        progressFill.rectTransform.pivot = new Vector2(0, .5f);
        alert = Txt(footer, "Telegraph", "", 284, 4, 540, 53, 17, Ivory);
        depart = Btn(footer, "Depart", "Depart", 1024, 8, 207, 45, start, true);
        couple = Btn(footer, "Recouple", "Recouple", 1024, 8, 207, 45, () => SwitchCoupling());
        returnButton = Btn(footer, "Terminal", "Sell at terminal", 1024, 8, 207, 45, () => Open(game.Settled ? Tab.Scores : Tab.Market), true);
        Btn(footer, "Menu", "Main Menu", 843, 8, 164, 45, Menu);
        station.Changed += PassengerChanged;
        hud.gameObject.SetActive(false);
        if (continuing) Play();
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }

    void Menu()
    {
        if (Boarding) { Note("Boarding in progress"); return; }
        Close();
        view.Title = true;
        hud.gameObject.SetActive(false); menu.gameObject.SetActive(true);
    }

    void Play()
    {
        view.Title = false;
        menu.gameObject.SetActive(false); hud.gameObject.SetActive(true);
        Note(Home ? "Board passengers, load cargo and select a route." : "W   Accelerate      S   Brake / reverse      R   Rewind");
        Sync(); Dashboard(false);
    }

    void Sync()
    {
        wallet.text = Market.Money + " gold";
        weight.text = Weight;
        people.text = OnBoard + " / " + data.Car(0).capacity;
        depart.gameObject.SetActive(Home);
        depart.interactable = !Boarding && !Trip.Train.Split;
        couple.gameObject.SetActive(!Home && Trip.State.Split && !Trip.Arrived);
        returnButton.gameObject.SetActive(Trip.Arrived);
        returnButton.GetComponentInChildren<Text>().text = game.Settled ? "Leaderboard" : "Sell at terminal";
        int slot = 0;
        for (int i = 0; i < nav.Length; i++)
        {
            var tab = (Tab)i;
            bool available = Home || (tab != Tab.Track && tab != Tab.Workshop);
            nav[i].gameObject.SetActive(!collapsed && available);
            if (available) ((RectTransform)nav[i].transform).anchoredPosition = new Vector2(111, -155.5f - 49 * slot++);
            nav[i].targetGraphic.color = tab == Current ? Wine : Coal;
        }
    }

    public void Drive()
    {
        collapsed = true;
        Close(); Sync();
        Note("W   Accelerate      S   Brake / reverse      R   Rewind");
        Dashboard(false);
    }

    public void Note(string message)
    {
        alert.text = message;
    }

    public void Receive(string message)
    {
        messages[eventCount++ % messages.Length] = message;
        Note(message);
        if (Current == Tab.Events) Redraw();
    }

    void PassengerChanged()
    {
        Sync();
        if (Current == Tab.Passengers || Current == Tab.Train) Redraw();
    }

    public void Dashboard(bool rewind)
    {
        var f = Trip.State;
        if (lastLoss != f.LostMask)
        {
            lastLoss = f.LostMask;
            if (Current == Tab.Inventory || Current == Tab.Market || Current == Tab.Passengers || Current == Tab.Map) Redraw();
            else Sync();
        }
        if (Trip.Arrived != arrived)
        {
            arrived = Trip.Arrived;
            Close(); Sync();
            Note(arrived ? "Arrival   /   Open the market to sell and unload." : "Journey resumed");
        }
        int percent = Mathf.Clamp((int)(100 * (f.Position - Journey.Start) / (Journey.End - Journey.Start)), 0, 100);
        progress.text = distances[percent];
        if (progressFill.rectTransform.sizeDelta.x != percent * 1.86f)
            progressFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, percent * 1.86f);
        speed.text = speeds[(int)f.Speed + 10];
        line.text = data.Lines[f.Route];
        weather.text = f.Storm ? "Salt storm" : "Clear";
        weather.color = f.Storm ? Gold : Ivory;
        seconds.text = times[Trip.Recorded];
        if (timeLeft) timeLeft.text = seconds.text;
        if (sand) sand.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Trip.Recorded * .8f);
        if (hold) hold.interactable = Trip.Recorded > 0 && !game.Settled;
        couple.interactable = !rewind && f.Split && f.Position <= f.CutAt + .05f;
        couple.gameObject.SetActive(!Home && f.Split && !Trip.Arrived);
        int phase = Trip.AttackPhase;
        bool loss = f.LostMask != 0 && f.Tick-f.StrikeTick >= Journey.RescueTicks && f.Tick-f.StrikeTick < Journey.RescueTicks+220;
        bool warn = Current == Tab.World && !Trip.Arrived && (phase < 0 || f.Storm || f.Split || rewind || loss);
        if (banner.gameObject.activeSelf != warn) banner.gameObject.SetActive(warn);
        if (warn) bannerText.text = rewind ? "TIME COMPASS   /   Rewinding" :
            phase < 0 ? "AMBUSH   /   Bandits approaching!" :
            f.Ambush ? countdown[(Trip.Remaining+4)/5] :
            loss ? "WAGON LOST   /   Hold R to rewind" : f.Split ?
            (f.Ambush ? "BANDIT ATTACK   /   Coupling cut" : "WAGONS DETACHED") :
            (f.Route == 0 ? "SALT STORM   /   Main line slowed" : "SALT STORM   /   Alternate route");
        if (rewind) alert.text = "Rewinding   /   Release to resume";
        else if (f.Ambush) alert.text = countdown[(Trip.Remaining+4)/5];
        else if (loss) alert.text = "Wagon lost   /   Hold R, release, then Recouple";
        else if (f.Split) alert.text = couple.interactable ?
            (f.Ambush ? "Broken link   /   Recouple now" : "Coupling open   /   Recouple now") :
            "Coupling cut   /   Hold S to reverse to the wagons";
        else if (alert.text == "Rewinding   /   Release to resume" || alert.text == "Wagon lost   /   Hold R, release, then Recouple") alert.text = "Journey resumed";
        int key = f.Route + (f.Storm ? 4 : 0) + (f.Split ? 8 : 0) + (couple.interactable ? 16 : 0) + (f.Position >= Game.Simulation.ValleyRoutes.Lock ? 32 : 0);
        if (key != previous && (Current == Tab.Map || Current == Tab.Train)) Redraw();
        previous = key;
    }
    int previous = -1;

    internal void Back()
    {
        if (!Active) { Play(); return; }
        if (collapsed && history.Current() != Tab.World) { ToggleNavigation(); return; }
        if (history.Back()) Redraw(); else Menu();
    }
    void Close()
    {
        history.Clear(); history.Open(Tab.World); Redraw();
    }
    void Open(Tab tab)
    {
        collapsed = false;
        if (Current != tab) history.Open(tab);
        showingTop = false;
        Redraw();
    }

    void Redraw()
    {
        if (editing) return;
        editing = true;
        if (page) { Release(page); page = null; }
        timeLeft = null; sand = null; hold = null; Holding = false;
        banner.gameObject.SetActive(false);
        if (Current != Tab.Passengers) station.ClosePlatform();
        view.Editor = Current == Tab.Track;
        view.Map = Current == Tab.Map && !showingTop;
        Sync();
        if (Current != Tab.World)
        {
            bool small = view.Editor || Current == Tab.Passengers || Current == Tab.Compass;
            int width = small ? 470 : 948;
            page = Plate(hud, titles[(int)Current], small ? 224 : 255, 96, width, 528);
            Fill(page, "Header", 2, 3, width - 4, 63, new Color32(50, 34, 37, 255));
            Icon(page, 20, 18, (int)Current);
            Txt(page, "Title", titles[(int)Current], 66, 4, width - 178, 60, 24, Gold);
            Btn(page, "Back", "Back", width - 103, 14, 84, 38, Back);
            switch (Current)
            {
                case Tab.Map: MapPage(); break;
                case Tab.Train: TrainPage(); break;
                case Tab.Passengers: PassengerPage(); break;
                case Tab.Track: TrackPage(); break;
                case Tab.Market: MarketPage(); break;
                case Tab.Inventory: InventoryPage(); break;
                case Tab.Compass: CompassPage(); break;
                case Tab.Workshop: WorkshopPage(); break;
                case Tab.Scores: RankingPage(); break;
                case Tab.Events: EventPage(); break;
            }
        }
        editing = false;
    }
    Text Label(string s, int x, int y, int w, int h = 36, int size = 18) => Txt(page, s, s, x, y, w, h, size, Ivory);
    Button Key(string label, int x, int y, int w, UnityAction fn, bool active = true, bool red = false)
    {
        var b = Btn(page, label, label, x, y, w, 45, fn, red); b.interactable = active; return b;
    }
    void SwitchCoupling()
    {
        Trip.Couple(!Trip.Train.Split);
        Note(Trip.Train.Split ? "Coupling open" : "Wagons coupled");
        Redraw();
        Dashboard(false);
    }
}
