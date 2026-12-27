using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CaravanController : MonoBehaviour
{
    StationBoarding station;
    ValleyView view;
    CaravanPanel panel;
    readonly RingQueue<string> feed = new RingQueue<string>(8);
    JourneyFrame previous, sampled;
    int throttle;
    bool rewind;
    float nextMessage;
    int patienceTicks;
    InputAction back, undo, redo;
    public Caravan Game { get; private set; }
    static Caravan continuation;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearTrip() => continuation = null;
    internal static void ContinueWith(Caravan prior) => continuation = prior;

    internal void Setup(StationBoarding boarding, Transform departure, ValleyDefinition data)
    {
        station = boarding;
        patienceTicks = data.PatienceSeconds * 50;
        bool continuing = continuation != null;
        Game = continuation == null ? new Caravan(data.CreateJourney(), data.CreateMarket())
            : continuation.Next(data.CreateJourney());
        continuation = null;
        Game.Trip.Telegraph += Receive;
        view = new ValleyView(data, departure);
        view.ShowRails(Game.Canyon.Mask);
        panel = new CaravanPanel(transform, Game, view, data, Depart, boarding, continuing);
        view.Draw(Game.Trip, false);
    }

    void OnEnable()
    {
        back = new InputAction(binding: "<Keyboard>/escape");
        undo = new InputAction(binding: "<Keyboard>/z");
        redo = new InputAction(binding: "<Keyboard>/y");
        back.performed += OnBack;
        undo.performed += OnEdit;
        redo.performed += OnEdit;
        back.Enable(); undo.Enable(); redo.Enable();
        if (Game != null) Game.Trip.Telegraph += Receive;
    }
    void OnBack(InputAction.CallbackContext ctx) => panel?.Back();
    void OnEdit(InputAction.CallbackContext ctx)
    {
        var k = Keyboard.current;
        if (k != null && (k.leftCtrlKey.isPressed || k.rightCtrlKey.isPressed)) panel?.Edit(ctx.action == undo ? -1 : -2);
    }
    void OnDestroy() => view?.Dispose();

    void OnDisable()
    {
        back.performed -= OnBack;
        undo.performed -= OnEdit;
        redo.performed -= OnEdit;
        back.Dispose(); undo.Dispose(); redo.Dispose();
        if (Game != null) Game.Trip.Telegraph -= Receive;
    }
    void Receive(string message) => feed.Enqueue(message);

    void Depart()
    {
        if (station.Busy) { panel.Note("Boarding in progress"); return; }
        if (!Game.Depart(station.Aboard)) { panel.Note("Recouple before departing"); return; }
        station.Leave();
        panel.Drive();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.tabKey.wasPressedThisFrame) panel.ToggleNavigation();
            throttle = kb.wKey.isPressed ? 1 : kb.sKey.isPressed ? -1 : 0;
            rewind = kb.rKey.isPressed;
        }
        var mouse = Mouse.current;
        if (mouse != null && panel.Active && !station.Platform) view.Scroll(mouse.scroll.ReadValue().y);
    }

    void FixedUpdate()
    {
        if (!panel.Active || Game.Settled) return;
        if (!Game.Running)
        {
            if (station.QueueState.TickPatience(patienceTicks, out var passenger))
            {
                station.Expire(passenger);
                panel.Receive("Platform   /   One passenger left the queue");
            }
            return;
        }
        bool reverse = panel.ReadCompass() || rewind;
        previous = Game.Trip.State;
        Game.Trip.Step(throttle, reverse);
        sampled = Game.Trip.State;
        if (reverse) feed.Clear();
        if (Time.unscaledTime >= nextMessage && feed.TryDequeue(out var text))
        {
            panel.Receive(text);
            nextMessage = Time.unscaledTime + 2;
        }
        panel.Dashboard(reverse);
    }

    void LateUpdate()
    {
        var state = Game.Trip.State;
        float position = state.Position;
        // The renderer trails by one fixed tick. Rewind uses the same pair in reverse.
        if (sampled.Tick == state.Tick && previous.Route == state.Route &&
            previous.Split == state.Split && previous.LostMask == state.LostMask &&
            Mathf.Abs(previous.Tick-state.Tick)==1 && panel.Active && !Game.Settled)
        {
            float fraction = (float)((Time.timeAsDouble-Time.fixedTimeAsDouble)/Time.fixedDeltaTime);
            position = Mathf.Lerp(previous.Position,state.Position,fraction);
        }
        view.Draw(Game.Trip, station.Platform, position);
    }
}
