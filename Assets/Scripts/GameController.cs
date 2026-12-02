using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController _instance;
    public CameraRig cameraRig;
    

    void Awake()
    {
        
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit!");
    }
}
