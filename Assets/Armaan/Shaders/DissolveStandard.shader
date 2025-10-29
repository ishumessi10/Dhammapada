Shader "Dissolve/DissolveStandard"
{
    Properties
    {
        // Core PBR inputs
        _Color        ("Base Color Tint",      Color) = (1,1,1,1)
        _MainTex      ("Albedo (RGB)",         2D)    = "white" {}
        _Metallic     ("Metallic",             Range(0,1)) = 0.0
        _Glossiness   ("Smoothness",           Range(0,1)) = 0.5
        _RoughnessMap ("Roughness (R)",        2D)    = "white" {}
        _BumpMap      ("Normal Map",           2D)    = "bump" {}
        _OcclusionMap ("Occlusion (R)",        2D)    = "white" {}

        // Dissolve + edge glow
        _DissolveMap  ("Dissolve Mask (A)",    2D)    = "white" {}
        _Cutoff       ("Dissolve Amount",      Range(0,1)) = 1.0
        _EdgeColor    ("Edge Color",           Color) = (1,1,1,1)
        _EdgeWidth    ("Edge Thickness",       Range(0.01,0.2)) = 0.01
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _RoughnessMap;
        sampler2D _BumpMap;
        sampler2D _OcclusionMap;
        sampler2D _DissolveMap;

        float4 _Color;
        float _Metallic;
        half _Glossiness;   
        float _Cutoff;
        float4 _EdgeColor;
        float _EdgeWidth;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_RoughnessMap;
            float2 uv_BumpMap;
            float2 uv_OcclusionMap;
            float2 uv_DissolveMap;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
{
    fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
    o.Albedo = c.rgb;

    // dissolve
    float d = tex2D(_DissolveMap, IN.uv_DissolveMap).a;
    clip(d - _Cutoff);

    o.Metallic = _Metallic;

    // **combine slider + map**
    float rough = tex2D(_RoughnessMap, IN.uv_RoughnessMap).r;
    o.Smoothness = _Glossiness * (1 - rough);

    o.Normal    = UnpackNormal(tex2D(_BumpMap, IN.uv_BumpMap));
    o.Occlusion = tex2D(_OcclusionMap, IN.uv_OcclusionMap).r;

    float edge = step(d, _Cutoff + _EdgeWidth);
    o.Emission = _EdgeColor.rgb * edge;

    o.Alpha = c.a;
}
        ENDCG
    }

    FallBack "Standard"
}
