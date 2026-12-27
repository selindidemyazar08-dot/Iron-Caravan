using System.Globalization;
using UnityEngine;
using Game.Simulation;

internal sealed partial class ValleyView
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
    const float NearSize = 19, FarSize = 48;
    float requestedSize = 31, normalSize = 31, shotWeight;
    Vector3 followPoint, lastPoint;
    Quaternion followAngle;
    bool tracking;
    Vector3 shotCenter;
    Quaternion shotAngle;
    float shotSize;
    public void Scroll(float delta)
    {
        if (Map || Editor || Title || delta == 0) return;
        requestedSize = Mathf.Clamp(requestedSize - Mathf.Clamp(delta,-1,1)*2, NearSize, FarSize);
    }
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
        BuildValley(mats);
        effects = new ValleyEffects(camera);
        highlight = new GameObject("Makas rotası").AddComponent<LineRenderer>();
        highlight.sharedMaterial = mats[0];
        highlight.widthMultiplier = .65f;
        highlight.positionCount = 391;
        highlight.enabled = false;
    }

    public void ShowRails(int mask)
    {
        for (int i = 0; i < 4; i++) pieces[i].SetActive((mask & (1 << i)) != 0);
    }

    Vector3 At(float s, int route)
    {
        float d = s - ValleyRoutes.Fork;
        if (route == 0 || d < 0) return paths[0].At(s);
        float len = ValleyRoutes.Length(route);
        return d <= len ? paths[route].At(d) : paths[0].At(ValleyRoutes.Merge + d - len);
    }

    readonly ValleyEffects effects;
    public void Dispose() { effects.Dispose(); ReleaseValley(); }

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

    float gap, lastDistance;
    public void Draw(Journey trip, bool platform, float renderedPosition = Journey.Start)
    {
        var f = trip.State;
        int line = f.Route;
        int phase = trip.AttackPhase;
        float cut = ValleyRoutes.Distance(f.CutAt,line);
        float s = ValleyRoutes.Distance(renderedPosition,line);
        gap = Mathf.MoveTowards(gap, f.Ambush ? 3 : 0, 14*Time.unscaledDeltaTime);
        s += gap;
        for (int i=0;i<cars.Length;i++)
            if ((f.LostMask & (1<<i)) != 0 && cars[i].gameObject.activeSelf)
                cars[i].gameObject.SetActive(false);
        Vector3 p = At(s, line);
        var q = Quaternion.LookRotation(At(s - 12, line) - At(s + 12, line));
        engine.SetPositionAndRotation(p + q * new Vector3(-2.03f, 1.54f, -10.94f), q);
        Follow(trip.Train.First, s - 25.31f, line);
        Follow(trip.Train.Detached, cut - 44.06f, line);
        bool raid = phase < 125;
        if (raid && !attackers[0])
        {
            for (int i = 0; i < attackers.Length; i++)
            {
                var actor = bandits.Get();
                effects.Bind(i, actor);
                actor.SetActive(true);
                attackers[i] = actor;
            }
        }
        if (!raid && attackers[0])
        {
            for (int i = 0; i < attackers.Length; i++)
            {
                attackers[i].SetActive(false);
                bandits.Release(attackers[i]);
                attackers[i] = null;
            }
        }
        float focus = (phase < 0 ? s : cut) - 34.68f;
        Vector3 link = At(focus,line);
        var forward = (At(focus+2,line)-At(focus-2,line)).normalized;
        var side = Vector3.Cross(Vector3.up,forward);
        if (raid)
        {
            float lead = phase < 0 ? -phase * Mathf.Max(f.Speed-5,0)*.02f : 0;
            effects.Raid(phase,At(focus+lead,line),side,forward);
        }
        effects.Weather(f.Storm,f.Tick,phase);
        if (storm != f.Storm)
        {
            storm = f.Storm;
            if (sun)
            {
                sun.color = storm ? new Color(1f, .75f, .49f) : daylight;
                sun.intensity = storm ? brightness * .62f : brightness;
            }
        }
        // Cull the other corridors only once the last wagon has cleared the switch.
        bool onBranch = f.Position > ValleyRoutes.Fork+115 && f.Position < ValleyRoutes.Merge-76;
        ShowCorridor(onBranch && !Map && !Editor ? line : -1);
        highlight.enabled = Map;
        if (Map && shown != line)
        {
            shown = line;
            for (int i = 0; i < 391; i++) highlight.SetPosition(i, At(1000 + ValleyRoutes.Length(line)*i/390, line) + Vector3.up * .6f);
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
        // Smooth the centreline over the entire consist, not just the engine heading.
        float rear = s - 25.31f - (trip.Train.Count-1)*18.75f;
        var target = (At(rear-8,line)+At(s+4,line))*.5f + Vector3.up*2;
        var tangent = (At(s+6,line)-At(rear-10,line)).normalized;
        var across = Vector3.Cross(Vector3.up,tangent);
        var aim = Quaternion.LookRotation(-across + tangent*.24f);
        float dt = Mathf.Min(Time.unscaledDeltaTime,.08f);
        bool reset = !tracking || (lastPoint-target).sqrMagnitude > 6400;
        float smooth = reset ? 1 : 1-Mathf.Exp(-8*dt);
        // Follow translation exactly. Smooth only composition changes and heading.
        if (!reset) followPoint += At(s,line)-At(lastDistance,line);
        followPoint = Vector3.Lerp(followPoint,target,smooth);
        lastDistance = s;
        followAngle = reset ? aim : Quaternion.Slerp(followAngle,aim,1-Mathf.Exp(-5*dt));
        lastPoint = target;
        tracking = true;
        normalSize = Mathf.Lerp(normalSize,requestedSize,smooth);
        float weight = raid ? Mathf.SmoothStep(0,1,Mathf.Min((phase+145)/55f,(125-phase)/65f)) : 0;
        shotWeight = reset ? weight : Mathf.MoveTowards(shotWeight,weight,dt*2);
        Vector3 center = followPoint;
        float zoom = normalSize;
        var angle = followAngle * Quaternion.Euler(44,0,0);
        if (shotWeight>0)
        {
            if (raid)
            {
                shotCenter = link + side*3 + forward*(phase<0 ? -phase*.21f : 0) + Vector3.up*2;
                shotAngle = Quaternion.LookRotation(-side+forward*.24f)*Quaternion.Euler(onBranch ? 41 : 33,0,0);
                shotSize = Mathf.Min(normalSize,10 + Mathf.Max(0,-phase)*.18f);
            }
            center = Vector3.Lerp(center,shotCenter,shotWeight);
            angle = Quaternion.Slerp(angle,shotAngle,shotWeight);
            zoom = Mathf.Lerp(normalSize,shotSize,shotWeight);
        }
        var offset = angle * Vector3.back * 119;
        if (Map || Editor)
        {
            center = Editor ? paths[2].At(390) : At(1000 + ValleyRoutes.Length(line)*.5f,line);
            zoom = Editor ? 30 : 64;
            center.x -= zoom * camera.aspect * (Editor ? .53f : .76f);
            offset = new Vector3(0,110,-2);
        }
        camera.orthographicSize = zoom;
        if (!Map && !Editor)
        {
            // Moving along the optical axis leaves orthographic magnification unchanged.
            var axis = offset.normalized;
            float distance = offset.magnitude;
            var terrain = Terrain.activeTerrain;
            while (distance < 210)
            {
                var eye = center + axis*distance;
                if (eye.y > terrain.SampleHeight(eye)+terrain.transform.position.y+16 &&
                    !Physics.CheckSphere(eye,2,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) break;
                distance += 8;
            }
            offset = axis*distance;
        }
        camera.transform.SetPositionAndRotation(center + offset, Quaternion.LookRotation(-offset));
    }
}
