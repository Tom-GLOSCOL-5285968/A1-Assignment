using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ObjExporter
{
    /*
    public static void ExportMeshToFile(string objFile, Mesh mesh)
    {
        ObjFile file = new ObjFile();

        foreach(Vector3 vert in mesh.vertices)
        {
            file.WriteLine("v", vert);
        }

        foreach(Vector3 norm in mesh.normals)
        {
            file.WriteLine("vn", norm);
        }

        for (int g = 0; g < mesh.subMeshCount; g++)
        {
            file.WriteLine("g", "group" + g);

            int[] tris = mesh.GetTriangles(g);
            for(int i = 0; i < tris.Length; i += 3)
            {
                file.WriteLine("f", new Vector3(tris[i], tris[i + 1], tris[i + 2]));
            }
        }

        File.WriteAllText(objFile, file.str);
    }
    */

    public static void ExportMeshesToFile(string objFile, Mesh[] meshes)
    {
        ObjFile file = new ObjFile();

        for (int i = 0; i < meshes.Length; i++)
        {
            file.WriteLine("g", "group" + i);
            foreach(Vector3 vert in meshes[i].vertices)
            {
                file.WriteLine("v", vert);
            }

            foreach(Vector3 norm in meshes[i].normals)
            {
                file.WriteLine("vn", norm);
            }

            int[] tris = meshes[i].triangles;
            for(int t = 0; t < tris.Length; t += 3)
            {
                file.WriteLine("f", new Vector3(tris[t] + 1, tris[t + 1] + 1, tris[t + 2] + 1));
            }
        }

        File.WriteAllText(objFile, file.str);
    }

    public class ObjFile
    {
        public string str;

        public void WriteLine(string element, Vector3 value)
        {
            str += "\n" + element + " " + value.x + " " + value.y + " " + value.z;
        }

        public void WriteLine(string element, string value)
        {
            str += "\n" + element + " " + value;
        }
    }
}
