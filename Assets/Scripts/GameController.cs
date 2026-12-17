using System;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private static GameController _instance;
    public static GameController instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<GameController>();
            }

            return _instance;
        }
    }

    public CameraRig cameraRig;
    public List<UIMachineDef> Machines = new List<UIMachineDef>();
    public float snapUnits;

    public SerializableDictionary<string, Color> catogColors = new SerializableDictionary<string, Color>();
    public SerializableDictionary<string, Sprite> itemIcons = new SerializableDictionary<string, Sprite>();

    void Awake()
    {
        
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit!");
    }
}

[Serializable]
public class UIMachineDef
{
    public string name;
    public string catogry;
    public GameObject prefab;
    public Sprite thumb;
}
