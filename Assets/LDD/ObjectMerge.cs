using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileFormatWavefront;
using FileFormatWavefront.Model;
using UnityEditor;
using UnityEngine;

public class ObjectMerge : EditorWindow
{
    [MenuItem("Window/Tools/ObjectMerge")]
    public static void ShowWindow()
    {
        GetWindow<ObjectMerge>("ObjectMerge");
    }

    public static string merged = @"C:\Users\tomra\Downloads\LDDExtract_\_UNITY\_Merged";
    public static string bank = @"C:\Users\tomra\Downloads\LDDExtract_\_UNITY\PieceBank";

    void OnGUI()
    {
        if(GUILayout.Button("Load Pieces"))
        {
            Merge();
        }
    }

    public void Merge()
    {
        string[] files = Directory.GetFiles(bank, "*.g1.obj");
        foreach(string objFile in files)
        {
            string pieceName = (Path.GetFileName(objFile)).Split('.')[0];

            Mesh mainMesh = LoadFromFile(Path.Combine(bank, pieceName + ".g.obj"));
            List<Mesh> submeshes = new List<Mesh>();

            int submeshIndex = 1;
            while(File.Exists(Path.Combine(bank, pieceName + ".g" + submeshIndex + ".obj")))
            {
                submeshes.Add(LoadFromFile(Path.Combine(bank, pieceName + ".g" + submeshIndex + ".obj")));
                submeshIndex++;
            }

            /*
            // Combine all submeshes into the main mesh
            if (submeshes.Count > 0)
            {
                // Combine vertex and triangle data
                List<Vector3> combinedVertices = new List<Vector3>(mainMesh.vertices);
                List<Vector3> combinedNormals = new List<Vector3>(mainMesh.normals);
                List<int[]> submeshTriangles = new List<int[]>();

                // Add the main mesh triangles as the first submesh
                submeshTriangles.Add(mainMesh.GetTriangles(0));

                // Add submeshes
                foreach (var submesh in submeshes)
                {
                    int vertexOffset = combinedVertices.Count;

                    // Add vertices and normals
                    combinedVertices.AddRange(submesh.vertices);
                    if (submesh.normals.Length > 0)
                    {
                        combinedNormals.AddRange(submesh.normals);
                    }

                    // Add triangles with vertex offset
                    submeshTriangles.Add(submesh.GetTriangles(0).Select(index => index + vertexOffset).ToArray());
                }

                // Assign combined data to the main mesh
                mainMesh.Clear();
                mainMesh.SetVertices(combinedVertices);
                if (combinedNormals.Count > 0)
                {
                    mainMesh.SetNormals(combinedNormals);
                }

                mainMesh.subMeshCount = submeshTriangles.Count;
                for (int i = 0; i < submeshTriangles.Count; i++)
                {
                    mainMesh.SetTriangles(submeshTriangles[i], i);
                }
            }
            */

            List<Mesh> allMeshes = new List<Mesh>() { mainMesh };
            allMeshes.AddRange(submeshes);
            ObjExporter.ExportMeshesToFile(Path.Combine(merged, pieceName + ".g.obj"), allMeshes.ToArray());

            //break;
        }
    }

    public Mesh LoadFromFile(string objFile)
    {
        //Mesh newMesh = Mesh.
        Scene result = FileFormatObj.Load(objFile, false).Model;
        Mesh newMesh = new Mesh();

        newMesh.SetVertices(result.Vertices.Select(v => new Vector3(v.x, v.y, v.z)).ToList());

        if (result.Normals != null && result.Normals.Count > 0)
        {
            newMesh.SetNormals(result.Normals.Select(n => new Vector3(n.x, n.y, n.z)).ToList());
        }

        List<int> triangles = new List<int>();

        // Process ungrouped faces
        foreach (var face in result.UngroupedFaces)
        {
            triangles.AddRange(face.Indices.Select(index => index.vertex)); // Convert 1-based to 0-based index
        }

        // Process grouped faces
        foreach (var group in result.Groups)
        {
            foreach (var face in group.Faces)
            {
                triangles.AddRange(face.Indices.Select(index => index.vertex)); // Convert 1-based to 0-based index
            }
        }

        Debug.Log("Vertices Length: " + result.Vertices.Count + " ||||||||| " + string.Join(' ', triangles));

        newMesh.SetTriangles(triangles, 0);

        return newMesh;
    }

    public void SaveToObjFile(Mesh mesh, string file)
    {

    }
}
