using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Drawing;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Connectivity;
using static LDD_DataFiles;

[CustomEditor(typeof(LDD_Main))]
public class LDD_Builder : Editor
{
    /*
    private static PieceData _draggingPiece = null;

    public static PieceData DraggingPiece
    {
        set
        {
            _draggingPiece = value;
        }
        get { return _draggingPiece; }
    }
    */
    

    private static Plane? _yPlane = null;
    public static Plane yPlane
    {
        get
        {
            if(_yPlane == null) { _yPlane = new Plane(Vector3.up, Vector3.zero); }
            return (Plane)_yPlane;
        }
    }

    private static Material _legoMaterial;
    public static Material LegoMaterial
    {
        get
        {
            if(_legoMaterial == null) { _legoMaterial = Resources.Load<Material>("LegoPiece"); }
            return _legoMaterial;
        }
    }

    public static Type activeToolBefore; //{ get; private set; } = null;

    public static void OnToolWillBeChanged()
    {
        if(ToolManager.activeToolType != null && ToolManager.activeToolType.IsSubclassOf(typeof(LDDTool))) { return; }
        Debug.Log(ToolManager.activeToolType);
        activeToolBefore = ToolManager.activeToolType;
    }

    public static void OnSceneView(SceneView sceneView)
    {
        object dragData = DragAndDrop.GetGenericData("CustomPieceDrag");
        if(dragData == null) { return; }

        PieceData draggingPiece = LDD_Main.Instance.Pieces[(int)dragData];
        if (draggingPiece == null) { return; }

        Event currentEvent = Event.current;

        if (currentEvent.type == EventType.DragUpdated || currentEvent.type == EventType.DragPerform)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(currentEvent.mousePosition);
            ray.origin -= Vector3.Lerp(draggingPiece.min, draggingPiece.max, 0.5f);


            if(!CastShapes(draggingPiece.collisionShapes, ray, Vector3.zero, Quaternion.identity, out float hit, out Vector3 hitNormal))
            {
                if (yPlane.Raycast(ray, out float enterDistance)) { hit = enterDistance; }
            }

            Vector3 piecePosition = ray.GetPoint(hit);
            
            for (int i = 0; i < draggingPiece.mesh.subMeshCount; i++)
            {
                Graphics.DrawMesh(draggingPiece.mesh, piecePosition, Quaternion.identity, LegoMaterial, 0, sceneView.camera, i, LDD_Colors.materialPropBlocks[LDD_UI.ActiveSwatchColor]);
            }

            sceneView.Repaint();

            if (currentEvent.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();

                // Instantiate object at custom position & rotation
                GameObject spawnedPiece = InstantiatePiece((int)dragData, LDD_UI.ActiveSwatchColor);
                spawnedPiece.transform.position = piecePosition;// + Vector3.Lerp(draggingPiece.min, draggingPiece.max, 0.5f);

                // Register Undo step for Editor
                Undo.RegisterCreatedObjectUndo(spawnedPiece, "Custom Drag & Drop Spawn");
                Selection.activeGameObject = spawnedPiece;

                currentEvent.Use();
            }
        }

        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
        if (currentEvent.type == EventType.DragUpdated)
        {
            currentEvent.Use();
        }

        /*
        if(DraggingPiece == null) { return; }

        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        ray.origin -= Vector3.Lerp(DraggingPiece.min, DraggingPiece.max, 0.5f);


        if(!CastShapes(DraggingPiece.collisionShapes, ray, Vector3.zero, Quaternion.identity, out float hit, out Vector3 hitNormal))
        {
            if (yPlane.Raycast(ray, out float enterDistance)) { hit = enterDistance; }
        }

        Vector3 piecePosition = ray.GetPoint(hit);
        
        for (int i = 0; i < DraggingPiece.mesh.subMeshCount; i++)
        {
            Graphics.DrawMesh(DraggingPiece.mesh, piecePosition, Quaternion.identity, LegoMaterial, 0, sceneView.camera, i, HoloMatBlock);
        }


        //if(e.ty)

        sceneView.Repaint();
        */
    }


    public static GameObject InstantiatePiece(int id, int colorID)
    {
        if(!LDD_Main.Instance.Pieces.ContainsKey(id)) { return null; }

        GameObject g = new GameObject(LDD_Main.Instance.Pieces[id].meta.designname + " (" + id + ")");

        MeshFilter meshFilter = g.AddComponent<MeshFilter>();
        meshFilter.sharedMesh = LDD_Main.Instance.Pieces[id].mesh;

        MeshRenderer meshRenderer = g.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = LegoMaterial;

        meshRenderer.SetPropertyBlock(LDD_Colors.materialPropBlocks[colorID]);

        //meshRenderer.sharedMaterial.SetColor("_BaseColor", LDD_Settings.instance.colorsDef.colorsDef[LDD_UI.ActiveSwatchColor].Color);

        MeshCollider meshCollider = g.AddComponent<MeshCollider>();
        meshCollider.sharedMesh = LDD_Main.Instance.Pieces[id].collisionMesh;

        if(LDD_Main.Instance.Pieces[id].mesh.subMeshCount > 1) {
            meshRenderer.sharedMaterials = Enumerable.Range(0, LDD_Main.Instance.Pieces[id].mesh.subMeshCount).Select(n => meshRenderer.sharedMaterial).ToArray();
        }

        Connectivity connectivity = g.AddComponent<Connectivity>();
        connectivity.pieceID = id;
        connectivity.boundsMin = LDD_Main.Instance.Pieces[id].min;
        connectivity.boundsMax = LDD_Main.Instance.Pieces[id].max;
        //connectivity.collisionShapes = LDD_Main.Instance.Pieces[id].collisionShapes;
        connectivity.connections = LDD_Main.Instance.Pieces[id].connections;
        foreach(BaseConnection conn in connectivity.connections) { conn.active = true; }

        connectivity.colorID = colorID;

        



        return g;
    }

    
    public static bool CastShapes(List<CollisionShape> shapes, Ray ray, Vector3 offset, Quaternion rot, out float hitDistance, out Vector3 hitNormal)
    {
        hitDistance = default;
        hitNormal = default;
        if (shapes == null || shapes.Count == 0) { return false; }

        //List<(float distance, Vector3 offset)> hits = new List<(float distance, Vector3 offset)>();
        List<(float distance, Vector3 normal)> hitDistances = new List<(float distance, Vector3 normal)>();

        foreach (CollisionShape shape in shapes)
        {
            Quaternion shapeRot = shape.angle != 0f ? Quaternion.AngleAxis(shape.angle, shape.a) : Quaternion.identity;
            Quaternion worldRot = rot * shapeRot;
            Vector3 worldPos = (ray.origin + offset) + rot * shape.t;

            if (shape is BoxCollisionShape box)
            {
                //Draw.WireBox(worldPos, worldRot, box.scale * 2f, Color.red);
                if(Physics.BoxCast(worldPos, box.scale, ray.direction, out RaycastHit boxHit, worldRot))
                {
                    Draw.WireBox(worldPos + (ray.direction * boxHit.distance), worldRot, box.scale * 2f, Color.red);

                    hitDistances.Add((boxHit.distance, boxHit.normal));
                    //hitDistances.Add(boxHit.distance);
                }
            }
            else if (shape is SphereCollisionShape sphere)
            {
                //Draw.WireSphere(worldPos, sphere.radius, Color.red);
                if(Physics.SphereCast(worldPos, sphere.radius, ray.direction, out RaycastHit sphereHit))
                {
                    Draw.WireSphere(worldPos + (ray.direction * sphereHit.distance), sphere.radius, Color.red);

                    hitDistances.Add((sphereHit.distance, sphereHit.normal));
                    //hitDistances.Add(sphereHit.distance);
                }
            }
        }

        hitDistances = hitDistances.OrderBy(x => x.distance).ToList();
        if(hitDistances.Count > 0)
        {
            hitDistance = hitDistances[0].distance;
            hitNormal = hitDistances[0].normal;
            return true;
        }
        return false;
    }
}

public class LDDTool : EditorTool
{
    public override void OnWillBeDeactivated()
    {
        //base.OnWillBeDeactivated();
        if(LDD_Builder.activeToolBefore != null) {
            //ToolManager.SetActiveTool(LDD_Builder.activeToolBefore);
            Debug.Log("Seting active tool: " + LDD_Builder.activeToolBefore.Name);
            Task.Run(async () => { await Task.Yield(); ToolManager.SetActiveTool(LDD_Builder.activeToolBefore); ToolManager.RefreshAvailableTools(); });
        }
        
        LDD_UI.ToolselectIndex = -1;
    }
}
