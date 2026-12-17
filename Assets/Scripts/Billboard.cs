using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Billboard : MonoBehaviour
{
    public float fadeTransition;
    public float hoverDistance;
    public float cameraMaxDistance;
    public bool manualActivation;
    public AnimationCurve lerpCurve;

    private Plane castPlane;
    private IEnumerator lerpCoroutine;
    private Graphic[] fadeGraphics;

    void Awake()
    {
        //p1 looks to p2
        castPlane = new Plane(-CameraRig.cam.transform.forward, transform.position);
        fadeGraphics = GetComponentsInChildren<Graphic>();

        for (int i = 0; i < fadeGraphics.Length; i++)
        {
            fadeGraphics[i].color = new Color(fadeGraphics[i].color.r, fadeGraphics[i].color.g, fadeGraphics[i].color.b, 0);
        }
    }

    public void Update()
    {
        transform.rotation = CameraRig.cam.transform.rotation;

        if(UIOverlayManager.isDragging) { ChangeState(false); return; }

        float distCameraDepth = Vector3.Distance(transform.position, CameraRig.cam.transform.position);
        if(distCameraDepth >= cameraMaxDistance) { ChangeState(false); return; }

        castPlane.SetNormalAndPosition(CameraRig.cam.transform.forward, transform.position);

        Ray ray = CameraRig.cam.ScreenPointToRay(Input.mousePosition);

        if(castPlane.Raycast(ray, out float enter))
        {
            
            Vector3 hitPoint = ray.origin + (ray.direction * enter);

            float dist = Vector3.Distance(transform.position, hitPoint);
            if(!manualActivation) { ChangeState(dist <= hoverDistance); }
            else if(!(dist <= hoverDistance) && manualActivation) { ChangeState(false); }
        }

    }

    public void RecalcFadeImgs()
    {
        fadeGraphics = GetComponentsInChildren<Graphic>();

        for (int i = 0; i < fadeGraphics.Length; i++)
        {
            fadeGraphics[i].color = new Color(fadeGraphics[i].color.r, fadeGraphics[i].color.g, fadeGraphics[i].color.b, 0);
        }
    }

    private bool _state;
    public void ChangeState(bool state)
    {
        if(state == _state) { return; }
        _state = state;

        if(lerpCoroutine != null) { StopCoroutine(lerpCoroutine); }

        lerpCoroutine = LerpTransformWithCurve(lerpCurve, fadeGraphics, state ? 1 : 0, fadeTransition);
        StartCoroutine(lerpCoroutine);
    }

    private IEnumerator LerpTransformWithCurve(AnimationCurve curve, Graphic[] graphics, float alpha, float duration)
    {
        Color[] colors = graphics.Select(img => img.color).ToArray();
        Color[] endColors = graphics.Select(img => new Color(img.color.r, img.color.g, img.color.b, alpha)).ToArray();
        //Color color = new Color(1, 1, 1, alpha);

        float t = 0f;
        while (t <= duration)
        {
            t += Time.deltaTime;
            float percent = curve.Evaluate(Mathf.Clamp01(t / duration));

            for (int i = 0; i < graphics.Length; i++)
            {
                graphics[i].color = Color.Lerp(colors[i], endColors[i], percent);
            }
            
            yield return null;
        }

        lerpCoroutine = null;
    }

}
