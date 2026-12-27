using UnityEngine;

internal sealed class ValleyEffects
{
    readonly Transform[,] joints=new Transform[3,4];
    readonly Quaternion[,] rest=new Quaternion[3,4];
    readonly Transform[] actors=new Transform[3];
    readonly AudioSource wind, impact;
    readonly ParticleSystem dust, sparks;
    readonly Material sand, fire;
    readonly bool fog=RenderSettings.fog;
    readonly Color hue=RenderSettings.fogColor;
    readonly float density=RenderSettings.fogDensity;
    readonly FogMode mode=RenderSettings.fogMode;
    int previous=int.MaxValue;
    bool blowing;

    public ValleyEffects(Camera camera)
    {
        if (!Object.FindAnyObjectByType<AudioListener>()) camera.gameObject.AddComponent<AudioListener>();
        wind=Sound(camera,true);
        impact=Sound(camera,false);
        dust=Emitter(camera.transform,true,out sand);
        sparks=Emitter(null,false,out fire);
    }

    static AudioSource Sound(Camera camera,bool loop)
    {
        var source=camera.gameObject.AddComponent<AudioSource>();
        source.loop=loop;
        source.playOnAwake=false;
        int count=loop?88200:22050;
        var clip=AudioClip.Create(loop?"Salt wind":"Coupling fracture",count,1,22050,false);
        var data=new float[count];
        var random=new System.Random(46);
        float low=0;
        for(int i=0;i<count;i++)
        {
            float t=i/22050f;
            float noise=(float)random.NextDouble()*2-1;
            low+=.08f*(noise-low);
            data[i]=loop?low*(.46f+.18f*Mathf.Sin(t*6.283f)) :
                .6f*noise*Mathf.Exp(-27*t)+(.22f*Mathf.Sin(3700*t)+.16f*Mathf.Sin(8310*t))*Mathf.Exp(-6*t);
        }
        clip.SetData(data,0);
        source.clip=clip;
        return source;
    }

    static ParticleSystem Emitter(Transform parent,bool storm,out Material material)
    {
        var go=new GameObject(storm?"Windblown salt":"Broken coupling");
        if(parent)go.transform.SetParent(parent,false);
        var ps=go.AddComponent<ParticleSystem>();
        ps.Stop();
        var main=ps.main;
        main.playOnAwake=false;
        main.simulationSpace=ParticleSystemSimulationSpace.Local;
        main.loop=storm;
        main.startSpeed=storm?0:12;
        main.startLifetime=storm?2.4f:.8f;
        main.startSize=.105f;
        var fade=ps.colorOverLifetime;
        fade.enabled=true;
        var gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
            new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.9f,.35f),new GradientAlphaKey(0,1)});
        fade.color=gradient;
        main.gravityModifier=storm?0:1.8f;
        main.maxParticles=storm?850:80;
        main.startColor=storm?new Color(1,.83f,.6f,.55f):new Color(1,.36f,.04f);
        var emission=ps.emission;
        emission.rateOverTime=storm?340:0;
        var shape=ps.shape;
        shape.shapeType=storm?ParticleSystemShapeType.Box:ParticleSystemShapeType.Sphere;
        shape.scale=storm?new Vector3(165,92,24):Vector3.one;
        var velocity=ps.velocityOverLifetime;
        velocity.enabled=storm;
        if(storm)
        {
            velocity.x=34;
            velocity.y=-6;
            go.transform.localPosition=new Vector3(-40,6,32);
        }
        var renderer=go.GetComponent<ParticleSystemRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (!shader) shader = Shader.Find("Sprites/Default");
        if (!shader) shader = Shader.Find("UI/Default");
        material=new Material(shader);
        material.SetFloat("_Surface",1);
        material.SetInt("_SrcBlend",5);
        material.SetInt("_DstBlend",10);
        material.SetInt("_ZWrite",0);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue=3000;
        renderer.sharedMaterial=material;
        renderer.renderMode=ParticleSystemRenderMode.Stretch;
        renderer.velocityScale=storm?.035f:.047f;
        return ps;
    }

    public void Weather(bool storm,int tick,int phase)
    {
        if(storm!=blowing)
        {
            blowing=storm;
            if(storm)
            {
                RenderSettings.fog=true;
                RenderSettings.fogMode=FogMode.ExponentialSquared;
                RenderSettings.fogColor=new Color(.66f,.53f,.39f);
                wind.Play();
                dust.Play();
                dust.Simulate(2,true,true,false);
                dust.Play();
            }
            else
            {
                Restore();
                wind.Stop();
                dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
        if(storm) RenderSettings.fogDensity=.0043f+.0007f*Mathf.Sin(tick*.064f);
        if(phase>=0 && phase<25 && (previous<0 || previous==int.MaxValue))
        {
            impact.Play();
            sparks.Emit(45);
            sparks.Simulate(.14f,true,false,false);
            sparks.Play();
        }
        if(phase<0 || phase>=125)
        {
            if(previous>=0 && previous<125) { sparks.Clear(); impact.Stop(); }
        }
        previous=phase;
    }

    public void Bind(int index,GameObject actor)
    {
        if(actors[index]==actor.transform)return;
        actors[index]=actor.transform;
        string[] bones={"LeftUpLeg","RightUpLeg","LeftArm","RightArm"};
        foreach(var node in actor.GetComponentsInChildren<Transform>(true))
            for(int j=0;j<4;j++) if(node.name.EndsWith(bones[j]))
            {
                joints[index,j]=node;
                rest[index,j]=node.localRotation;
            }
    }

    public void Raid(int phase,Vector3 link,Vector3 side,Vector3 forward)
    {
        sparks.transform.position=link+Vector3.up*1.6f;
        for(int i=0;i<3;i++)
        {
            float run=phase<0?Mathf.Clamp01(-phase/145f):Mathf.SmoothStep(0,1,(phase-15)/110f);
            float stride=Mathf.Sin(phase*.32f+i*2);
            Vector3 p=link+side*(2.7f+run*(13+i*2))+forward*((i-1)*(4+run*8));
            var terrain=Terrain.activeTerrain;
            p.y=terrain.SampleHeight(p)+terrain.transform.position.y+.14f*Mathf.Abs(stride);
            if(p.y < -2) { p=link+side*2.38f+forward*((i-1)*4+run*16); p.y=-.32f; }
            actors[i].SetPositionAndRotation(p,Quaternion.LookRotation((phase>15?side:-side)+forward*(phase<0?1.5f:.1f)));
            for(int j=0;j<4;j++) if(joints[i,j])
                joints[i,j].localRotation=rest[i,j]*Quaternion.Euler(stride*(j==0||j==3?36:-36),0,0);
        }
    }

    void Restore()
    {
        RenderSettings.fog=fog;
        RenderSettings.fogColor=hue;
        RenderSettings.fogMode=mode;
        RenderSettings.fogDensity=density;
    }
    public void Dispose()
    {
        if(blowing) Restore();
        if(wind)Object.Destroy(wind.clip);
        if(impact)Object.Destroy(impact.clip);
        Object.Destroy(sand);
        Object.Destroy(fire);
    }
}
