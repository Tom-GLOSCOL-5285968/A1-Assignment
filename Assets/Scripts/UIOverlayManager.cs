using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIOverlayManager : MonoBehaviour
{
    public GameObject rowPrefab;
    public GameObject rowItemPrefab;
    public Transform rowContainer;

    public Camera cam;
    public LayerMask machinePlacable;
    public LayerMask machineHitboxLayer;

    private Dictionary<string, List<UIMachineDef>> defs;

    public RectTransform[] hoverRects;

    public static bool isMouseOverUI;

    private GameObject ghostObject;

    void Awake()
    {
        gameObject.SetActive(false);
        GameController.instance.cameraRig.OnChangedCamera += delegate (string state) {
            gameObject.SetActive(state == "PlayMode");
        };

        defs = new Dictionary<string, List<UIMachineDef>>();
        foreach(UIMachineDef def in GameController.instance.Machines)
        {
            //if(!defs.TryAdd(def.catogry, def)) {  }
            if(!defs.ContainsKey(def.catogry)) { defs.Add(def.catogry, new List<UIMachineDef>()); }
            defs[def.catogry].Add(def);
        }

        foreach(KeyValuePair<string, List<UIMachineDef>> machineCatog in defs)
        {
            GameObject row = Instantiate(rowPrefab, Vector3.zero, Quaternion.identity, rowContainer);
            row.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = machineCatog.Key;
            row.GetComponent<Image>().color = GameController.instance.catogColors[machineCatog.Key];

            foreach(UIMachineDef def in machineCatog.Value)
            {
                GameObject item = Instantiate(rowItemPrefab, Vector3.zero, Quaternion.identity, row.transform.GetChild(1));
                item.GetComponent<Image>().sprite = def.thumb;

                EventTrigger.Entry entryBeginDrag = new EventTrigger.Entry() { eventID = EventTriggerType.BeginDrag };
                entryBeginDrag.callback.AddListener((BaseEventData data) => { InvItemDragBegin((PointerEventData)data, def); });

                EventTrigger.Entry entryDragging = new EventTrigger.Entry() { eventID = EventTriggerType.Drag };
                entryDragging.callback.AddListener((BaseEventData data) => { InvItemDragging((PointerEventData)data, def); });

                EventTrigger.Entry entryDragged = new EventTrigger.Entry() { eventID = EventTriggerType.EndDrag };
                entryDragged.callback.AddListener((BaseEventData data) => { InvItemDragEnd((PointerEventData)data, def); });

                item.GetComponent<EventTrigger>().triggers.AddRange(new EventTrigger.Entry[] { entryBeginDrag, entryDragging, entryDragged });

            }
        }
    }

    public void InvItemDragBegin(PointerEventData data, UIMachineDef def)
    {
        Debug.Log("Drag, " + data.dragging + " def, " + def.name);
        ghostObject = Instantiate(def.prefab);

        if(Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 10000, machinePlacable))
        {
            Transform placeablePlane = hit.collider.transform;
            
            Vector3 snapPointWorld = placeablePlane.position + new Vector3(
                Mathf.Round((hit.point.x - placeablePlane.position.x) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.y - placeablePlane.position.y) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.z - placeablePlane.position.z) / GameController.instance.snapUnits) * GameController.instance.snapUnits
            );

            ghostObject.transform.position = snapPointWorld;
        }
    }

    public void InvItemDragging(PointerEventData data, UIMachineDef def)
    {
        if(ghostObject == null) { ghostObject = Instantiate(def.prefab); }

        if(Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 10000, machinePlacable))
        {
            Transform placeablePlane = hit.collider.transform;
            
            Vector3 snapPointWorld = placeablePlane.position + new Vector3(
                Mathf.Round((hit.point.x - placeablePlane.position.x) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.y - placeablePlane.position.y) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.z - placeablePlane.position.z) / GameController.instance.snapUnits) * GameController.instance.snapUnits
            );

            ghostObject.transform.position = snapPointWorld;
        }
    }

    public void InvItemDragEnd(PointerEventData data, UIMachineDef def)
    {
        if(ghostObject == null) { return; }

        if(Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 10000, machinePlacable))
        {
            Transform placeablePlane = hit.collider.transform;
            
            Vector3 snapPointWorld = placeablePlane.position + new Vector3(
                Mathf.Round((hit.point.x - placeablePlane.position.x) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.y - placeablePlane.position.y) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                Mathf.Round((hit.point.z - placeablePlane.position.z) / GameController.instance.snapUnits) * GameController.instance.snapUnits
            );

            GameObject actualObj = Instantiate(def.prefab, snapPointWorld, Quaternion.identity, placeablePlane.parent);
            actualObj.GetComponent<BaseMachine>().enabled = true;
        }

        Destroy(ghostObject);
    }

    [SerializeField] private float _scroll;
    public void InvScroll(BaseEventData data)
    {
        PointerEventData pointerData = (PointerEventData)data;
        _scroll += pointerData.delta.normalized.y;


    }

    void OnEnable()
    {
        // populate

    }

    public static bool isDragging;
    //private Vector3 draggingInitOffset;
    private Transform draggingTransform;
    private Vector3 startDragPos;
    void Update()
    {
        for (int i = 0; i < hoverRects.Length; i++)
        {
            isMouseOverUI = hoverRects[i].rect.Contains(Input.mousePosition);
            if(isMouseOverUI) { break; }
        }

        if(Input.GetMouseButtonDown(0) && !isDragging && !isMouseOverUI)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if(Physics.Raycast(ray, out RaycastHit hitMachine, 10000, machineHitboxLayer))
            {
                if(hitMachine.transform.gameObject.layer == LayerMask.GetMask("Transport"))
                {

                    return;
                }

                hitMachine.collider.enabled = false;

                draggingTransform = hitMachine.collider.transform;
                startDragPos = draggingTransform.position;
                isDragging = true;
            }
        }

        if(Input.GetMouseButton(0) && isDragging && !isMouseOverUI)
        {
            if(Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 10000, machinePlacable))
            {
                //Vector3 worldPos = draggingTransform.position + draggingInitOffset;
                Transform placeablePlane = hit.collider.transform;
            
                Vector3 snapPointWorld = placeablePlane.position + new Vector3(
                    Mathf.Round((hit.point.x - placeablePlane.position.x) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                    Mathf.Round((hit.point.y - placeablePlane.position.y) / GameController.instance.snapUnits) * GameController.instance.snapUnits,
                    Mathf.Round((hit.point.z - placeablePlane.position.z) / GameController.instance.snapUnits) * GameController.instance.snapUnits
                );

                draggingTransform.position = snapPointWorld;
            }
        }

        if(!Input.GetMouseButton(0) && isDragging) { isDragging = false; draggingTransform.GetComponent<BoxCollider>().enabled = true; }

        if(Input.GetMouseButtonUp(0) && draggingTransform != null && startDragPos == draggingTransform.position)
        {
            // click without dragging
            draggingTransform.GetComponent<BaseMachine>().ClickedTransportMachine();
        }
        
    }

    void OnDisable()
    {
        // clear up
    }


}
