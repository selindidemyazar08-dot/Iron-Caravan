using System.Collections;
using System.Collections.Generic;
using Game.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class StationBoarding : MonoBehaviour
{
    readonly StationSession<Transform> session = new StationSession<Transform>();
    Transform coach;
    Text title, counts, status, nextLabel;
    Button board, next, back;
    bool savedOrtho;
    bool platformView;
    Vector3 savedPosition;
    Quaternion savedRotation;
    const string ScenePath = "Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
        Install(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Install(Scene scene, LoadSceneMode mode)
    {
        if (scene.path != ScenePath) return;

        foreach (var root in scene.GetRootGameObjects())
            if (root.GetComponent<StationBoarding>()) return;

        foreach (var root in scene.GetRootGameObjects())
            foreach (var station in root.GetComponentsInChildren<Transform>())
            {
                if (station.name != "Departure" || !station.Find("Passenger")) continue;

                var host = new GameObject("Station Boarding", typeof(RectTransform));
                SceneManager.MoveGameObjectToScene(host, scene);
                host.AddComponent<StationBoarding>().Setup(station);
                return;
            }
    }

    void Setup(Transform station)
    {
        coach = station.Find("Passenger");

        // Kalkış peronunda sıra artan dünya Z yönünde uzanıyor.
        var actors = station.GetComponentsInChildren<Transform>();

        InsertionSort.SortInPlace(
            actors,
            Comparer<Transform>.Create(
                (a, b) => a.position.z.CompareTo(b.position.z)));

        foreach (var actor in actors)
            if (actor.parent == station && actor.gameObject.activeSelf &&
                (actor.name == "PassengerActor" || actor.name == "Reader" ||
                 actor.name == "Traveller" || actor.name == "Rancher"))
                session.Enqueue(actor);

        if (!EventSystem.current && !FindAnyObjectByType<EventSystem>())
        {
            var events = new GameObject("Station Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(events, gameObject.scene);
        }

        gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;

        gameObject.AddComponent<GraphicRaycaster>();

        var panel = Box("Station panel", transform, 24, 24, 320, 372);
        panel.gameObject.AddComponent<Image>().color = new Color32(16, 32, 36, 242);

        Label(panel, "IRON CARAVAN    /    01", 14, 15).color = new Color32(235, 190, 115, 255);

        title = Label(panel, "Title", 49, 26);
        counts = Label(panel, "Counts", 91, 19);
        status = Label(panel, "Status", 125, 17);

        board = Control(panel, "Bindir", 18, 174, 284, BeginBoarding);
        next = Control(panel, "Tren", 18, 236, 166, Forward);
        nextLabel = next.GetComponentInChildren<Text>();
        back = Control(panel, "Geri", 194, 236, 108, Back);

        Control(panel, "Peron / Harita", 18, 298, 284, ToggleView);

        Refresh();
    }

    void ToggleView()
    {
        if (!Camera.main) return;

        var cameraTransform = Camera.main.transform;

        if (platformView)
        {
            Camera.main.orthographic = savedOrtho;
            cameraTransform.SetPositionAndRotation(savedPosition, savedRotation);
        }
        else
        {
            savedPosition = cameraTransform.position;
            savedRotation = cameraTransform.rotation;
            savedOrtho = Camera.main.orthographic;

            Camera.main.orthographic = false;
            cameraTransform.position = Door + new Vector3(11, 4, 10);
            cameraTransform.LookAt(Door + new Vector3(3, 1.6f, 3));
        }

        platformView = !platformView;
    }

    Vector3 Door => coach.TransformPoint(-2.9f, 0, -6.5f);

    void BeginBoarding()
    {
        if (session.TryStart())
            StartCoroutine(BoardInOrder());
    }

    IEnumerator BoardInOrder()
    {
        Refresh();

        while (session.Boarding)
        {
            var actor = session.NextPassenger;
            var target = Door;

            target.y = actor.position.y;

            var approach = new Vector3(6.7f, target.y, actor.position.z);

            yield return Walk(actor, approach);
            yield return Walk(actor, target);

            var passenger = session.CompleteBoarding();

            passenger.SetParent(coach, true);
            passenger.localPosition = new Vector3(0, 1.6f, -6 + (session.Aboard - 1) * 1.5f);
            passenger.gameObject.SetActive(false);

            Refresh();
        }
    }

    static IEnumerator Walk(Transform actor, Vector3 target)
    {
        if (actor.position == target)
            yield break;

        actor.forward = (target - actor.position).normalized;

        while (actor.position != target)
        {
            actor.position = Vector3.MoveTowards(actor.position, target, 4f * Time.deltaTime);
            yield return null;
        }
    }

    void Forward()
    {
        session.Forward();
        Refresh();
    }

    void Back()
    {
        session.Back();
        Refresh();
    }

    void Refresh()
    {
        int remaining = session.Remaining;
        int aboard = session.Aboard;
        bool boarding = session.Boarding;
        var current = session.Current;

        title.text = current == Page.Station ? "Kalkış istasyonu" :
            current == Page.Train ? "Tren" : "Yolcu bilgileri";

        counts.text = $"Peronda   {remaining}       Trende   {aboard}";

        status.text = current == Page.Passengers
            ? (aboard == 0 ? "Vagon boş" : $"Son binen: {session.LastPassenger.name}")
            : current == Page.Train
                ? $"Yolcu vagonu   /   {aboard} kişi"
                : boarding
                    ? $"Yolcu {aboard + 1:00} biniyor..."
                    : remaining == 0
                        ? "Biniş tamamlandı"
                        : "Binişe hazır";

        board.gameObject.SetActive(current == Page.Station);
        board.interactable = !boarding && remaining > 0;

        nextLabel.text = current == Page.Station ? "Tren" : "Yolcular";
        next.gameObject.SetActive(current != Page.Passengers);

        back.interactable = session.CanGoBack;
    }

    static RectTransform Box(string id, Transform parent, int x, int y, int w, int h)
    {
        var rect = new GameObject(id, typeof(RectTransform)).GetComponent<RectTransform>();

        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);

        return rect;
    }

    static Text Label(RectTransform parent, string value, int y, int size)
    {
        var label = Box(value, parent, 18, y, (int)parent.sizeDelta.x - 36, 36)
            .gameObject.AddComponent<Text>();

        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleLeft;
        label.text = value;
        label.raycastTarget = false;

        return label;
    }

    static Button Control(RectTransform panel, string value, int x, int y, int width, UnityEngine.Events.UnityAction action)
    {
        var rect = Box(value, panel, x, y, width, 54);

        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color32(33, 119, 111, 255);

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        Label(rect, value, 9, 20).alignment = TextAnchor.MiddleCenter;

        return button;
    }
}