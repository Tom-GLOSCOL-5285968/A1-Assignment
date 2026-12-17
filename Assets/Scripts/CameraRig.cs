using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;

public class CameraRig : MonoBehaviour
{
    public SerializableDictionary<string, Transform> rigTransforms = new();
    public AnimationCurve lerpCurve;
    public float duration;
    public UnityAction<string> OnChangedCamera;
    public string CurrentCameraState = "";
    private IEnumerator lerpCoroutine;

    public Plane plane;

    [Header("Player Control")]
    public LayerMask hitMask;
    public float scrollSens;
    public BoxCollider cameraBounds;
    public Vector2 minMaxHeight;

    private Vector2 previousNormalizedCursor;
    private float panDepth;

    private static Camera _cam;
    public static Camera cam
    {
        get
        {
            if(_cam == null)
            {
                _cam = GameObject.FindGameObjectWithTag("MainCam").GetComponent<Camera>();
            }

            return _cam;
        }
    }


    void Awake()
    {
        _cam = GetComponentInChildren<Camera>();
        CurrentCameraState = rigTransforms.Keys.ToArray()[0];
        plane = new Plane(Vector3.up, Vector3.zero);
    }

    bool wasCancelled;

    void Update()
    {
        if(CurrentCameraState != "PlayMode") { return; }


        if(Input.GetMouseButtonDown(0))
        {
            if(UIOverlayManager.isMouseOverUI || UIOverlayManager.isDragging) { wasCancelled = true; return; }

            previousNormalizedCursor = GetNormalizedScreenCursor();

            if(Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 1000f, hitMask))
            {
                panDepth = Vector3.Dot(hit.point - cam.transform.position, cam.transform.forward);
            }
            else
            {
                panDepth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
            }
        }

        if(Input.GetMouseButton(0) && !wasCancelled)
        {
            if(UIOverlayManager.isMouseOverUI || UIOverlayManager.isDragging) { wasCancelled = true; return; }

            Vector2 normalizedCursor = GetNormalizedScreenCursor();
            Vector2 screenTravel = normalizedCursor - previousNormalizedCursor;

            float verticalSpan = Mathf.Tan(0.5f * cam.fieldOfView * Mathf.Deg2Rad);
            Vector3 worldTravel = cam.transform.right * (screenTravel.x * panDepth * verticalSpan * ((float)Screen.width / Screen.height)) + cam.transform.up * (screenTravel.y * panDepth * verticalSpan);

            transform.position -= worldTravel;
            previousNormalizedCursor = normalizedCursor;

            MakeInBounds();
        }

        if(Input.GetMouseButtonUp(0) && wasCancelled) { wasCancelled = false; }

        //Debug.Log(Input.mouseScrollDelta);
        
        float mouseScroll = Input.mouseScrollDelta.y;
        if(mouseScroll > 0 || mouseScroll < 0 && !(UIOverlayManager.isMouseOverUI || UIOverlayManager.isDragging)) {
            
            if(!Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit1, 500, hitMask)) { return; }
            Vector3 projHitBefore = Vector3.ProjectOnPlane(hit1.point, Vector3.up);

            transform.position += (Vector3.down * mouseScroll * scrollSens);
            transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, minMaxHeight.x, minMaxHeight.y), transform.position.z);

            if(!Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit2, 500, hitMask)) { return; }
            Vector3 projHitAfter = Vector3.ProjectOnPlane(hit2.point, Vector3.up);

            Vector3 diff = projHitAfter - projHitBefore;
            transform.position -= diff;

            MakeInBounds();

            
        }

        Vector2 GetNormalizedScreenCursor() => new Vector2((Input.mousePosition.x / Screen.width) * 2f - 1f, (Input.mousePosition.y / Screen.height) * 2f - 1f);
    }

    void OnDrawGizmos()
    {
        //Gizmos.color = Color.green;
        //Gizmos.DrawWireCube(transform.position, )

    }

    public void MakeInBounds()
    {
        //return;
        // Bounds is flat 2D

        Ray ray1 = cam.ScreenPointToRay(Vector3.zero);
        Ray ray2 = cam.ScreenPointToRay(Vector3.right * (Screen.width - 1));
        Ray ray3 = cam.ScreenPointToRay(Vector3.up * (Screen.height - 1));
        Ray ray4 = cam.ScreenPointToRay(Vector3.up * (Screen.height - 1) + Vector3.right * (Screen.width - 1));

        if(!plane.Raycast(ray1, out float d1)) { return; }
        if(!plane.Raycast(ray2, out float d2)) { return; }
        if(!plane.Raycast(ray3, out float d3)) { return; }
        if(!plane.Raycast(ray4, out float d4)) { return; }
        
        Vector3 p1 = ray1.origin + (ray1.direction * d1);
        Vector3 p2 = ray2.origin + (ray2.direction * d2);
        Vector3 p3 = ray3.origin + (ray3.direction * d3);
        Vector3 p4 = ray4.origin + (ray4.direction * d4);

        Bounds bounds = cameraBounds.bounds;

        float frameMinX = Mathf.Min(p1.x, p2.x, p3.x, p4.x);
        float frameMaxX = Mathf.Max(p1.x, p2.x, p3.x, p4.x);
        float frameMinZ = Mathf.Min(p1.z, p2.z, p3.z, p4.z);
        float frameMaxZ = Mathf.Max(p1.z, p2.z, p3.z, p4.z);

        float deltaX = 0f;
        float deltaZ = 0f;

        float frameWidth = frameMaxX - frameMinX;
        float frameHeight = frameMaxZ - frameMinZ;

        if (frameWidth <= bounds.size.x)
        {
            if (frameMinX < bounds.min.x)
                deltaX = bounds.min.x - frameMinX;
            else if (frameMaxX > bounds.max.x)
                deltaX = bounds.max.x - frameMaxX;
        }
        else
        {
            // The view is wider than the bounds, so centre it.
            deltaX = bounds.center.x - (frameMinX + frameMaxX) * 0.5f;
        }

        if (frameHeight <= bounds.size.z)
        {
            if (frameMinZ < bounds.min.z)
                deltaZ = bounds.min.z - frameMinZ;
            else if (frameMaxZ > bounds.max.z)
                deltaZ = bounds.max.z - frameMaxZ;
        }
        else
        {
            // The view is taller than the bounds, so centre it.
            deltaZ = bounds.center.z - (frameMinZ + frameMaxZ) * 0.5f;
        }

        transform.position += new Vector3(deltaX, 0f, deltaZ);


    }

    

    public void MoveRig(string rig)
    {
        if(!rigTransforms.TryGetValue(rig, out Transform rigTransform)) { return; }

        if(lerpCoroutine != null) { StopCoroutine(lerpCoroutine); }

        Transform thisChild = this.transform.GetChild(1);
        Transform rigChild = rigTransform.GetChild(1);

        lerpCoroutine = LerpTransformWithCurve(lerpCurve, transform.position, transform.rotation, thisChild.localPosition, thisChild.localRotation, rigTransform, rigChild, transform, thisChild, duration, rig);
        StartCoroutine(lerpCoroutine);
    }

    private IEnumerator LerpTransformWithCurve(AnimationCurve curve, Vector3 aPos, Quaternion aRot, Vector3 aChildPos, Quaternion aChildRot, Transform b, Transform bChild, Transform c, Transform cChild, float duration, string rigName)
    {
        float t = 0f;
        while (t <= duration)
        {
            t += Time.deltaTime;
            float percent = curve.Evaluate(Mathf.Clamp01(t / duration));
            
            c.position = Vector3.Lerp(aPos, b.position, percent);
            c.rotation = Quaternion.Lerp(aRot, b.rotation, percent);

            cChild.localPosition = Vector3.Lerp(aChildPos, bChild.localPosition, percent);
            cChild.localRotation = Quaternion.Lerp(aChildRot, bChild.localRotation, percent);
            
            yield return null;
        }

        lerpCoroutine = null;
        CurrentCameraState = rigName;
        OnChangedCamera?.Invoke(rigName);
    }
}
