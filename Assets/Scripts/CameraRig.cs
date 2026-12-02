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

    [Header("Player Control")]
    public float scrollSens;


    void Awake()
    {
        CurrentCameraState = rigTransforms.Keys.ToArray()[0];
    }

    void Update()
    {
        if(Input.mouseScrollDelta.y > 0)
        {
            
        }
        else if(Input.mousePositionDelta.y < 0)
        {
            
        }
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
