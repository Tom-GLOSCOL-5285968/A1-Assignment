using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ColorTable", menuName = "Z_LDD/ColorDefinition", order = 200)]
public class LDD_Colors : SerializedScriptableObject
{
    //public Dictionary<string, int[]> palletes = new Dictionary<string, int[]>();
    public List<Pallete> palletes = new List<Pallete>();
    //public int[] custom

    [Space(20)]

    [ReadOnly, SerializeField] public Dictionary<int, ColorDef> colorsDef = new Dictionary<int, ColorDef>();
    [ReadOnly, SerializeField] public int[] colorsDefRarity = { };

    public struct ColorDef
    {
        public Color32 Color;
        public string Name;
        public string FamilyName;
        public string MaterialType;
        public int PartCount;
    }

    public class Pallete { public string name; public List<int> pallete; }

    public static ColorsCache materialPropBlocks;

    [Button]
    private void DebugStats()
    {
        List<string> colorTypes = new List<string>();
        foreach(KeyValuePair<int, ColorDef> colorDef in colorsDef)
        {
            if(colorTypes.Contains(colorDef.Value.MaterialType)) { continue; }
            else { colorTypes.Add(colorDef.Value.MaterialType); }
        }

        Debug.Log(string.Join(", ", colorTypes));
    }

    [Space(20)]
    public string colorFilePath;
    [Button] private void Populate() { Populate(colorFilePath); }
    public void Populate(string dataFile)
    {

        if (colorsDef == null) { colorsDef = new Dictionary<int, ColorDef>(); }
        colorsDef.Clear();

        XDocument doc = XDocument.Load(dataFile);

        List<string> headerStrings = new List<string>();

        var headerTitles = doc.Root.Element("thead").Element("tr").Elements("th");
        foreach (XElement element in headerTitles) { headerStrings.Add(element.Value); }

        var tableEntries = doc.Root.Element("tbody").Elements("tr");

        colorsDefRarity = new int[tableEntries.Count()];
        SortedDictionary<float, int> colorsDefRarityDict = new SortedDictionary<float, int>();


        int i = 0;
        foreach (XElement entryElement in tableEntries)
        {
            List<string> entryValues = new List<string>();
            foreach (XElement entryValue in entryElement.Elements("td")) { entryValues.Add(entryValue.Value); }

            int id = Int32.Parse(entryValues[headerStrings.IndexOf("ID")]);
            int partCount = Int32.Parse(entryValues[headerStrings.IndexOf("PartCount")]);
            char[] RGB = entryValues[headerStrings.IndexOf("RGB")].ToCharArray();

            if (colorsDef.ContainsKey(id) || RGB.Length == 0) { continue; }

            Debug.Log("ProcessingColor: " + id + " IndexI: " + i + " ColorHEX: " + string.Join(',', RGB));
            Debug.Log("colorByteR: " + ("" + RGB[0] + RGB[1]) + " ParseByte: " + byte.Parse("" + RGB[0] + RGB[1], System.Globalization.NumberStyles.HexNumber));

            Color32 color = new Color32(
                byte.Parse("" + RGB[0] + RGB[1], System.Globalization.NumberStyles.HexNumber),
                byte.Parse("" + RGB[2] + RGB[3], System.Globalization.NumberStyles.HexNumber),
                byte.Parse("" + RGB[4] + RGB[5], System.Globalization.NumberStyles.HexNumber),
                0xFF
            );

            colorsDef.Add(id, new ColorDef()
            {
                Color = color,
                Name = entryValues[headerStrings.IndexOf("Name")],
                FamilyName = entryValues[headerStrings.IndexOf("Family")],
                MaterialType = entryValues[headerStrings.IndexOf("Type")],
                PartCount = partCount
            });


            float rarityKey = partCount;
            while (colorsDefRarityDict.ContainsKey(rarityKey)) { rarityKey += 0.01f; }

            colorsDefRarityDict.Add(rarityKey, id);

            i++;
        }

        colorsDefRarity = colorsDefRarityDict.Values.ToArray().Reverse().ToArray();

        /*
        string[] csvLines = File.ReadAllLines(dataFile);

        for (int i = 0; i < csvLines.Length; i++)
        {
            string[] entry = csvLines[i].Split(',');

            int id = Int32.Parse(entry[0]);
            float r = float.Parse(entry[1]);
            float g = float.Parse(entry[2]);
            float b = float.Parse(entry[3]);
            string name = entry[4];

            colorsDef.Add(id, new ColorDef { color = new Color(r, g, b), name = name });
        }
        */

    }

    public class ColorsCache
    {
        private Dictionary<Color32, MaterialPropertyBlock> _cache;
        private LDD_Colors colorTable;


        public ColorsCache(LDD_Colors table)
        {
            _cache = new Dictionary<Color32, MaterialPropertyBlock>();
            colorTable = table;
        }

        public MaterialPropertyBlock this[Color32 color32]
        {
            get
            {
                //if(_cache.TryGetValue(color32, out MaterialPropertyBlock propertyBlock)) { return propertyBlock; }
                if(_cache.ContainsKey(color32)) { return _cache[color32]; }

                _cache[color32] = new MaterialPropertyBlock() {  };
                _cache[color32].SetColor("_BaseColor", color32);

                Debug.Log("Create Material Block");

                return _cache[color32];
            }
        }

        public MaterialPropertyBlock this[int color]
        {
            get
            {
                if(!colorTable.colorsDef.ContainsKey(color)) { return null; }
                if(_cache.ContainsKey(colorTable.colorsDef[color].Color)) { return _cache[colorTable.colorsDef[color].Color]; }

                _cache[colorTable.colorsDef[color].Color] = new MaterialPropertyBlock() {  };
                _cache[colorTable.colorsDef[color].Color].SetColor("_BaseColor", colorTable.colorsDef[color].Color);

                Debug.Log("Create Material Block");

                return _cache[colorTable.colorsDef[color].Color];
            }
        }


    }
}
