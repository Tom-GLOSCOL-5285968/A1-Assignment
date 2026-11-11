using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Drawing;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Connectivity;

[ExecuteInEditMode]
public class LDD_LegoContainer : SerializedMonoBehaviour, IDrawGizmos
{
    //[SerializeField, HideInInspector] 
    [SerializeField, HideInInspector] 
    private bool isCompacted = false;
    
    [OdinSerialize, HideInInspector]
    private List<CompactedPiece> compactedPieces = new List<CompactedPiece>();
    
    private MeshFilter meshFilter; 
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;

    [Button("Compact All")] public void CompactModel() { CompactAllRecursive(); }
    [Button("Decompact All")] public void DecompactModel() { DecompactAllRecursive(); }

    [PropertySpace(12)]

    [Button("Compact This Container Only")] public void CompactSingle() { CompactSingleLevel(); }
    [Button("Decompact This Container Only")] public void DecompactSingle() { DecompactSingleLevel(); }

    

    [PropertySpace]
    [Button]
    public void DBG_SetIds()
    {
        foreach(CompactedPiece piece in compactedPieces)
        {
            string idSTR = piece.originalName.Split(" ").Last().Replace("(", "").Replace(")", "");
            piece.pieceID = int.Parse(idSTR);
        }
    }


    void OnEnable()
    {
        //Debug.Log("Enable Container " + gameObject.name);
        DrawingManager.Register(this);
    }

    
    public void DrawGizmos()
    {
        if (!isCompacted) { return; }
        
        // Draw all connections from this container's compacted pieces
        foreach (var piece in compactedPieces)
        {
            if(!piece.activeSelf) { continue; }

            Matrix4x4 worldMatrix = transform.localToWorldMatrix * piece.localMatrix;

            using (Draw.WithMatrix(worldMatrix))
            {
                foreach (var connection in piece.connections)
                {
                    if (!connection.active) { continue; }
                    
                    connection.DrawGizmos();
                }

                Color32 purple = new Color32(0x94, 0x00, 0xD3, 0xFF);

                Draw.Line(piece.boundsMin, piece.boundsMin + (Vector3.up * 0.5f), purple);
                Draw.Line(piece.boundsMin, piece.boundsMin + (Vector3.forward * 0.5f), purple);
                Draw.Line(piece.boundsMin, piece.boundsMin + (Vector3.right * 0.5f), purple);

                Draw.Line(piece.boundsMax, piece.boundsMax + (-Vector3.up * 0.5f), purple);
                Draw.Line(piece.boundsMax, piece.boundsMax + (-Vector3.forward * 0.5f), purple);
                Draw.Line(piece.boundsMax, piece.boundsMax + (-Vector3.right * 0.5f), purple);
            }
            
            

            
        }
    }
    

    private void CompactAllRecursive()
    {
        // ALWAYS recurse into children first, regardless of our state
        foreach (Transform child in transform)
        {
            var childContainer = child.GetComponent<LDD_LegoContainer>();
            if (childContainer != null)
            {
                childContainer.CompactAllRecursive(); // Always recurse
            }
        }
        
        // Then compact this container if not already compacted
        if (!isCompacted)
        {
            CompactSingleLevel();
        }
    }

    private void DecompactAllRecursive()
    {
        // First decompact this container if compacted
        if (isCompacted)
        {
            DecompactSingleLevel();
        }
        
        // ALWAYS recurse into children, regardless of our state
        foreach (Transform child in transform)
        {
            var childContainer = child.GetComponent<LDD_LegoContainer>();
            if (childContainer != null)
            {
                childContainer.DecompactAllRecursive(); // Always recurse
            }
        }
    }



    private void CompactSingleLevel()
    {
        if (isCompacted) return;
        
        // Gather piece data and meshes (ONLY direct piece children)
        List<(CombineInstance combine, Color32 colors)> meshes = new List<(CombineInstance combine, Color32 colors)>();
        List<CombineInstance> collisionMeshes = new List<CombineInstance>();

        compactedPieces.Clear();
        List<GameObject> piecesToDestroy = new List<GameObject>();
        
        foreach (Transform child in transform)
        {
            // Skip containers - they render independently
            if (child.GetComponent<LDD_LegoContainer>() != null)
            {
                continue;
            }
            
            // Handle regular pieces
            var connectivity = child.GetComponent<Connectivity>();
            if (connectivity != null)
            {
                var meshFilter = child.GetComponent<MeshFilter>();
                if (meshFilter != null && meshFilter.sharedMesh != null && child.gameObject.activeSelf)
                {
                    var meshCollider = child.GetComponent<MeshCollider>();

                    meshes.Add(new CombineInstance
                    {
                        mesh = meshFilter.sharedMesh,
                        transform = transform.worldToLocalMatrix * child.localToWorldMatrix
                    }, connectivity.colorID);

                    collisionMeshes.Add(new CombineInstance
                    {
                        mesh = meshCollider.sharedMesh,
                        transform = transform.worldToLocalMatrix * child.localToWorldMatrix
                    });
                }
                
                // Store piece data for reconstruction
                Matrix4x4 localMatrix = transform.worldToLocalMatrix * child.localToWorldMatrix;
                compactedPieces.Add(new CompactedPiece(
                    connectivity.pieceID,
                    connectivity.colorID,
                    localMatrix,
                    connectivity.connections,
                    child.name,
                    child.gameObject.activeSelf,
                    connectivity.boundsMin,
                    connectivity.boundsMax
                ));
                
                piecesToDestroy.Add(child.gameObject);
            }
        }
        
        // Destroy piece GameObjects
        foreach (GameObject piece in piecesToDestroy)
        {
            DestroyImmediate(piece);
        }
        
        // Create combined mesh
        if (meshes.Count > 0)
        {
            Mesh combinedMesh = new Mesh();
            combinedMesh.name = $"{gameObject.name}_Compacted";
            combinedMesh.CombineMeshes(meshes.ToArray(), true, true);

            Mesh combinedCollisionMesh = new Mesh();
            combinedCollisionMesh.name = $"{gameObject.name}_Collision_Compacted";
            combinedCollisionMesh.CombineMeshes(collisionMeshes.ToArray(), true, true);

            if (!gameObject.TryGetComponent(out meshFilter)) { meshFilter = gameObject.AddComponent<MeshFilter>(); }
            meshFilter.sharedMesh = combinedMesh;
            meshFilter.hideFlags = HideFlags.HideInInspector;

            if (!gameObject.TryGetComponent(out meshRenderer)) { meshRenderer = gameObject.AddComponent<MeshRenderer>(); }
            meshRenderer.sharedMaterial = Resources.Load<Material>("LegoPiece");
            meshRenderer.hideFlags = HideFlags.HideInInspector;

            if (!gameObject.TryGetComponent(out meshCollider)) { meshCollider = gameObject.AddComponent<MeshCollider>(); }
            meshCollider.sharedMesh = combinedCollisionMesh;
            meshCollider.hideFlags = HideFlags.HideInInspector;
        }
        
        isCompacted = true;
    }

    private void DecompactSingleLevel()
    {
        if (!isCompacted) return;
        
        // Recreate pieces using InstantiatePiece
        foreach (var pieceData in compactedPieces)
        {
            GameObject piece = LDD_Builder.InstantiatePiece(pieceData.pieceID, pieceData.colorID);
            piece.name = pieceData.originalName;
            piece.transform.SetParent(transform);
            
            // Apply stored transform
            Matrix4x4 worldMatrix = transform.localToWorldMatrix * pieceData.localMatrix;
            ApplyMatrixToTransform(piece.transform, worldMatrix);

            piece.SetActive(pieceData.activeSelf);
        }
        
        // Remove compacted mesh components
        if (meshFilter != null) DestroyImmediate(meshFilter);
        if (meshRenderer != null) DestroyImmediate(meshRenderer);
        if (meshCollider != null) DestroyImmediate(meshCollider);
        
        meshFilter = null;
        meshRenderer = null;
        meshCollider = null;
        
        compactedPieces.Clear();
        isCompacted = false;
    }


    // UTIL

    private void ApplyMatrixToTransform(Transform t, Matrix4x4 worldMatrix)
    {
        // If transform has a parent, convert world matrix to local
        if (t.parent != null)
        {
            Matrix4x4 localMatrix = t.parent.worldToLocalMatrix * worldMatrix;
            t.localPosition = localMatrix.GetPosition();
            t.localRotation = localMatrix.rotation;
            t.localScale = localMatrix.lossyScale;
        }
        else
        {
            t.position = worldMatrix.GetPosition();
            t.rotation = worldMatrix.rotation;
            t.localScale = worldMatrix.lossyScale;
        }
    }
    
    public List<(BaseConnection connection, Matrix4x4 worldMatrix)> GetAllConnectionsWorldSpace()
    {
        var result = new List<(BaseConnection, Matrix4x4)>();
        
        if (!isCompacted)
        {
            // Not compacted - gather from child pieces
            foreach (Transform child in transform)
            {
                var connectivity = child.GetComponent<Connectivity>();
                if (connectivity != null)
                {
                    Matrix4x4 worldMatrix = child.localToWorldMatrix;
                    foreach (var conn in connectivity.connections)
                    {
                        if (conn.active)
                            result.Add((conn, worldMatrix));
                    }
                }
                
                // Also gather from child containers
                var childContainer = child.GetComponent<LDD_LegoContainer>();
                if (childContainer != null)
                {
                    result.AddRange(childContainer.GetAllConnectionsWorldSpace());
                }
            }
        }
        else
        {
            // Compacted - use stored data
            foreach (var piece in compactedPieces)
            {
                Matrix4x4 worldMatrix = transform.localToWorldMatrix * piece.localMatrix;
                foreach (var conn in piece.connections)
                {
                    if (conn.active)
                        result.Add((conn, worldMatrix));
                }
            }
            
            // Also gather from compacted child containers
            foreach (Transform child in transform)
            {
                var childContainer = child.GetComponent<LDD_LegoContainer>();
                if (childContainer != null)
                {
                    result.AddRange(childContainer.GetAllConnectionsWorldSpace());
                }
            }
        }
        
        return result;
    }

    

    [MenuItem("GameObject/Lego Container")]
    public static void CreateContainer()
    {
        GameObject legoContainer = new GameObject("Lego Container");
        legoContainer.AddComponent<LDD_LegoContainer>();

        EditorApplication.ExecuteMenuItem("Window/General/Hierarchy");
        Selection.activeGameObject = legoContainer;

        EditorApplication.hierarchyChanged += Rename;

        static void Rename() {
            EditorApplication.hierarchyChanged -= Rename;
            EditorWindow.focusedWindow.SendEvent(new Event { keyCode = KeyCode.F2, type = EventType.KeyDown });           
        }
    }

    [Serializable]
    public class CompactedPiece
    {
        public int pieceID;                           // Reference to piece in database
        public int colorID;
        public Matrix4x4 localMatrix;                 // Transform relative to THIS container
        [OdinSerialize] public List<BaseConnection> connections;      // Deep copy in piece-local space
        public string originalName;                   // For debugging/identification
        public bool activeSelf;

        public Vector3 boundsMin;
        public Vector3 boundsMax;
        
        
        public CompactedPiece(int id, int color, Matrix4x4 matrix, List<BaseConnection> conns, string name, bool active, Vector3 min, Vector3 max)
        {
            pieceID = id;
            colorID = color;
            localMatrix = matrix;
            connections = new List<BaseConnection>(conns); // Deep copy
            originalName = name;
            activeSelf = active;
            boundsMin = min;
            boundsMax = max;
        }
    }
}

public static class Matrix4x4Extensions
{
    public static Vector3 GetPosition(this Matrix4x4 matrix)
    {
        return matrix.GetColumn(3);
    }
}
