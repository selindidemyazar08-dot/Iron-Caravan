using System.Globalization;
using UnityEngine;
using Game.Simulation;

internal sealed class ValleyView
{
    sealed class Path
    {
        readonly Vector3[] points;
        readonly float[] distances;
        public Path(TextAsset csv)
        {
            var rows = csv.text.Trim().Split('\n');
            points = new Vector3[rows.Length - 1];
            distances = new float[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                var fields = rows[i + 1].Split(',');
                distances[i] = Read(fields[0]);
                points[i] = new Vector3(Read(fields[1]), Read(fields[2]), Read(fields[3]));
            }
        }
        static float Read(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        public Vector3 At(float s)
        {
            int l = 0, h = points.Length - 1;
            while (h - l > 1)
            {
                int m = (h + l) / 2;
                if (distances[m] <= s) l = m; else h = m;
            }
            return Vector3.Lerp(points[l], points[h], Mathf.InverseLerp(distances[l], distances[h], s));
        }
    }

    readonly Path[] paths = new Path[3];
    readonly Transform[] cars = new Transform[4];
    readonly float[] positions = new float[4];
    readonly Transform engine;
    readonly Camera camera;
    readonly GameObject[] pieces = new GameObject[4];
    readonly ObjectPool<GameObject> bandits;
    readonly GameObject[] attackers = new GameObject[3];
    readonly LineRenderer highlight;
    readonly Light sun;
    readonly Color daylight;
    readonly float brightness;
    bool storm;
    public float Zoom = 38;
    public bool Map, Editor, Title = true;
    int shown = -1;

    public ValleyView(ValleyDefinition data, Transform station)
    {
        for (int i = 0; i < 3; i++) paths[i] = new Path(data.Track(i));
        camera = Camera.main;
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (light.type == LightType.Directional) { sun = light; break; }
        if (sun) { daylight = sun.color; brightness = sun.intensity; }
        engine = Object.Instantiate(data.Engine).transform;
        for (int i = 0; i < 3; i++) cars[i] = station.Find(data.Car(i).prefab.name);
        cars[3] = Object.Instantiate(data.Car(1).prefab).transform;
        cars[3].gameObject.SetActive(false);
        bandits = new ObjectPool<GameObject>(() =>
        {
            var actor = Object.Instantiate(data.Bandit);
            actor.SetActive(false);
            return actor;
        }, attackers.Length);
        var mats = GameObject.Find("PuzzleLine").GetComponent<Renderer>().sharedMaterials;
        for (int i = 0; i < 4; i++)
        {
            var part = new GameObject("Kanyon " + (i + 1));
            pieces[i] = part;
            for (int j = 0; j < 5; j++)
            {
                float s = 80.759f + (i * 5 + j) * 2.004f;
                Vector3 a = paths[2].At(s), b = paths[2].At(s + 2.004f);
                var rotation = Quaternion.LookRotation(b - a);
                var mid = (a + b) * .5f;
                Beam(part.transform, mid + Vector3.down * .24f, rotation, new Vector3(4.5f, .2f, .34f), mats[1]);
                for (int k = -1; k <= 1; k += 2)
                    Beam(part.transform, mid + rotation * new Vector3(k * 1.49f, -.07f, 0), rotation,
                        new Vector3(.16f, .14f, 2.025f), mats[0]);
            }
            part.SetActive(false);
        }
        highlight = new GameObject("Makas rotası").AddComponent<LineRenderer>();
        highlight.sharedMaterial = mats[0];
        highlight.widthMultiplier = .65f;
        highlight.positionCount = 102;
        highlight.enabled = false;
    }

    static void Beam(Transform parent, Vector3 position, Quaternion rotation, Vector3 size, Material mat)
    {
        var beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.GetComponent<Collider>().enabled = false;
        beam.transform.SetParent(parent, false);
        beam.transform.SetPositionAndRotation(position, rotation);
        beam.transform.localScale = size;
        beam.GetComponent<Renderer>().sharedMaterial = mat;
    }

    public void ShowRails(int mask)
    {
        for (int i = 0; i < 4; i++) pieces[i].SetActive((mask & (1 << i)) != 0);
    }

    Vector3 At(float s, int route) => route != 0 && s >= 1244 && s <= 1446
        ? paths[route].At((s - 1244) * 203.60534f / 202) : paths[0].At(s);

    void Follow(Node<int> first, float lead, int route)
    {
        for (var n = first; n != null; n = n.sonraki)
        {
            float s = n.onceki == null ? lead : positions[n.onceki.veri] - 18.75f;
            positions[n.veri] = s;
            var car = cars[n.veri];
            if (!car.gameObject.activeSelf) car.gameObject.SetActive(true);
            car.SetPositionAndRotation(At(s, route), Quaternion.LookRotation(At(s + 7, route) - At(s - 7, route)));
        }
    }

    public void Draw(Journey trip, bool platform)
    {
        var f = trip.State;
        float s = f.Position;
        int line = f.Route;
        Vector3 p = At(s, line);
        var q = Quaternion.LookRotation(At(s - 12, line) - At(s + 12, line));
        engine.SetPositionAndRotation(p + q * new Vector3(-2.03f, 1.54f, -10.94f), q);
        Follow(trip.Train.First, s - 25.31f, line);
        Follow(trip.Train.Detached, f.CutAt - 44.06f, line);
        if (f.Ambush && !attackers[0])
        {
            for (int i = 0; i < attackers.Length; i++)
            {
                var actor = bandits.Get();
                var target = At(f.CutAt - 30 - 4 * i, line);
                var offsetToTrack = q * Vector3.right * (i == 1 ? 7 : 5);
                if (offsetToTrack.x > 0) offsetToTrack = -offsetToTrack;
                actor.transform.SetPositionAndRotation(target + offsetToTrack, Quaternion.LookRotation(-offsetToTrack));
                actor.SetActive(true);
                attackers[i] = actor;
            }
        }
        if (!f.Ambush && attackers[0])
        {
            for (int i = 0; i < attackers.Length; i++)
            {
                attackers[i].SetActive(false);
                bandits.Release(attackers[i]);
                attackers[i] = null;
            }
        }
        if (storm != f.Storm)
        {
            storm = f.Storm;
            if (sun)
            {
                sun.color = storm ? new Color(1f, .75f, .49f) : daylight;
                sun.intensity = storm ? brightness * .62f : brightness;
            }
        }
        highlight.enabled = Map;
        if (Map && shown != line)
        {
            shown = line;
            for (int i = 0; i < 102; i++) highlight.SetPosition(i, At(1244 + 2 * i, line) + Vector3.up * .6f);
        }
        if (platform) return;
        if (Title)
        {
            camera.orthographic = false;
            camera.transform.position = new Vector3(-23, 7, -179);
            camera.transform.LookAt(new Vector3(-7, 3, -151));
            return;
        }
        camera.orthographic = true;
        camera.orthographicSize = Editor ? 31 : Map ? 65 : f.Split ? 23 : Zoom;
        var center = Editor ? paths[2].At(101) : Map ? At(1345, 0) : At(f.Split ? f.CutAt - 30 : s - 24, line);
        var offset = Editor || Map ? new Vector3(0, 100, -2) : new Vector3(-44, 46, -46);
        if (Editor) center.x -= 17;
        camera.transform.SetPositionAndRotation(center + offset, Quaternion.LookRotation(-offset));
    }
}
