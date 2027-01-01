using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BloodOath
{
    // Original 3D art made from editable meshes. The play plane is X/Z.
    public sealed class ArenaArt
    {
        public static readonly Color Gold=new Color(1,.72f,.35f), Cyan=new Color(.25f,.88f,1), Crimson=new Color(1,.22f,.29f), Violet=new Color(.73f,.39f,1), Green=new Color(.34f,.95f,.69f);
        readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
        readonly Transform root;
        public ArenaArt(Transform parent){root=parent;}
        public static Vector3 At(Vector2 p,float height=.65f)=>new Vector3(p.x,height,p.y);
        public Material Mat(Color tint,bool luminous=false)
        {
            string key=ColorUtility.ToHtmlStringRGBA(tint)+(luminous?"L":"M");
            if(materials.TryGetValue(key,out Material m))return m;
            Shader shader=Shader.Find(luminous?"Unlit/Color":"Standard");
            if(shader==null)shader=Shader.Find("Sprites/Default");
            var template=Resources.Load<Material>(luminous?"Materials/UnlitTemplate":"Materials/StandardTemplate");
            m=template!=null?new Material(template):new Material(shader);m.color=tint;m.name="Oath / "+key;
            if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",.42f);
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.55f);
            materials[key]=m;return m;
        }
        public GameObject Primitive(PrimitiveType type,string name,Transform parent,Vector3 local,Vector3 scale,Color color,bool lit=true)
        {
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=local;o.transform.localScale=scale;
            Object.Destroy(o.GetComponent<Collider>());o.GetComponent<Renderer>().sharedMaterial=Mat(color,!lit);return o;
        }
        GameObject Model(string name,Transform parent,Mesh mesh,Vector3 local,Vector3 scale,Color tint)
        {
            GameObject o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=local;o.transform.localScale=scale;
            o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=Mat(tint);return o;
        }
        Mesh Prism(string name,Vector2[] profile,float halfHeight)
        {
            if(meshes.TryGetValue(name,out var m))return m;
            // Explicit fan top/bottom and separate side faces; recalculated normals are flat per face.
            var v=new List<Vector3>();var t=new List<int>();
            void Tri(Vector3 a,Vector3 b,Vector3 c){int i=v.Count;v.Add(a);v.Add(b);v.Add(c);t.Add(i);t.Add(i+1);t.Add(i+2);}
            Vector3 V(int i,float y)=>new Vector3(profile[i].x,y,profile[i].y);
            for(int i=1;i<profile.Length-1;i++){Tri(V(0,halfHeight),V(i+1,halfHeight),V(i,halfHeight));Tri(V(0,-halfHeight),V(i,-halfHeight),V(i+1,-halfHeight));}
            for(int i=0;i<profile.Length;i++){int j=(i+1)%profile.Length;Tri(V(i,-halfHeight),V(j,halfHeight),V(j,-halfHeight));Tri(V(i,-halfHeight),V(i,halfHeight),V(j,halfHeight));}
            m=new Mesh{name=name};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();meshes[name]=m;return m;
        }
        public GameObject Ship(string name,Color accent,bool hostile,int type=0)
        {
            var o=new GameObject(name);o.transform.SetParent(root,false);
            var steel=hostile?new Color(.19f,.13f,.19f):new Color(.12f,.22f,.30f);
            // Original asymmetric-faceted hull vocabulary: arrowhead, raised central cockpit and separated engine nacelles.
            if(!hostile){
                Model("Arrowhead hull",o.transform,Prism("Arrow",new[]{new Vector2(0,1.05f),new Vector2(-.47f,.25f),new Vector2(-.3f,-.72f),new Vector2(.3f,-.72f),new Vector2(.47f,.25f)},.15f),Vector3.zero,Vector3.one,steel);
                for(int i=-1;i<=1;i+=2){
                    var wing=Model("Offset foil",o.transform,Prism("Foil",new[]{new Vector2(0,.46f),new Vector2(-.92f,-.25f),new Vector2(-.68f,-.82f),new Vector2(0,-.43f)},.085f),new Vector3(i*.26f,0,-.1f),new Vector3(-i,1,1),steel);
                    if(i==1)wing.transform.localRotation=Quaternion.identity;
                    Primitive(PrimitiveType.Cube,"Engine nacelle",o.transform,new Vector3(i*.55f,.04f,-.52f),new Vector3(.18f,.19f,.65f),steel);
                    Primitive(PrimitiveType.Cube,"Engine light",o.transform,new Vector3(i*.55f,.04f,-.88f),new Vector3(.19f,.15f,.12f),accent,false);
                    Primitive(PrimitiveType.Cube,"Foil marker",o.transform,new Vector3(i*.48f,.15f,-.25f),new Vector3(.12f,.06f,.55f),accent,false);
                }
                Primitive(PrimitiveType.Sphere,"Canopy",o.transform,new Vector3(0,.18f,.25f),new Vector3(.26f,.17f,.57f),accent,false);
            }else{
                Model("Hostile spine",o.transform,Prism("Dart",new[]{new Vector2(0,.88f),new Vector2(-.38f,-.23f),new Vector2(-.22f,-.72f),new Vector2(.22f,-.72f),new Vector2(.38f,-.23f)},.12f),Vector3.zero,Vector3.one,steel);
                for(int i=-1;i<=1;i+=2){
                    Primitive(PrimitiveType.Cube,"Armor bar",o.transform,new Vector3(i*.48f,0,-.05f),new Vector3(.23f,.35f,type==2?1.32f:.92f),steel);
                    Primitive(PrimitiveType.Cube,"Red IFF",o.transform,new Vector3(i*.48f,.2f,-.05f),new Vector3(.13f,.03f,.65f),accent,false);
                }
                Primitive(PrimitiveType.Sphere,"Optic",o.transform,new Vector3(0,.18f,.32f),new Vector3(.25f,.15f,.26f),accent,false);
                o.transform.localScale=Vector3.one*(type==2?1.15f:.8f);
            }
            return o;
        }
        public LineRenderer Ring(string name,Transform parent,Vector3 local,float r,Color color,float width=.025f,int segments=64)
        {
            var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=local;
            var line=o.AddComponent<LineRenderer>();line.sharedMaterial=Mat(color,true);line.useWorldSpace=false;line.loop=true;line.positionCount=segments;line.widthMultiplier=width;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;
            for(int i=0;i<segments;i++){float a=i*Mathf.PI*2/segments;line.SetPosition(i,new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r));}return line;
        }
        public GameObject Glyph(string name,ObjectiveKind kind,Color color,Transform parent)
        {
            var o=new GameObject(name);o.transform.SetParent(parent,false);
            if(kind==ObjectiveKind.CloakGate||kind==ObjectiveKind.Extraction){Ring("Outer gate",o.transform,Vector3.zero,.85f,color,.09f);Ring("Inner gate",o.transform,new Vector3(0,.05f,0),.53f,color,.03f,12);}
            else if(kind==ObjectiveKind.Node){Primitive(PrimitiveType.Cube,"Diamond guardian",o.transform,Vector3.zero,new Vector3(.77f,.5f,.77f),color).transform.localRotation=Quaternion.Euler(0,45,45);Ring("Shield outline",o.transform,Vector3.zero,.91f,color,.045f,6);}
            else if(kind==ObjectiveKind.Rescue){Primitive(PrimitiveType.Capsule,"Rescue chamber",o.transform,Vector3.zero,new Vector3(.49f,.55f,.49f),color).transform.localRotation=Quaternion.Euler(90,0,0);Ring("Rescue signal",o.transform,Vector3.zero,.72f,color,.04f,12);}
            else {Primitive(PrimitiveType.Cube,"Crystal",o.transform,Vector3.zero,new Vector3(.56f,.42f,.56f),color).transform.localRotation=Quaternion.Euler(0,45,45);Ring("Marker",o.transform,Vector3.zero,.68f,color,.04f,8);}
            return o;
        }
        public GameObject Crown(Transform parent)
        {
            var o=new GameObject("Hollow Crown / original ring station");o.transform.SetParent(parent,false);var alloy=new Color(.13f,.20f,.28f);
            Primitive(PrimitiveType.Sphere,"Core",o.transform,new Vector3(0,.8f,0),new Vector3(2.35f,1.25f,2.35f),alloy);
            Primitive(PrimitiveType.Sphere,"Crystal core",o.transform,new Vector3(0,1.55f,0),new Vector3(.75f,.4f,.75f),Violet,false);
            for(int i=0;i<12;i++){
                float angle=i*30;var seg=new GameObject("Crown segment "+i);seg.transform.SetParent(o.transform,false);seg.transform.localRotation=Quaternion.Euler(0,angle,0);
                Primitive(PrimitiveType.Cube,"Segment",seg.transform,new Vector3(0,.45f,2.4f),new Vector3(1.1f,.62f,.77f),alloy);
                Primitive(PrimitiveType.Cube,"Radiant rim",seg.transform,new Vector3(0,.82f,2.62f),new Vector3(.8f,.045f,.16f),Gold,false);
            }
            Ring("Outer energy",o.transform,new Vector3(0,.14f,0),3.08f,Violet,.055f);Ring("Inner energy",o.transform,new Vector3(0,.2f,0),1.56f,Cyan,.035f);
            return o;
        }
        public void Background(Transform parent)
        {
            var p=Primitive(PrimitiveType.Cube,"Deep space",parent,new Vector3(0,-2,0),new Vector3(110,.1f,72),new Color(.012f,.018f,.04f),false);
            var r=new System.Random(1979);
            // One batched mesh for 360 stars (no per-star objects).
            var v=new List<Vector3>();var triangles=new List<int>();var colors=new List<Color>();
            for(int i=0;i<360;i++){
                float x=(float)(r.NextDouble()*80-40),z=(float)(r.NextDouble()*52-26),s=(float)(.015+r.NextDouble()*.055);
                Color c=Color.Lerp(new Color(.17f,.25f,.42f),new Color(.66f,.83f,.99f),(float)r.NextDouble());
                int j=v.Count;v.Add(new Vector3(x-s,-1.86f,z-s));v.Add(new Vector3(x-s,-1.86f,z+s));v.Add(new Vector3(x+s,-1.86f,z+s));v.Add(new Vector3(x+s,-1.86f,z-s)); for(int k=0;k<4;k++)colors.Add(c);
                triangles.Add(j);triangles.Add(j+1);triangles.Add(j+2);triangles.Add(j);triangles.Add(j+2);triangles.Add(j+3);
            }
            Mesh stars=new Mesh{name="Star field"};stars.SetVertices(v);stars.SetColors(colors);stars.SetTriangles(triangles,0);stars.RecalculateBounds();
            var starObject=new GameObject("Batched stars");starObject.transform.SetParent(parent,false);starObject.AddComponent<MeshFilter>().sharedMesh=stars;var mr=starObject.AddComponent<MeshRenderer>();
            Shader shader=Shader.Find("Sprites/Default");var starTemplate=Resources.Load<Material>("Materials/StarTemplate");mr.sharedMaterial=starTemplate!=null?starTemplate:new Material(shader){color=Color.white};
            for(int i=0;i<4;i++)Ring("Orbital trace",parent,new Vector3(-12,-1.65f,-3),4+i*3,new Color(.065f,.12f,.21f),.018f,96);
            for(int i=-15;i<=15;i+=3)Trace(parent,new Vector3(i,-1.5f,-9),new Vector3(i,-1.5f,9));
            for(int i=-9;i<=9;i+=3)Trace(parent,new Vector3(-15,-1.5f,i),new Vector3(15,-1.5f,i));
            var border=new GameObject("Flight envelope");border.transform.SetParent(parent,false);
            var l=border.AddComponent<LineRenderer>();l.sharedMaterial=Mat(new Color(.26f,.42f,.55f),true);l.useWorldSpace=false;l.loop=true;l.widthMultiplier=.035f;l.positionCount=4;
            l.SetPositions(new[]{new Vector3(-16,-.1f,-9.4f),new Vector3(-16,-.1f,9.4f),new Vector3(16,-.1f,9.4f),new Vector3(16,-.1f,-9.4f)});
        }
        void Trace(Transform parent,Vector3 a,Vector3 b){
            var o=new GameObject("Grid trace");o.transform.SetParent(parent,false);var l=o.AddComponent<LineRenderer>();l.sharedMaterial=Mat(new Color(.035f,.075f,.13f),true);l.useWorldSpace=false;l.widthMultiplier=.012f;l.positionCount=2;l.SetPosition(0,a);l.SetPosition(1,b);
        }
        public void Dispose(){foreach(var m in materials.Values)Object.Destroy(m);foreach(var m in meshes.Values)Object.Destroy(m);materials.Clear();meshes.Clear();}
    }
}
