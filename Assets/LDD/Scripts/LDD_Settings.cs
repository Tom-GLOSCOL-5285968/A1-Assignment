using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static LDD_DataFiles;

[UnityEditor.FilePath("ProjectSettings/LDD_Settings.asset", UnityEditor.FilePathAttribute.Location.ProjectFolder)]
public class LDD_Settings : ScriptableSingleton<LDD_Settings>
{
    [OnValueChanged("ValueChangedSaved")]
    public string piecesFilePath = "";

    [OnValueChanged("ValueChangedSaved")]
    public LDD_Colors colorsDef = null;

    [OnValueChanged("ValueChangedSaved")]
    public LDD_Groups groupsDef = null;

    [Space]

    [OnValueChanged("ValueChangedSaved")]
    public int physicsMeshSegments = 8;

    
    [PropertySpace, Button] public void Reload() => LDD_Main.Instance.PopulatePieces();

    [PropertySpace(10), DisplayAsString, HideLabel] public string __seperator1 = "";

    [FoldoutGroup("Debug Methods"), ShowInInspector, ReadOnly, DoNotSerialize] public Dictionary<int, PieceData> Pieces => LDD_Main.Instance.Pieces;
    [FoldoutGroup("Debug Methods")] [Button("Add Pieces From Folder")] public void TMP_AddPieces(string path) => LDD_DataFiles.LoadData(path, ref LDD_Main.Instance.Pieces);
    [FoldoutGroup("Debug Methods")] [Button("Save Pieces to File")] public void TMP_SaveFile(string file) => LDD_DataFiles.SaveData(file, ref LDD_Main.Instance.Pieces);
    [FoldoutGroup("Debug Methods")] [Button("Load Pieces From File")] public void TMP_LoadFile(string file) => LDD_DataFiles.LoadDataFromFile(file, ref LDD_Main.Instance.Pieces);
    [FoldoutGroup("Debug Methods")] [Button("Clear Pieces")] public void TMP_Clear(bool force) => Pieces.Clear();
    [FoldoutGroup("Debug Methods")] [Button("Main Enable")] public void MainEnable() => LDD_Main.Instance.OnEnable();
    [FoldoutGroup("Debug Methods")] public bool disableAutoPopulate = false;




    public void ValueChangedSaved()
    {
        Debug.Log("Saved");
        Save();
    }
    
    public void Save() { Save(false); }
}

static class LDD_SettingsProvider
{
    private static PropertyTree propertyTree;

    [SettingsProvider]
    public static SettingsProvider CreateSettingsProvider()
    {
        var provider = new SettingsProvider(
            "Project/Toms/LegoBuild",        // Path in Project Settings
            SettingsScope.Project)
        {
            label = "Lego Build",

            guiHandler = (searchContext) =>
            {
                if(propertyTree == null) { propertyTree = PropertyTree.Create(LDD_Settings.instance); }

                EditorGUI.indentLevel++;
                GUILayout.Space(10);

                EditorGUILayout.LabelField("Lego Build Settings", EditorStyles.boldLabel);
                propertyTree.Draw(false);
                //propertyTree.OnPropertyValueChanged += delegate { LDD_Settings.instance.Save(); };

                EditorGUI.indentLevel--;
            },

            keywords = new System.Collections.Generic.HashSet<string>(new[]
            {
                "My", "Package", "Example"
            })
        };

        return provider;
    }
}
