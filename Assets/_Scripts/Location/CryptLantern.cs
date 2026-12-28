using UnityEngine;
using UnityEngine.Rendering;

// The small light in the hand fills nearby objects. Only the moving beam needs a shadow map.
[DefaultExecutionOrder(500)]
[RequireComponent(typeof(Camera))]
public sealed class CryptLantern : MonoBehaviour
{
    [SerializeField] Light wick;
    [SerializeField] Shader atmosphere;
    Light beam;
    Material composite;
    Quaternion aim;
    Vector3 previous;
    float step, motion;

    void Awake()
    {
        var cam=GetComponent<Camera>();
        cam.depthTextureMode |= DepthTextureMode.Depth;
        if (atmosphere && atmosphere.isSupported)
            composite = new Material(atmosphere);
        int handLayer=LayerMask.NameToLayer("TransparentFX");
        foreach(var hand in GetComponentsInChildren<MeshRenderer>())
        {
            hand.gameObject.layer=handLayer;
            hand.shadowCastingMode = ShadowCastingMode.Off;
        }

        wick.color = new Color(1,.62f,.27f);
        wick.range = 2.9f;
        wick.renderMode = LightRenderMode.ForceVertex;
        beam=new GameObject("Lantern beam").AddComponent<Light>();
        beam.transform.SetParent(transform,false);
        beam.type=LightType.Spot;
        beam.cullingMask=~(1<<handLayer);
        beam.renderMode=LightRenderMode.ForcePixel;
        beam.color=new Color(1,.64f,.315f);
        beam.range=9.5f;
        beam.spotAngle=76;
        beam.innerSpotAngle=38;
        beam.shadows=LightShadows.Soft;
        beam.shadowStrength=.94f;
        beam.shadowResolution=LightShadowResolution.Medium;
        beam.shadowBias=.032f;
        beam.shadowNormalBias=.27f;
        beam.shadowNearPlane=.075f;
        previous=transform.position;
        aim=transform.rotation;
    }

    void LateUpdate()
    {
        float dt=Time.deltaTime;
        float t=Time.time;
        float distance=Vector3.Distance(transform.position,previous);
        previous=transform.position;
        if(distance>1.5f || Quaternion.Angle(aim,transform.rotation)>65)
        {
            aim=transform.rotation;
            motion=distance=0;
        }
        step+=distance*2.85f;
        motion=Mathf.MoveTowards(motion,Mathf.Clamp01(distance/Mathf.Max(.001f,dt*3)),dt*6);
        aim=Quaternion.Slerp(aim,transform.rotation,1-Mathf.Exp(-17*dt));
        float sway=Mathf.Sin(step)*motion;
        float rise=Mathf.Cos(2*step)*motion;
        // Keep the origin inside the character capsule, even when facing a wall.
        var hand=transform.InverseTransformPoint(wick.transform.position);
        beam.transform.position=transform.position
            + transform.right*(Mathf.Clamp(hand.x*.4f,-.175f,-.08f)+sway*.026f)
            + transform.up*(-.095f+rise*.026f)
            + transform.forward*.11f;
        beam.transform.rotation=aim*Quaternion.Euler(4+rise*1.3f+Mathf.Sin(2*t)*.42f,2.4f+sway*2,0);
        float flame=.94f+.095f*Mathf.PerlinNoise(t*4.1f,1.6f)+.026f*Mathf.Sin(t*8.7f);
        beam.intensity=3.3f*flame;
        wick.intensity=.75f*flame;
        Shader.SetGlobalVector("_LanternOrigin",beam.transform.position);
        Shader.SetGlobalVector("_LanternAim",beam.transform.forward);
    }

    void OnRenderImage(RenderTexture source,RenderTexture destination)
    {
        if(!composite)
        {
            Graphics.Blit(source,destination);
            return;
        }
        // Low-resolution light diffusion. The last pass keeps voxel edges and HUD sharp.
        int w=Mathf.Max(1,source.width/4), h=Mathf.Max(1,source.height/4);
        var a=RenderTexture.GetTemporary(w,h,0,source.format);
        var b=RenderTexture.GetTemporary(w,h,0,source.format);
        a.filterMode=b.filterMode=FilterMode.Bilinear;
        Graphics.Blit(source,a,composite,0);
        Graphics.Blit(a,b,composite,1);
        Graphics.Blit(b,a,composite,2);
        composite.SetTexture("_Glow",a);
        Graphics.Blit(source,destination,composite,3);
        RenderTexture.ReleaseTemporary(a);
        RenderTexture.ReleaseTemporary(b);
    }

    void OnDestroy()
    {
        if(composite) Destroy(composite);
    }
}
