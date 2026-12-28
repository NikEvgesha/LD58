Shader "LD58/Crypt atmosphere"
{
    Properties { _MainTex ("Scene", 2D) = "white" {} }
    SubShader
    {
        ZTest Always ZWrite Off Cull Off
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex, _Glow;
        float4 _MainTex_TexelSize;
        UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

        half4 bright(v2f_img i) : SV_Target
        {
            half3 col=tex2D(_MainTex,i.uv).rgb;
            half value=max(col.r,max(col.g,col.b));
            return half4(min(col,1.55)*smoothstep(.65,1.1,value),1);
        }
        half4 blur(float2 uv, float2 dir)
        {
            half4 c=tex2D(_MainTex,uv)*.227;
            c+=(tex2D(_MainTex,uv+dir*1.385)+tex2D(_MainTex,uv-dir*1.385))*.316;
            c+=(tex2D(_MainTex,uv+dir*3.231)+tex2D(_MainTex,uv-dir*3.231))*.0705;
            return c;
        }
        half4 horizontal(v2f_img i) : SV_Target { return blur(i.uv,float2(_MainTex_TexelSize.x*2,0)); }
        half4 vertical(v2f_img i) : SV_Target { return blur(i.uv,float2(0,_MainTex_TexelSize.y*2)); }

        float3 eyePoint(float2 uv)
        {
            float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
            return float3((uv*2-1)/float2(UNITY_MATRIX_P._m00,UNITY_MATRIX_P._m11),1)*z;
        }

        // Estimate the hemisphere hidden by adjacent surfaces. Use short radii to
        // keep relief in the masonry and contacts under furniture and treasure.
        half occlusion(float2 uv)
        {
            float3 p=eyePoint(uv);
            float3 normal=cross(ddx(p),ddy(p));
            normal*=rsqrt(max(1e-15,dot(normal,normal)));
            normal*=normal.z>0 ? -1 : 1;
            float2 size=float2(abs(UNITY_MATRIX_P._m00),abs(UNITY_MATRIX_P._m11))*.5/max(1.35,p.z);
            float2 axis=float2(.924,.383);
            float occ=0;
            [unroll] for(int j=0;j<12;j++)
            {
                float radius=.045+j*.04;
                float2 sampleUV=uv+axis*size*radius;
                float3 d=eyePoint(saturate(sampleUV))-p;
                float r2=dot(d,d);
                float hemi=saturate((dot(normal,d)-.006)*rsqrt(max(.00001,r2))-.05);
                occ+=hemi*saturate(1-r2*1.6);
                axis=mul(float2x2(-.737,-.675,.675,-.737),axis);
            }
            return min(.54,occ*.24)*smoothstep(.4,.88,p.z)*saturate(1-p.z*.045);
        }
        half4 finish(v2f_img i) : SV_Target
        {
            float2 depthUV=i.uv;
            #if UNITY_UV_STARTS_AT_TOP
            if(_MainTex_TexelSize.y<0) depthUV.y=1-depthUV.y;
            #endif
            half3 color=tex2D(_MainTex,i.uv).rgb;
            half3 halo=tex2D(_Glow,i.uv).rgb;
            color*=1-occlusion(depthUV);
            color+=halo*.245;
            float2 edge=i.uv*2-1;
            color*=1-.115*dot(edge,edge);
            // Roll off only the brightest highlights.
            half3 high=max(0,color-.78);
            color=min(color,.78)+high/(1+high*2.15);
            return half4(color,1);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment bright
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment horizontal
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment vertical
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment finish
            ENDCG
        }
    }
}
