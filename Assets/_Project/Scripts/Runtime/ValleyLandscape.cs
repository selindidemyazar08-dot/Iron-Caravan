using UnityEngine;
using Game.Simulation;
using System.Collections.Generic;

internal sealed partial class ValleyView
{
    TerrainData landscape;
    readonly List<Mesh> batches = new List<Mesh>();
    readonly List<CombineInstance> parts = new List<CombineInstance>();
    Mesh cube;
    readonly Renderer[][] railViews=new Renderer[3][];
    int visibleLine=-2;
    void ShowCorridor(int line)
    {
        if (visibleLine==line) return;
        visibleLine=line;
        for (int i=0;i<3;i++)
            foreach(var renderer in railViews[i]) renderer.forceRenderingOff=line>=0 && i!=line;
    }

    void ReleaseValley()
    {
        foreach (var mesh in batches) Object.Destroy(mesh);
        if (landscape) Object.Destroy(landscape);
    }

    void Box(Vector3 p, Quaternion q, float x, float y, float z)
    {
        parts.Add(new CombineInstance { mesh=cube, transform=Matrix4x4.TRS(p,q,new Vector3(x,y,z)) });
    }

    void Flush(Transform root, Material material)
    {
        if (parts.Count == 0) return;
        var mesh = new Mesh();
        mesh.CombineMeshes(parts.ToArray());
        batches.Add(mesh);
        parts.Clear();
        var obj = new GameObject(material.name);
        obj.transform.SetParent(root,false);
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    void BuildValley(Material[] mats)
    {
        GameObject.Find("08 Canyon junction").SetActive(false);
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube = block.GetComponent<MeshFilter>().sharedMesh;
        Object.Destroy(block);
        var root = new GameObject("Mountain crossings").transform;
        var main=new List<Renderer>();
        foreach(string prefix in new[]{"Rail_","Ballast_","Sleepers_"})
            for (int d=960;d<=1600;d+=160)
            {
                var section=GameObject.Find(prefix+d.ToString("0000"));
                if(section) main.AddRange(section.GetComponentsInChildren<Renderer>());
            }
        railViews[0]=main.ToArray();
        var pass=new GameObject("Pass rail").transform;
        pass.SetParent(root);
        var canyon=new GameObject("Canyon rail").transform;
        canyon.SetParent(root);
        for (int i=0;i<4;i++)
        {
            pieces[i]=new GameObject("Kanyon "+(i+1));
            pieces[i].transform.SetParent(canyon);
            Track(2,370+i*10,380+i*10,pieces[i].transform,mats,true);
        }
        for (int line=1;line<=2;line++)
            for (int start=0;start<ValleyRoutes.Length(line);start+=100)
                Track(line,start,Mathf.Min(start+100,ValleyRoutes.Length(line)),line==1?pass:canyon,mats,false);
        railViews[1]=pass.GetComponentsInChildren<Renderer>(true);
        railViews[2]=canyon.GetComponentsInChildren<Renderer>(true);
        Sculpt();
    }

    void Track(int line,float start,float end,Transform root,Material[] mats,bool insert)
    {
        for (int type=0;type<3;type++)
        {
            for (float d=start;d<end;d+=2)
            {
                bool gap=line==2 && d>=370 && d<410;
                bool bridge=line==2 && d>=316 && d<464;
                if (type==2 ? insert : gap!=insert) continue;
                var a=paths[line].At(d);
                var b=paths[line].At(Mathf.Min(end,d+2));
                var mid=(a+b)*.5f;
                // At the common switch, stagger coplanar surfaces by millimetres.
                if (d<55 || d>ValleyRoutes.Length(line)-55) mid.y -= .006f*line;
                var q=Quaternion.LookRotation(b-a);
                float length=(b-a).magnitude+.055f;
                if (type==0)
                {
                    for(int k=-1;k<=1;k+=2)
                        Box(mid+q*new Vector3(k*1.49f,-.07f,0),q,.16f,.14f,length);
                }
                else if(type==1)
                {
                    Box(mid+Vector3.down*.24f,q,4.5f,.2f,.38f);
                    if(bridge) Box(mid+Vector3.down*.47f,q,5.3f,.24f,length);
                }
                else if(!bridge) Box(mid+Vector3.down*.8f,q,5.4f,.92f,length);
                else for(int k=-1;k<=1;k+=2)
                {
                    var edge=mid+q*new Vector3(k*2.3f,-1,0);
                    Box(edge,q,.52f,1,length);
                    Box(edge+Vector3.down*5,q,.45f,.5f,length);
                    Box(edge+Vector3.down*2.5f,q*Quaternion.Euler((d%4==0?1:-1)*23,0,0),.33f,5.5f,.35f);
                    if(d%20==0) Box(edge+Vector3.down*23,q,1.6f,46,1.6f);
                }
            }
            Flush(root,mats[type]);
        }
    }

    // A local distance field keeps all three rail beds level, including the switches.
    const int W=800,H=800,X=-250,Z=-1500;
    void Sculpt()
    {
        var terrain=Terrain.activeTerrain;
        landscape=Object.Instantiate(terrain.terrainData);
        var origin=terrain.transform.position;
        int ox=X-(int)origin.x, oz=Z-(int)origin.z;
        var heights=landscape.GetHeights(ox,oz,W,H);
        var dist=new float[W*H];
        var along=new float[W*H];
        var fromMain=new float[W*H];
        var station=new float[W*H];
        // Reserve a sloping sightline on the camera side. Far-side cliffs stay tall.
        var front=new float[W*H];
        System.Array.Fill(front,10000f);
        var route=new byte[W*H];
        System.Array.Fill(dist,10000f);
        for(byte line=0;line<3;line++)
        {
            if(line==1) { System.Array.Copy(dist,fromMain,dist.Length); System.Array.Copy(along,station,dist.Length); }
            for(int d=line==0?800:0;d<=(line==0?1900:ValleyRoutes.Length(line));d+=3)
            {
                var p=paths[line].At(d);
                var rightOfTrack=Vector3.Cross(Vector3.up,(paths[line].At(d+4)-paths[line].At(d-4)).normalized);
                float cx=p.x-X,cz=p.z-Z;
                int right=Mathf.Min(W,(int)cx+100),top=Mathf.Min(H,(int)cz+100);
                for(int j=Mathf.Max(0,(int)cz-100);j<top;j++)
                for(int i=Mathf.Max(0,(int)cx-100);i<right;i++)
                {
                    int n=j*W+i;
                    float r=(i-cx)*(i-cx)+(j-cz)*(j-cz);
                    if(r<front[n] && (i-cx)*rightOfTrack.x+(j-cz)*rightOfTrack.z>0) front[n]=r;
                    if(r>=dist[n])continue;
                    dist[n]=r; along[n]=d; route[n]=line;
                }
            }
        }
        for(int j=0;j<H;j++)
        for(int i=0;i<W;i++)
        {
            int n=j*W+i;
            float r=Mathf.Sqrt(dist[n]);
            if(r>=99)continue;
            float d=along[n];
            int line=route[n];
            float edge=line==0?Mathf.Min(d-956,1744-d):Mathf.Min(d,ValleyRoutes.Length(line)-d);
            float weight=Mathf.SmoothStep(0,1,edge/40)*Mathf.SmoothStep(0,1,(99-r)/25);
            float noise=Mathf.PerlinNoise(i*.033f,j*.033f)+.35f*Mathf.PerlinNoise(i*.14f,j*.14f);
            float meadow=1-Mathf.SmoothStep(0,1,(Mathf.Sqrt(fromMain[n])-r)/24);
            float broad=Mathf.SmoothStep(0,1,(Mathf.Min(station[n]-1110,1590-station[n]))/145);
            float width=Mathf.Lerp(30,60,meadow*broad);
            float rise=Mathf.SmoothStep(0,1,(r-(6+8*meadow*broad))/width);
            float y=-.48f+rise*(23+noise*41);
            if(line==2 && d>290 && d<490)
            {
                // Open the ravine across the trestle.
                float throat=Mathf.SmoothStep(0,1,(100-Mathf.Abs(d-390))/32);
                y-=rise*throat*31;
            }
            if(line==2) y-=34*Mathf.SmoothStep(0,1,(74-Mathf.Abs(d-390))/20);
            heights[j,i]=Mathf.Lerp(heights[j,i],(y-origin.y)/landscape.size.y,weight);
            float reach=Mathf.Sqrt(front[n]);
            float roof=reach*(.48f+.15f*noise);
            float fade=Mathf.SmoothStep(0,1,(99-reach)/20);
            heights[j,i]=Mathf.Lerp(heights[j,i],Mathf.Min(heights[j,i],(roof-origin.y)/landscape.size.y),fade);
        }
        // Blend the sampled gorge walls without smoothing across the rail bed.
        var scratch = new float[H,W];
        for (int pass=0;pass<4;pass++)
        {
            System.Array.Copy(heights,scratch,heights.Length);
            for (int j=2;j<H-2;j++)
            for (int i=2;i<W-2;i++)
            {
                int n=j*W+i;
                if (dist[n]>9604 || (dist[n]<25 && route[n]!=2)) continue;
                if (dist[n]<25 && Mathf.Abs(along[n]-390)>70) continue;
                scratch[j,i]=(heights[j,i]*4+heights[j-2,i]+heights[j+2,i]+heights[j,i-2]+heights[j,i+2]
                    +heights[j-1,i]+heights[j+1,i]+heights[j,i-1]+heights[j,i+1])/12;
            }
            (heights,scratch)=(scratch,heights);
        }
        landscape.SetHeights(ox,oz,heights);
        int Index(Vector3 p)
        {
            int i=Mathf.RoundToInt(p.x)-X,j=Mathf.RoundToInt(p.z)-Z;
            return i<0||j<0||i>=W||j>=H?-1:j*W+i;
        }
        var trees=new List<TreeInstance>();
        foreach(var tree in landscape.treeInstances)
        {
            int n=Index(origin+Vector3.Scale(tree.position,landscape.size));
            if(n<0 || dist[n]>8100 || (route[n]==0 && dist[n]>121 && front[n]>1300)) trees.Add(tree);
        }
        var rng=new System.Random(945);
        var rocks=GameObject.Find("06 Rock formations").transform;
        Transform sample=null;
        foreach(Transform rock in rocks)
        {
            if(!sample && rock.GetComponent<MeshFilter>()) sample=rock;
            int n=Index(rock.position);
            if(n>=0 && dist[n]<9801 && (route[n]!=0 || along[n]>956 && along[n]<1744)) rock.gameObject.SetActive(false);
        }
        var cliffs=new GameObject("Pass and canyon crags").transform;
        for(int k=0;k<10500;k++)
        {
            int i=rng.Next(W),j=rng.Next(H),n=j*W+i;
            float r=Mathf.Sqrt(dist[n]);
            if(r<13 || r>65 || front[n]<1350)continue;
            var point=new Vector3(i+X,heights[j,i]*landscape.size.y+origin.y,j+Z);
            if(route[n]==0 && along[n]>1000 && along[n]<1700)
            {
                float size=.8f+.65f*(float)rng.NextDouble();
                trees.Add(new TreeInstance{position=new Vector3((point.x-origin.x)/landscape.size.x,0,(point.z-origin.z)/landscape.size.z),
                    widthScale=size,heightScale=size,rotation=rng.Next(6),prototypeIndex=rng.Next(3),color=Color.white,lightmapColor=Color.white});
            }
            else if(route[n]!=0 && sample && r<31 && k%3==0)
            {
                if (front[n]<3700) continue;
                if (route[n]==2 && Mathf.Abs(along[n]-390)<68 && r<21) continue;
                var obj=Object.Instantiate(sample,point,Quaternion.Euler(0,rng.Next(360),0),cliffs);
                obj.gameObject.SetActive(true);
                var bounds=obj.GetComponent<MeshFilter>().sharedMesh.bounds;
                obj.localScale=new Vector3(10/bounds.size.x,(route[n]==2?32:17)/bounds.size.y,10/bounds.size.z);
                obj.position+=point-obj.TransformPoint(bounds.center);
            }
        }
        landscape.SetTreeInstances(trees.ToArray(),true);
        terrain.terrainData=landscape;
        terrain.GetComponent<TerrainCollider>().terrainData=landscape;
        terrain.Flush();
    }
}
