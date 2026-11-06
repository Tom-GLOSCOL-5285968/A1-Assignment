using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Xml.Linq;
using System.IO;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Linq;
using static LDD_DataFiles;
using static Connectivity;
using Drawing;
using UnityEditor;
using System.Xml;

public class XMLParse : SerializedMonoBehaviour
{
    static string xmlFolder = @"C:\Users\tomra\Downloads\LDDExtract_\_UNITY\PieceBank";
    
    /*
    [Button]
    public void LoadXMLConnections()
    {
        foreach(KeyValuePair<int, PieceData> piece in LDD_Main.Instance.Pieces)
        {
            foreach(BaseConnection conn in piece.Value.connections)
            {
                if(conn is Rail connCasted)
                {
                    Debug.Log(piece.Key);
                    

                    break;
                }
            }
        }
    }
    */
    
    /*
    [MultiLineProperty] public string xml = "";
    
    [Button]
    public void LoadXMLConnections()
    {
        XDocument doc = XDocument.Parse(xml);
        foreach (XElement node in doc.Root.Elements())
        {
            if(node.Name.LocalName == "Box")
            {
                GameObject box = new GameObject("box");
                box.transform.SetParent(transform);
                box.transform.localPosition = new Vector3((float?)node.Attribute("tx") ?? 0f, (float?)node.Attribute("ty") ?? 0f, (float?)node.Attribute("tz") ?? 0f);
                box.transform.localRotation = Quaternion.AngleAxis((float?)node.Attribute("angle") ?? 0f, new Vector3((float?)node.Attribute("ax") ?? 0f, (float?)node.Attribute("ay") ?? 0f, (float?)node.Attribute("az") ?? 0f));
                box.transform.localScale = (new Vector3((float?)node.Attribute("sX") ?? 0f, (float?)node.Attribute("sY") ?? 0f, (float?)node.Attribute("sZ") ?? 0f)) * 2;
                box.AddComponent<BoxCollider>();
            }
            else if(node.Name.LocalName == "Sphere")
            {
                GameObject sphere = new GameObject("sphere");
                sphere.transform.SetParent(transform);
                sphere.transform.localPosition = new Vector3((float?)node.Attribute("tx") ?? 0f, (float?)node.Attribute("ty") ?? 0f, (float?)node.Attribute("tz") ?? 0f);
                sphere.transform.localRotation = Quaternion.AngleAxis((float?)node.Attribute("angle") ?? 0f, new Vector3((float?)node.Attribute("ax") ?? 0f, (float?)node.Attribute("ay") ?? 0f, (float?)node.Attribute("az") ?? 0f));
                sphere.transform.localScale = new Vector3((float?)node.Attribute("radius") ?? 0f, (float?)node.Attribute("radius") ?? 0f, (float?)node.Attribute("radius") ?? 0f);
                sphere.AddComponent<SphereCollider>();
            }
        }

        
    }
    */
    


    /*
    [ShowInInspector]
    public List<string> allConnections = new List<string>();

    [Button]
    public void LoadXMLConnections()
    {
        string[] files = Directory.GetFiles(xmlFolder, "*.xml");
        foreach (string xmlfile in files)
        {
            XDocument doc = XDocument.Load(xmlfile);
            var collision = doc.Root.Element("Collision");
            if (collision == null) { continue; }

            //Debug.Log("File: " + Path.GetFileName(xmlfile));


            IEnumerable<XElement> elements = collision.Elements();

            foreach (var field in collision.Elements())
            {
                IEnumerable<XAttribute> attributes = field.Attributes();

                if (!allConnections.Contains(field.Name.LocalName)) { allConnections.Add(field.Name.LocalName); }
                if(field.Name.LocalName == "Sphere") { Debug.Log(Path.GetFileNameWithoutExtension(xmlfile)); }
            }



        }
    }
    */
    
    

    /*
    [MenuItem("CONTEXT/Mesh/Recalc", priority = 10)]
    public static void MeshRecalc(MenuCommand command)
    {
        Mesh m = (Mesh)command.context;

        Debug.Log("Mesh recalc " + m.name);
        m.RecalculateNormals();

        Debug.Log("Normals Length=" + m.normals.Length + " VertexCount: " + m.vertexCount);
        
        float len = Mathf.Max(0.01f, m.bounds.size.magnitude * 0.05f);
        using (Draw.WithDuration(30)) {
            for (int i = 0; i < m.vertexCount; i++) {
                Vector3 v = m.vertices[i];
                Vector3 n = m.normals[i].normalized;
                Draw.Arrow(v, v + n * len, Color.yellow);
            }
        }
    }

    
    [ShowInInspector]
    public Dictionary<string, List<string>> allConnections = new Dictionary<string, List<string>>();

    [Button]
    public void LoadXMLConnections()
    {
        string[] files = Directory.GetFiles(xmlFolder, "*.xml");
        foreach (string xmlfile in files)
        {
            XDocument doc = XDocument.Load(xmlfile);
            var connectivity = doc.Root.Element("Connectivity");
            if (connectivity == null) { continue; }

            //Debug.Log("File: " + Path.GetFileName(xmlfile));


            IEnumerable<XElement> elements = connectivity.Elements();

            foreach (var field in connectivity.Elements())
            {
                IEnumerable<XAttribute> attributes = field.Attributes();

                if (!allConnections.ContainsKey(field.Name.LocalName)) { allConnections.Add(field.Name.LocalName, new List<string>()); }
                foreach (XAttribute attrib in attributes)
                {
                    if(attrib.Name.LocalName != "type") { continue; }
                    
                    if (!allConnections[field.Name.LocalName].Contains(attrib.Value))
                    {
                        allConnections[field.Name.LocalName].Add(attrib.Value);
                    }

                    break;
                }
            }



        }
    }
    */
    

    /*
    [ShowInInspector]
    public Dictionary<string, Dictionary<string, string>> allConnections = new Dictionary<string, Dictionary<string, string>>();

    [Button]
    public void LoadXMLConnections()
    {
        string[] files = Directory.GetFiles(xmlFolder, "*.xml");
        foreach (string xmlfile in files)
        {
            XDocument doc = XDocument.Load(xmlfile);
            var connectivity = doc.Root.Element("Connectivity");
            if (connectivity == null) { continue; }

            //Debug.Log("File: " + Path.GetFileName(xmlfile));


            IEnumerable<XElement> elements = connectivity.Elements();


            foreach (var field in connectivity.Elements())
            {
                IEnumerable<XAttribute> attributes = field.Attributes();

                if (!allConnections.ContainsKey(field.Name.LocalName)) { allConnections.Add(field.Name.LocalName, new Dictionary<string, string>()); }
                foreach (XAttribute attrib in attributes)
                {
                    if (!allConnections[field.Name.LocalName].ContainsKey(attrib.Name.LocalName))
                    {
                        allConnections[field.Name.LocalName].Add(attrib.Name.LocalName, attrib.Value);
                    }
                }
            }



        }
    }

    */
}
