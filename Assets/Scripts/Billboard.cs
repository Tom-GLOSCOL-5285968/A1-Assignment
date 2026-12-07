using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Transform cameraTransform;
    public Camera cam;

    public float fadeDistMin;
    public float fadeDistMax;

    public SphereCollider minSphere;
    public SphereCollider maxSphere;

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

        if(Physics.Raycast(ray, out RaycastHit hit1, fadeDistMax) && IsInsideSphere(minSphere, hit1.point))
        {


            if(Physics.Raycast(ray, out RaycastHit hit2, fadeDistMax) && IsInsideSphere(maxSphere, hit2.point))
            {
                alpha = 1;
            }
            else
            {
                // 0 - 1
                float fadeDist = (Vector3.Distance(minSphere.transform.position, hit1.point) + minSphere.radius) / maxSphere.radius - minSphere.radius;
                alpha = fadeDist;
            }


        }
        else
        {
            alpha = 0;
        }
    }

    bool IsInsideSphere(SphereCollider sphereCollider, Vector3 point)
    {
        Vector3 d = point - sphereCollider.transform.position;
        float dist_sq = d.x * d.x + d.y * d.y + d.z * d.z;
        return dist_sq <= Mathf.Sqrt(sphereCollider.radius);
    }

}
