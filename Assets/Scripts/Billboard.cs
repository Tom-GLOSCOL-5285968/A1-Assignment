using UnityEditor;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Transform cameraTransform;
    public Camera cam;

    public float fadeDistMin;
    public float fadeDistMax;

    public float minRadius;
    public float maxRadius;

    public float alpha;

    void Awake()
    {
        
    }

    public void Update()
    {
        transform.rotation = cameraTransform.rotation;

        float dist = Vector3.Distance(transform.position, cameraTransform.position);
        if(dist >= fadeDistMax) { return; }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if(Physics.Raycast(ray, out RaycastHit hit1, fadeDistMax) && IsInsideSphere(minRadius, hit1.point))
        {


            if(Physics.Raycast(ray, out RaycastHit hit2, fadeDistMax) && IsInsideSphere(maxRadius, hit2.point))
            {
                alpha = 1;
            }
            else
            {
                
                // 0 - 1 for sphere fade
                float fadeDist = ((Vector3.Distance(transform.position, hit1.point) + minRadius) / maxRadius) - minRadius;
                
                Debug.Log("Fade=" + fadeDist);

                alpha = fadeDist;
            }

            /*
            if(dist > fadeDistMin && dist < fadeDistMax)
            {
                float fadeDist = (dist - fadeDistMin) / (fadeDistMax - fadeDistMin);
                // 0 - 1 apply to alpha

                alpha *= fadeDist;
            }
            */


        }
        else
        {

            alpha = 0;
        }
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, minRadius);
        Gizmos.DrawWireSphere(transform.position, maxRadius);
    }

    bool IsInsideSphere(float radius, Vector3 point)
    {
        /*
        float radius = sphereCollider.radius;
        
        Vector3 scale = sphereCollider.transform.lossyScale;
        radius *= Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));

        Vector3 d = point - sphereCollider.bounds.center;
        return d.sqrMagnitude <= radius * radius;
        */
        return Vector3.Distance(transform.position, point) <= radius;
    }

}
