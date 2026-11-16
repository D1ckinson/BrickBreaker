Shader "Custom/Transparent Volume"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0.4, 0.7, 1.0, 1.0)
        _FrontAlpha ("Front Alpha", Range(0, 1)) = 0.15
        _BackAlpha  ("Back Alpha",  Range(0, 1)) = 0.30
        _Offset ("Face Offset (object units)", Range(0, 0.25)) = 0.02
    }
    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };
            struct v2f { float4 pos : SV_POSITION; };

            fixed4 _Color;
            half _FrontAlpha;
            half _BackAlpha;
            half _Offset;

            v2f vert (appdata v)
            {
                v2f o;
                float3 pos = v.vertex.xyz + normalize(v.normal) * _Offset;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                return o;
            }

            fixed4 frag (v2f i, fixed facing : VFACE) : SV_Target
            {
                half a = (facing > 0) ? _FrontAlpha : _BackAlpha;
                return fixed4(_Color.rgb, a);
            }
            ENDCG
        }
    }
    Fallback Off
}