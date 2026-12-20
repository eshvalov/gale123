using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public class Race : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){new GameObject("Dusk Run").AddComponent<Race>();}
 const int N=6, Seg=360;
 const float L=960;
 Transform[] cars=new Transform[N];
 float[] s=new float[N], lane=new float[N], speed=new float[N];
 Camera cam;
 float clock, fuel, steer, record;
 int rank;
 bool waiting=true, done, boost;
 Material paint;
 AudioSource engine;
 Dictionary<Color,Material> colors=new Dictionary<Color,Material>();
 Vector3 Point(float d){
  float a=d*2*PI/L, r=148+18*Sin(3*a)+9*Cos(5*a);
  return new Vector3(r*Cos(a),0,r*Sin(a));
 }
 Quaternion Dir(float d)=>Quaternion.LookRotation(Point(d+1)-Point(d-1));
 Vector3 Pos(float d,float x)=>Point(d)+Dir(d)*Vector3.right*x;
 Transform Box(Transform root,Vector3 p,Vector3 size,Color c,float yaw=0){
  var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
  Destroy(obj.GetComponent<Collider>());
  Transform t=obj.transform;
  t.SetParent(root,false); t.localPosition=p; t.localScale=size;
  t.localRotation=Quaternion.Euler(0,yaw,0);
  if(!colors.TryGetValue(c,out var m)){
   m=new Material(paint); m.color=c; m.enableInstancing=true; colors[c]=m;
  }
  var rend=obj.GetComponent<Renderer>();rend.sharedMaterial=m;
  rend.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  return t;
 }
 void Start(){
  Application.targetFrameRate=60;
  Screen.orientation=ScreenOrientation.LandscapeLeft;
  paint=new Material(Resources.Load<Shader>("Road"));
  cam=new GameObject("Chase").AddComponent<Camera>();
  cam.gameObject.AddComponent<AudioListener>();
  cam.clearFlags=CameraClearFlags.SolidColor;
  cam.backgroundColor=new Color(.97f,.46f,.43f);cam.farClipPlane=240;
  RenderSettings.fog=true; RenderSettings.fogColor=cam.backgroundColor;
  RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=48;RenderSettings.fogEndDistance=202;
  Color dark=new Color(.12f,.1f,.2f), pink=new Color(1,.15f,.44f), ice=new Color(.2f,1,1);
  Box(transform,new Vector3(0,-.8f,0),new Vector3(800,1,800),new Color(.23f,.16f,.32f));
  Random.InitState(77);
  for(int j=0;j<Seg;j++){
   float step=L/Seg,d=j*step;
   var t=new GameObject("Road").transform;t.SetParent(transform);
   t.position=Point(d);t.rotation=Dir(d);
   float len=Vector3.Distance(Point(d-step/2),Point(d+step/2))+.9f;
   Box(t,new Vector3(0,-.12f,0),new Vector3(16,.24f,len),dark);
   foreach(int k in new[]{-1,1}){
    Box(t,new Vector3(7.7f*k,.05f,0),new Vector3(.65f,.1f,len),j%4<2?pink:ice);
    if(j%3==0)Box(t,new Vector3(2.6f*k,.015f,0),new Vector3(.12f,.02f,2),Color.white);
    if(j%5==0){
     float h=Random.Range(6f,45f);
     var b=Box(t,new Vector3(k*Random.Range(32f,64f),h/2-1,0),new Vector3(11,h,12),new Color(.29f,.19f,.42f));
     Box(b,new Vector3(0,.42f,0),new Vector3(1.02f,.025f,1.02f),k>0?pink:ice);
     Box(t,new Vector3(9*k,1.4f,0),new Vector3(.2f,3,.2f),ice);
    }
   }
  }
  for(int j=0;j<16;j++)Box(transform,Pos(0,j-7.5f)+Vector3.up*.03f,new Vector3(1,.04f,1),j%2==0?Color.white:Color.black,Dir(0).eulerAngles.y);
  Color[] skins={ice,pink,Color.yellow,Color.white,Color.green,new Color(1,.4f,.1f)};
  for(int i=0;i<N;i++){
   var t=cars[i]=new GameObject("GT "+i).transform;
   Box(t,new Vector3(0,.57f,0),new Vector3(2,.68f,4),skins[i]);
   Box(t,new Vector3(0,1.04f,-.2f),new Vector3(1.65f,.55f,2.1f),dark);
   Box(t,new Vector3(0,1.34f,-.24f),new Vector3(1.6f,.09f,1.65f),skins[i]);
   Box(t,new Vector3(0,1.13f,-1.85f),new Vector3(2.2f,.11f,.36f),Color.black);
   Box(t,new Vector3(0,.93f,-1.85f),new Vector3(.24f,.4f,.12f),Color.black);
   foreach(int k in new[]{-1,1}){
    Box(t,new Vector3(k*.65f,.7f,-2),new Vector3(.61f,.16f,.07f),Color.red);
    foreach(int q in new[]{-1,1})Box(t,new Vector3(k*.98f,.38f,q*1.25f),new Vector3(.28f,.72f,.81f),Color.black);
   }
  }
  engine=gameObject.AddComponent<AudioSource>();
  var clip=AudioClip.Create("motor",22050,1,22050,false);
  float[] samples=new float[22050];
  for(int i=0;i<samples.Length;i++){float a=i*2*PI*60/22050;samples[i]=.07f*Sin(a)+.03f*Sin(2*a)+.02f*Sin(5*a);}
  clip.SetData(samples,0);engine.clip=clip;engine.loop=true;
  record=PlayerPrefs.GetFloat("best",0);
  ResetRace();
 }
 void ResetRace(){
  clock=-3;fuel=1;done=false;steer=0;rank=N;
  for(int i=0;i<N;i++){s[i]=-17+6*(i/2);lane[i]=i%2==0?-2.8f:2.8f;speed[i]=0;}
  DrawCars();
 }
 void DrawCars(){
  for(int i=0;i<N;i++)cars[i].SetPositionAndRotation(Pos(s[i],lane[i]),Dir(s[i])*Quaternion.Euler(0,i==0?steer*9:0,0));
  var rot=Dir(s[0]);
  cam.transform.position=cars[0].position+rot*new Vector3(0,4.3f,-8);
  cam.transform.LookAt(Pos(s[0]+12,lane[0]*.7f)+Vector3.up*.5f);
  cam.fieldOfView=60+speed[0]*.24f;
 }
 void Update(){
  if(waiting||done)return;
  float dt=Min(.05f,Time.deltaTime);clock+=dt;
  if(clock<0)return;
  bool brake=Input.GetKey(KeyCode.DownArrow);
  boost=Input.GetKey(KeyCode.Space);
  float turn=(Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0);
  for(int j=0;j<Input.touchCount;j++){
   Vector2 p=Input.GetTouch(j).position;
   if(p.y>Screen.height*.42f)continue;
   float x=p.x/Screen.width;
   if(x<.4f)turn=x<.2f?-1:1;
   else if(x>.8f)boost=true;else if(x>.6f)brake=true;
  }
  boost=boost&&fuel>0&&!brake;
  fuel=Clamp01(fuel+dt*(boost?-.33f:.048f));
  steer=MoveTowards(steer,turn,dt*6);
  rank=1;
  for(int i=0;i<N;i++){
   float curve=SignedAngleAt(s[i]);
   float target=44-Abs(curve)*.48f;
   if(i==0){
    lane[i]+=dt*(steer*10-curve*.22f*Pow(speed[i]/40,2));
    target=brake?10:boost?59:45;
   }else{
    target+=i*.6f-2+Clamp((s[0]-s[i])*.04f,-3,3);
    float aim=4*Sin(clock*.62f+i*4);
    for(int k=0;k<N;k++)if(k!=i&&s[k]>s[i]&&s[k]-s[i]<12&&Abs(lane[k]-lane[i])<2.4f)aim=lane[k]>0?-4:4;
    lane[i]=MoveTowards(lane[i],aim,dt*4);
   }
   if(Abs(lane[i])>6.5f)target=19;
   lane[i]=Clamp(lane[i],-7,7);
   speed[i]=MoveTowards(speed[i],target,dt*(target<speed[i]?25:boost&&i==0?18:10));
   s[i]+=dt*speed[i];
  }
  for(int i=0;i<N;i++)for(int j=i+1;j<N;j++){
   if(Abs(s[i]-s[j])>=4||Abs(lane[i]-lane[j])>=2.1f)continue;
   int rear=s[i]<s[j]?i:j,front=rear==i?j:i;
   speed[rear]=Min(speed[rear],speed[front]*.94f);
   s[rear]=s[front]-4;
  }
  for(int j=1;j<N;j++)if(s[j]>s[0])rank++;
  DrawCars();engine.pitch=.65f+speed[0]*.044f;
  if(s[0]>=3*L){
   done=true;engine.Stop();
   if(record==0||clock<record){record=clock;PlayerPrefs.SetFloat("best",clock);PlayerPrefs.Save();}
  }
 }
 float SignedAngleAt(float d)=>Vector3.SignedAngle(Dir(d)*Vector3.forward,Dir(d+15)*Vector3.forward,Vector3.up);
 void OnGUI(){
  float w=Screen.width,h=Screen.height;
  GUI.skin.button.fontSize=GUI.skin.box.fontSize=(int)(h*.052f);
  if(waiting||done){
   GUI.Box(new Rect(.24f*w,.2f*h,.52f*w,.32f*h),done?$"FINISH    {rank}/6\n{clock:F2} s    BEST {record:F2} s":"DUSK  RUN\n3 LAPS     /     6 CARS");
   if(GUI.Button(new Rect(.36f*w,.58f*h,.28f*w,.15f*h),done?"RETRY":"START")){
    waiting=false;ResetRace();engine.Play();
   }
   return;
  }
  GUI.Box(new Rect(.05f*w,.04f*h,.9f*w,.11f*h),$"P{rank}/6     LAP {Clamp(1+FloorToInt(s[0]/L),1,3)}/3     {speed[0]*3.6f:F0} km/h     {Max(0,clock):F1} s");
  if(clock<0)GUI.Box(new Rect(.45f*w,.27f*h,.1f*w,.14f*h),CeilToInt(-clock).ToString());
  for(int i=0;i<5;i++)if(i!=2)GUI.Box(new Rect((i*.2f+.015f)*w,.72f*h,.17f*w,.21f*h),i==0?"<":i==1?">":i==3?"BRAKE":$"N2O\n{fuel*100:F0}%");
 }
}
