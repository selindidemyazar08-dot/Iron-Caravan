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
    internal StationSession<Transform> QueueState => session;
    internal event System.Action Changed;
    internal void Expire(Transform actor)
    {
        actor.gameObject.SetActive(false);
        Changed?.Invoke();
    }
    internal void Cancel()
    {
        if (session.Cancel(out var actor)) actor.gameObject.SetActive(false);
        Changed?.Invoke();
    }
    bool savedOrtho;
    bool platformView;
    internal bool Platform => platformView;
    internal bool Busy => session.Boarding;
    internal int Aboard => session.Aboard;
    internal void Leave()
    {
        if (platformView) ToggleView();

    }
    internal void ClosePlatform()
    {
        if (platformView) ToggleView();
    }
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

        var data = Resources.Load<ValleyDefinition>("Valley");
        int index = 0;
        foreach (var actor in actors)
            if (actor.parent == station && actor.gameObject.activeSelf &&
                (actor.name == "PassengerActor" || actor.name == "Reader" ||
                 actor.name == "Traveller" || actor.name == "Rancher"))
            {
                if (++index > data.Car(0).capacity) continue;
                if (index == data.VipTicket) session.Priority(actor, 0);
                else session.Enqueue(actor);
            }

        if (!EventSystem.current && !FindAnyObjectByType<EventSystem>())
        {
            var events = new GameObject("Station Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(events, gameObject.scene);
        }

        gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        gameObject.AddComponent<GraphicRaycaster>();

        gameObject.AddComponent<CaravanController>().Setup(this, station, data);
    }

    internal void ToggleView()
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

    internal void BeginBoarding()
    {
        if (session.TryStart())
            StartCoroutine(BoardInOrder());
    }

    IEnumerator BoardInOrder()
    {
        Changed?.Invoke();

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

            Changed?.Invoke();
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

}
