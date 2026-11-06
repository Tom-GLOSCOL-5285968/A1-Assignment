Shader "Custom/LegoPlastic"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        

        CGPROGRAM
        // #pragma instancing_options tells Unity to generate instancing variants
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
        };

        // 1. Declare instanced property block
        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            UNITY_DEFINE_INSTANCED_PROP(half, _Glossiness)
            UNITY_DEFINE_INSTANCED_PROP(half, _Metallic)
        UNITY_INSTANCING_BUFFER_END(Props)

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Fetch per-instance texture/albedo
            fixed4 c = tex2D (_MainTex, IN.uv_MainTex);

            // 2. Read instance-specific properties safely
            fixed4 instanceColor = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
            half instanceGloss = UNITY_ACCESS_INSTANCED_PROP(Props, _Glossiness);
            half instanceMetallic = UNITY_ACCESS_INSTANCED_PROP(Props, _Metallic);

            o.Albedo = c.rgb * instanceColor.rgb;
            o.Metallic = instanceMetallic;
            o.Smoothness = instanceGloss;
            o.Alpha = c.a * instanceColor.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
