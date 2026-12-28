Shader "LD58/Crypt masonry"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            // Up to eight local, coloured pools of light per architectural bay.
            float4 _Sources[8]; // xyz position, w inverse radius
            float4 _Tints[8];   // rgb radiance, w flicker
            struct Vertex {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                fixed4 color : COLOR;
                float2 effect : TEXCOORD0;
            };
            struct Varyings {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half4 color : COLOR;
                float2 effect : TEXCOORD2;
            };
            Varyings vert(Vertex v)
            {
                Varyings o;
                if (v.effect.y > 0)
                    v.vertex.y += v.effect.y * sin(_Time.y*9 + v.vertex.x*7 + v.vertex.z*3);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.color = v.color;
                o.effect = v.effect;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float3 eye = _WorldSpaceCameraPos - i.world;
                float dist = length(eye);
                half3 n = i.normal;
                half3 lighting = half3(.225,.27,.425) * (.89 + .3*n.y);
                [unroll] for (int j=0; j<8; j++)
                {
                    float3 toLight = _Sources[j].xyz - i.world;
                    float len = max(.001, length(toLight));
                    half atten = saturate(1-len*_Sources[j].w);
                    half flicker = 1 + _Tints[j].w * (sin(_Time.y*7 + _Sources[j].x) + .5*sin(_Time.y*13));
                    lighting += _Tints[j].rgb * (atten*atten * flicker) *
                                (.16 + .76*saturate(dot(n,toLight/len)));
                }
                // Compress the overlap of coloured glass and torchlight, especially on the floor.
                lighting /= 1 + .29 * max(lighting - 1,0);
                half3 base = i.color.rgb * lighting;
                half3 col = lerp(base, i.color.rgb, i.effect.x);
                float mist = saturate(1-exp2(-.0046 * dist*dist))*(1-.48*i.effect.x);
                return half4(lerp(col,unity_FogColor.rgb,mist),1);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode"="ForwardAdd" }
            Blend One One
            ZWrite Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdadd_fullshadows
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; half4 color:COLOR; float2 effect:TEXCOORD0; };
            struct Output
            {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                half3 normal:TEXCOORD1;
                half3 albedo:COLOR;
                UNITY_LIGHTING_COORDS(2,3)
            };
            Output vert(Input v)
            {
                Output o;
                UNITY_INITIALIZE_OUTPUT(Output,o);
                if (v.effect.y > 0)
                    v.vertex.y += v.effect.y * sin(_Time.y*9 + v.vertex.x*7 + v.vertex.z*3);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.albedo=v.color.rgb*(1-v.effect.x);
                UNITY_TRANSFER_LIGHTING(o,float2(0,0));
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                UNITY_LIGHT_ATTENUATION(atten,i,i.world);
                float3 l=normalize(UnityWorldSpaceLightDir(i.world));
                float3 eye=_WorldSpaceCameraPos-i.world;
                float3 v=normalize(eye);
                half diffuse=saturate(dot(i.normal,l));
                half glint=pow(saturate(dot(i.normal,normalize(l+v))),22)*.085;
                half3 lamp=_LightColor0.rgb*atten*(1+1.45*smoothstep(1,4,length(eye)));
                return half4((i.albedo*(.09+.91*diffuse+glint))*lamp/(1+.32*lamp),0);
            }
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}
