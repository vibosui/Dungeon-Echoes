Shader "DungeonEchoes/CrystalFacet" {
    Properties { _BaseColor("Base",Color)=(1,0.45,0.2,1) _Accent("Accent",Color)=(1,0.5,0.2,1) }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float4 _Accent;
        CBUFFER_END
        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
        struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; };
        Varyings vert(Attributes input) {
            Varyings output;
            output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
            output.positionWS=TransformObjectToWorld(input.positionOS.xyz);
            output.normalWS=TransformObjectToWorldNormal(input.normalOS);
            return output;
        }
        half4 frag(Varyings input) : SV_Target {
            float3 n=normalize(input.normalWS);
            float3 v=normalize(GetWorldSpaceViewDir(input.positionWS));
            if(dot(n,v)<0)n=-n;
            float light=saturate(dot(n,normalize(float3(-0.45,-0.65,-1.0))));
            float rim=pow(1-saturate(dot(n,v)),2.0);
            float sparkle=pow(saturate(dot(n,normalize(float3(-0.28,-0.43,-0.86)))),14.0);
            float3 c=_BaseColor.rgb*(0.28+0.69*light)+_Accent.rgb*(0.055+0.17*rim)+sparkle*0.25;
            return half4(saturate(c),1);
        }
        ENDHLSL
        Pass {
            Name "Crystal2D"
            Tags { "LightMode"="Universal2D" }
            Cull Off ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDHLSL
        }
        Pass {
            Name "CrystalForward"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDHLSL
        }
    }
}
