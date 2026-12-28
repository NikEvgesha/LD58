Shader "LD58/Candle glow"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float3 _LanternOrigin, _LanternAim;
            struct Varyings { float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; half mote:TEXCOORD1; };
            Varyings vert(float4 pos:POSITION, fixed4 color:COLOR, float2 uv:TEXCOORD0)
            {
                Varyings o;
                // Tiny billboards share the glow mesh but drift in world space like dust.
                o.mote=abs(uv.x)<.04 ? 1 : 0;
                float shine=1;
                if(o.mote>.5)
                {
                    float t=_Time.y, seed=dot(pos.xyz,float3(6.31,9.78,16.28));
                    pos.xyz+=float3(.19*sin(seed+t*.57),.27*sin(seed*1.7+t*.36),.16*cos(seed+t*.62));
                    float3 delta=mul(unity_ObjectToWorld,pos).xyz-_LanternOrigin;
                    float reach=length(delta);
                    float cone=smoothstep(.72,.985,dot(delta,_LanternAim)/max(.01,reach))*saturate(1-reach/6);
                    shine=(.47+.78*cone)*(.61+.39*sin(seed+t*1.62));
                    color.rgb=lerp(color.rgb,half3(1,.77,.49),cone);
                }
                float3 view = UnityObjectToViewPos(pos);
                if(o.mote>.5)
                {
                    shine*=smoothstep(.45,1.15,-view.z);
                    uv*=clamp(-view.z*.26,.46,1.95);
                }
                view.xy += uv;
                o.pos = mul(UNITY_MATRIX_P,float4(view,1));
                o.uv = sign(uv);
                o.color = color * shine * saturate(1+view.z/15) * (1+.09*sin(_Time.y*8+pos.x*11));
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                half a = saturate(1-length(i.uv));
                return i.color * lerp(a*a*a,a,i.mote);
            }
            ENDCG
        }
    }
}
