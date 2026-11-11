using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector;
using static Connectivity;
using Sirenix.OdinInspector.Editor;
using System.Linq;
using MessagePack.Unity;
using static LDD_DataFiles;
using System.IO;
using Sirenix.Utilities.Editor;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor.EditorTools;

public class LDD_Main : OdinEditorWindow
{
    public static LDD_Main Instance;
    

    [MenuItem("Window/LDD Pallete")]
    public static void ShowWindow()
    {
        GetWindow<LDD_Main>("LDD Pallete");
    }

    //[ShowInInspector]
    [HideInInspector]
    public Dictionary<int, PieceData> Pieces = new Dictionary<int, PieceData>();

    public new void OnEnable()
    {
        Instance = this;
        MessagePackInitializer.Init();

        if (Pieces.Count == 0) { PopulatePieces(true); }
        else if (Pieces.First().Value.mesh == null) { PopulatePieces(true); }

        LDD_Colors.materialPropBlocks = new LDD_Colors.ColorsCache(LDD_Settings.instance.colorsDef);

        LDD_UI.Enable();
        SceneView.duringSceneGui += LDD_Builder.OnSceneView;
        ToolManager.activeToolChanging += LDD_Builder.OnToolWillBeChanged;
        
        

        //SceneView.duringSceneGui += LDD_UI.OnSceneGUI;
    }
    
    protected override void OnImGUI()
    {
        LDD_UI.OnGUI(position);

        base.OnImGUI();
    }

    protected override void OnDisable()
    {
        FastDictionarySearch.CancelCurrentSearch();

        SceneView.duringSceneGui -= LDD_Builder.OnSceneView;
        ToolManager.activeToolChanging -= LDD_Builder.OnToolWillBeChanged;

        //SceneView.duringSceneGui -= LDD_UI.OnSceneGUI;
        base.OnDisable();
    }
    

    public void PopulatePieces(bool autoPopulate = true)
    {
        if(!File.Exists(LDD_Settings.instance.piecesFilePath)) { Debug.Log("Pieces Bank Path Invalid"); return; }
        if(autoPopulate && LDD_Settings.instance.disableAutoPopulate) { return; }

        if (Pieces == null) { Pieces = new Dictionary<int, PieceData>(); }

        Pieces.Clear();
        LoadDataFromFile(LDD_Settings.instance.piecesFilePath, ref Pieces);
    }
}

public static class FastDictionarySearch
{
    private static CancellationTokenSource _cts;
    private static readonly object _tokenLock = new object();

    /// <summary>
    /// Searches dictionary keys and CustomClass.Name on a background thread.
    /// Automatically cancels any ongoing search when a new search is initiated.
    /// </summary>
    public static async Task<List<int>> SearchAsync(Dictionary<int, PieceData> dictionary, string query)
    {
        // Cancel any pending search and create a fresh token
        CancellationToken token;
        lock (_tokenLock)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            token = _cts.Token;
        }

        if (dictionary == null || dictionary.Count == 0 || string.IsNullOrWhiteSpace(query))
            return new List<int>();

        try
        {
            return await Task.Run(() =>
            {
                var results = new List<int>();
                string trimmedQuery = query.Trim();

                // Direct O(1) integer check if query is a pure number
                bool isNumericQuery = int.TryParse(trimmedQuery, out int targetKey);

                foreach (var kvp in dictionary)
                {
                    // Exit immediately if superseded by a newer query
                    if (token.IsCancellationRequested)
                        return results;

                    int key = kvp.Key;
                    PieceData item = kvp.Value;

                    // 1. Key Match: Direct ID match or key string contains query
                    bool keyMatch = (isNumericQuery && key == targetKey) 
                                 || key.ToString().Contains(trimmedQuery);

                    if (keyMatch)
                    {
                        results.Add(key);
                        continue;
                    }

                    // 2. Name Match: Fast ordinal case-insensitive substring search
                    if (item?.meta.designname != null && item.meta.designname.IndexOf(trimmedQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        results.Add(key);
                    }
                }

                return results;
            }, token);
        }
        catch (OperationCanceledException)
        {
            // Return an empty list if cancelled
            return new List<int>();
        }
    }

    /// <summary>
    /// Call this when closing UI or shutting down to clean up pending tasks.
    /// </summary>
    public static void CancelCurrentSearch()
    {
        lock (_tokenLock)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }
    }
}
