using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class MaterialsImport : OdinEditorWindow
{
    [Sirenix.OdinInspector.FilePath]
    public string xmlFile = "";

    [Sirenix.OdinInspector.FilePath]
    public string currentMaterialsXML = "";
    public string materialsAssets = "Assets/LDD/Materials";

    [MenuItem("Window/Tools/MaterialsImport")]
    public static void ShowWindow()
    {
        GetWindow<MaterialsImport>("Materials Import");
    }

    new void OnEnable()
    {
        
    }

    
    protected override void OnImGUI()
    {
        base.OnImGUI();
    }

    [Button]
    public void ImportMats()
    {
        XDocument doc = XDocument.Load(xmlFile);
        var materials = doc.Root.Elements("Material");
        var currentMaterials = XDocument.Load(currentMaterialsXML).Root.Elements("Material");

        List<int> currentIds = new List<int>();
        foreach(XElement node in currentMaterials) { currentIds.Add((int)node.Attribute("MatID")); }

        Debug.Log(currentIds.Count);

        foreach(XElement node in materials)
        {
            int id = (int?)node.Attribute("MatID") ?? 0;
            int r = (int?)node.Attribute("Red") ?? 0;
            int g = (int?)node.Attribute("Green") ?? 0;
            int b = (int?)node.Attribute("Blue") ?? 0;
            int a = (int?)node.Attribute("Alpha") ?? 0;
            string mType = (string)node.Attribute("MaterialType") ?? "";

            if(!currentIds.Contains(id)) { continue; }

            Color32 color = new Color32((byte)r, (byte)g, (byte)b, (byte)a);

            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            mat.name = mType + " " + id;
            
            switch(mType)
            {
                case "shinyPlastic":
                    mat.SetFloat("_Metallic", 0.313f);
                    mat.SetFloat("_Glossiness", 0.549f);
                    break;
                case "shinySteel":
                    mat.SetFloat("_Metallic", 0.6589999f);
                    mat.SetFloat("_Glossiness", 0.813f);
                    break;
            }

            AssetDatabase.CreateAsset(mat, materialsAssets + "/" + mat.name + ".mat");
        }
        

    }
}
