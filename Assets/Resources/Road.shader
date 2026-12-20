Shader "Dusk/Road" {
 Properties { _Color ("Color", Color) = (1,1,1,1) }
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct InputData { float4 vertex : POSITION; float3 normal : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct OutData { float4 pos : SV_POSITION; half light : TEXCOORD0; UNITY_FOG_COORDS(1) };
 fixed4 _Color;
 OutData vert(InputData v){
  UNITY_SETUP_INSTANCE_ID(v);
  OutData o;
  o.pos=UnityObjectToClipPos(v.vertex);
  o.light=0.56+0.44*saturate(dot(UnityObjectToWorldNormal(v.normal),normalize(float3(0.5,1,0.3))));
  UNITY_TRANSFER_FOG(o,o.pos);
  return o;
 }
 fixed4 frag(OutData i) : SV_Target {
  fixed4 c=fixed4(_Color.rgb*i.light,1);
  UNITY_APPLY_FOG(i.fogCoord,c);
  return c;
 }
 ENDCG
 }
 }
}
