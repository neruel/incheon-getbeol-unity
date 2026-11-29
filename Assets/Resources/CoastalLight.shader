Shader "Getbeol/Coastal light"
{
 Properties {
 [PerRendererData] _MainTex ("Painted coast", 2D) = "white" {}
 _Breeze ("Breeze", Float) = 1
 _Parallax ("Parallax", Float) = 0
 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
 #include "UnityCG.cginc"
 #include "UnityUI.cginc"
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 local:TEXCOORD1;};
 sampler2D _MainTex;float4 _ClipRect;float _Breeze,_Parallax;
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.local=v.vertex.xy;return o;}
 fixed4 frag(v2f i):SV_Target {
 float2 uv=i.uv;
 float altitude=smoothstep(.65,.90,uv.y);
 uv.x+=altitude*(_Parallax*.025+_Breeze*.0018*sin(_Time.y*.22))*sin(3.14159*uv.x);
 fixed4 c=tex2D(_MainTex,uv);
 float water=saturate((c.b-c.r+.015)*4)*smoothstep(.22,.6,uv.y)*(1-smoothstep(.67,.76,uv.y));
 c.rgb+=water*_Breeze*.037*pow(saturate(sin(uv.y*620+sin(uv.x*42+_Time.y*.7)*2+_Time.y*1.6)),8);
 #ifdef UNITY_UI_CLIP_RECT
 c.a*=UnityGet2DClipping(i.local,_ClipRect);
 #endif
 return c;
 }
 ENDCG
 }
 }
}
