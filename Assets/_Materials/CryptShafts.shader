Shader "LD58/Stained glass shafts"
{
    Properties { _Glass ("Window", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Front ZWrite Off ZTest Always
        Blend One One
        ColorMask RGB
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            sampler2D _Glass;
            float4 _Glass_TexelSize;
            float4 _Sweep; // horizontal shift, fall, brightness, rose window

            struct Varyings
            {
                float4 pos:SV_POSITION;
                float4 screen:TEXCOORD0;
                float3 local:TEXCOORD1;
                float3 world:TEXCOORD2;
            };
            Varyings vert(float4 vertex:POSITION)
            {
                Varyings o;
                o.pos=UnityObjectToClipPos(vertex);
                o.screen=ComputeScreenPos(o.pos);
                o.local=vertex.xyz;
                o.world=mul(unity_ObjectToWorld,vertex).xyz;
                if (distance(unity_ObjectToWorld._m03_m13_m23,_WorldSpaceCameraPos)>22)
                    o.pos=float4(-2,-2,0,1);
                return o;
            }

            float3 unshear(float3 p)
            {
                p.xy=p.xy*(1+abs(_Sweep.xy))-p.z*_Sweep.xy;
                p.x=-p.x;
                return p+.5;
            }

            half3 pigment(float2 uv,float z)
            {
                half4 pane=tex2Dlod(_Glass,float4(uv,0,0));
                half3 c=pane.rgb;
                half unblocked=smoothstep(-.048,.006,pane.a-z);
                // Lead and the dark blue panes pass much less light than clear glass.
                half t=max(c.r,max(c.g,c.b));
                return (c*.72+half3(.23,.26,.39)*t)*smoothstep(.31,.96,t)*unblocked;
            }

            half4 frag(Varyings i):SV_Target
            {
                float3 start=unshear(mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz);
                float3 ray=unshear(i.local)-start;
                float depth=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.screen)));
                float surface=depth/max(.001,i.screen.w);
                float3 inv=1/(ray+1e-6);
                float3 a=-start*inv, b=(1-start)*inv;
                float3 nearT=min(a,b), farT=max(a,b);
                float enter=max(max(nearT.x,nearT.y),max(nearT.z,0));
                float exitT=min(min(farT.x,farT.y),min(farT.z,surface));
                float span=exitT-enter;
                clip(span-.00001);
                float lengthToBack=distance(i.world,_WorldSpaceCameraPos);
                float fade=saturate(1-enter*lengthToBack/17);
                // Stratified samples in the visible segment, including views from inside the shaft.
                float jitter=frac(52.982*frac(dot(i.pos.xy,float2(.06711,.00584))));
                float3 stride=ray*span/14;
                float3 p=start+ray*enter+stride*jitter;
                half3 scatter=0;
                [unroll] for(int j=0;j<14;j++)
                {
                    float2 edge=min(p.xy,1-p.xy);
                    float light=saturate(min(edge.x,edge.y)*12)*saturate((1-p.z)*3);
                    light*=.53+.47*smoothstep(.08,.56,p.y);
                    scatter+=pigment(p.xy,p.z)*light;
                    p+=stride;
                }
                scatter*=min(span*lengthToBack,5)*lerp(.19,.117,_Sweep.w)/14;
                float3 hit=start+surface*ray;
                half3 pool=0;
                if(surface<=exitT+.00001)
                {
                    float2 tile=hit.xy*_Glass_TexelSize.zw;
                    float2 border=.5-abs(frac(tile)-.5);
                    float lead=smoothstep(.0,.16,min(border.x,border.y));
                    float2 pane=(floor(tile)+.5)*_Glass_TexelSize.xy;
                    float focus=smoothstep(.05,.25,hit.z)*saturate(5*(1-hit.z));
                    pool=lerp(pigment(hit.xy,hit.z),pigment(pane,hit.z),.27)
                        *(.5+.5*lead)*focus*.31*smoothstep(.6,1.35,depth);
                }
                return half4((scatter+pool)*_Sweep.z*fade,0);
            }
            ENDCG
        }
    }
}
