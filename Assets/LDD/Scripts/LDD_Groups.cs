using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using static LDD_DataFiles;

[CreateAssetMenu(fileName = "GroupsTable", menuName = "Z_LDD/GroupsDefinition", order = 200)]
public class LDD_Groups : SerializedScriptableObject
{
    [HideIf("loadedPieces")]
    //public List<Group> groups = new List<Group>();
    public Dictionary<int, Group> groups = new Dictionary<int, Group>();
    public List<int> groupsOrder = new List<int>() {
        201, 203, 202, 204, 205, 206, 207, 215, 217, 216,226, 277, 225, 265, 227, 240, 274, 292, 301, 315, 285, 287, 196, 218, 341, 353
    };

    private Dictionary<int, string> groupNamesSave = new Dictionary<int, string>()
    {
        { 201, "BRICKS" }, 
        { 203, "SPECIAL CIRCLES AND ANGLES" }, 
        { 202, "SPECIAL" }, 
        { 204, "BRICKS AND BEAMS" }, 
        { 205, "" }, 
        { 206, "" }, 
        { 207, "" }, 
        { 215, "" }, 
        { 217, "" }, 
        { 216, "" },
        { 226, "" }, 
        { 277, "" }, 
        { 225, "" }, 
        { 265, "" }, 
        { 227, "" }, 
        { 240, "" }, 
        { 274, "" }, 
        { 292, "" }, 
        { 301, "" }, 
        { 315, "" }, 
        { 285, "" }, 
        { 287, "" }, 
        { 196, "" }, 
        { 218, "" }, 
        { 341, "" }, 
        { 353, "" }
    };


    // UI VARS
    [NonSerialized] private Dictionary<int, bool> _groupFoldouts = new Dictionary<int, bool>();
    private static readonly Dictionary<int, int> MergeMap = new Dictionary<int, int>
    {
        // value="206"
        { 206, 206 }, { 208, 206 },
        // value="226"
        { 226, 226 }, { 235, 226 },
        // value="277"
        { 277, 277 }, { 281, 277 },
        // value="265"
        { 265, 265 }, { 266, 265 }, { 268, 265 }, { 366, 265 }, { 267, 265 }, { 368, 265 },
        // value="240"
        { 240, 240 }, { 241, 240 }, { 243, 240 }, { 245, 240 }, { 250, 240 }, { 252, 240 },
        { 242, 240 }, { 244, 240 }, { 246, 240 }, { 247, 240 }, { 249, 240 }, { 253, 240 },
        // value="274"
        { 228, 274 }, { 272, 274 }, { 273, 274 }, { 274, 274 }, { 275, 274 }, { 276, 274 },
        { 286, 274 }, { 291, 274 }, { 312, 274 }, { 376, 274 }, { 381, 274 },
        // value="292"
        { 292, 292 }, { 392, 292 },
        // value="285"
        { 285, 285 }, { 385, 285 }, { 302, 285 }, { 386, 285 }, { 311, 285 },
        { 320, 285 }, { 321, 285 }, { 372, 285 },
        // value="287"
        { 287, 287 }, { 387, 287 }, { 367, 287 }, { 388, 287 }, { 396, 287 },
        // value="196"
        { 196, 196 }, { 199, 196 }, { 255, 196 }, { 290, 196 }, { 391, 196 },
        // value="227"
        { 227, 227 }, { 236, 227 }, { 251, 227 }, { 259, 227 }, { 296, 227 }, { 359, 227 }, { 559, 227 },
        // value="341"
        { 341, 341 }, { 340, 341 },
        // value="353"
        { 353, 353 }, { 350, 353 }, { 351, 353 }, { 352, 353 },
        // value="301"
        { 301, 301 }, { 310, 301 },
    };


    // UI
    [Button]
    public void ProcessAllGroups()
    {
        foreach(Group group in groups.Values)
        {
            if(!groupNamesSave.ContainsKey(group.id)) { continue; }
            groupNamesSave[group.id] = group.name;
        }

        groups.Clear();
        foreach(KeyValuePair<int, PieceData> piece in LDD_Main.Instance.Pieces)
        {
            int groupID = Int32.Parse(piece.Value.meta.maingroupid);
            if(MergeMap.ContainsKey(groupID)) { groupID = MergeMap[groupID]; }

            //if(groupIcons.ContainsKey(groupID) && groupIcons[groupID] == null) { groupIcons[groupID] = Resources.Load<Texture2D>(groupID + "_0"); }

            if(!groups.ContainsKey(groupID)) { groups.Add(groupID, new LDD_Groups.Group { pieces = new List<int>() }); }
            if(!groups[groupID].pieces.Contains(piece.Key)) { groups[groupID].pieces.Add(piece.Key); }
        }


        foreach (int key in groups.Keys.ToList())
        {
            groups[key] = new LDD_Groups.Group()
            {
                name = groupsOrder.Contains(key) ? groupNamesSave[key] : "",
                pieces = groups[key].pieces
                    .OrderBy(id =>
                    {
                        if (!LDD_Main.Instance.Pieces.TryGetValue(id, out PieceData pd)) return id.ToString();
                        float sortVal = CalculateMeshVolume(pd.mesh);
                        return sortVal.ToString("00000.000");// + " - " + pd.meta.designname;
                    })
                    .ToList(),
                id = key,
                _groupButtonTextures = !groupsOrder.Contains(key) ? (null, null, null) : (Resources.Load<Texture2D>("Textures/" + key + "_0"), Resources.Load<Texture2D>("Textures/" + key + "_1"), Resources.Load<Texture2D>("Textures/" + key + "_2"))
            };
        }
        
    }

    static float CalculateMeshVolume(Mesh mesh)
    {
        float volume = 0f;
        float height = 0f;
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v0 = vertices[triangles[i]];
            Vector3 v1 = vertices[triangles[i + 1]];
            Vector3 v2 = vertices[triangles[i + 2]];

            volume += SignedVolumeOfTriangle(v0, v1, v2);
        }

        float maxVertY = float.MinValue;
        float minVertY = float.MaxValue;
        foreach(Vector3 vert in vertices) { if(vert.y > maxVertY) { maxVertY = vert.y; } if(vert.y < minVertY) { minVertY = vert.y; } }

        height = Mathf.Abs(maxVertY) + Mathf.Abs(minVertY);

        return Mathf.Abs(volume) + (height * 100);
    }

    static float SignedVolumeOfTriangle(Vector3 v0, Vector3 v1, Vector3 v2)
    {
        return Vector3.Dot(v0, Vector3.Cross(v1, v2)) / 6f;
    }

    [Button]
    public void ClearGroups()
    {
        foreach(Group group in groups.Values)
        {
            if(!groupNamesSave.ContainsKey(group.id)) { continue; }
            groupNamesSave[group.id] = group.name;
        }

        groups.Clear();
        _groupFoldouts.Clear();
    }

    [OnInspectorGUI]
    private void DrawPieceGroups()
    {
        if (groups.Count == 0) { return; }

        float groupIconSize = 48f;
        float pieceThumbSize = 64f;

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Piece Groups", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        foreach (KeyValuePair<int, LDD_Groups.Group> kvp in groups)
        {
            int mainGroupID = kvp.Key;
            int totalPieces = kvp.Value.pieces.Count;

            if (!_groupFoldouts.ContainsKey(mainGroupID))
                _groupFoldouts[mainGroupID] = false;

            // Header drawn once per mainGroupID
            GUILayout.BeginHorizontal();
            
            if(GUILayout.Button("", kvp.Value.GroupButtonStyle, GUILayout.Width(groupIconSize), GUILayout.Height(groupIconSize)))
            {
                _groupFoldouts[mainGroupID] = !_groupFoldouts[mainGroupID];
            }

            _groupFoldouts[mainGroupID] = EditorGUILayout.Foldout(
                _groupFoldouts[mainGroupID],
                $"{mainGroupID}  ({totalPieces} pieces)",
                true,
                EditorStyles.foldoutHeader
            );
            GUILayout.EndHorizontal();

            if (!_groupFoldouts[mainGroupID]) continue;

            int cols = Mathf.Max(1, (int)((EditorGUIUtility.currentViewWidth - 64) / (pieceThumbSize + 4)));
            
            List<int> pieces = kvp.Value.pieces;
            int col = 0;
            GUILayout.BeginHorizontal();
            GUILayout.Space(32);

            for (int i = 0; i < pieces.Count; i++)
            {
                int pieceID = pieces[i];

                if (col > 0 && col % cols == 0)
                {
                    GUILayout.EndHorizontal();
                    GUILayout.BeginHorizontal();
                    GUILayout.Space(32);
                }

                Rect cellRect = GUILayoutUtility.GetRect(pieceThumbSize, pieceThumbSize,
                    GUILayout.Width(pieceThumbSize), GUILayout.Height(pieceThumbSize));

                Texture2D thumb = null;
                string tooltip = "";
                if (LDD_Main.Instance?.Pieces != null &&
                    LDD_Main.Instance.Pieces.TryGetValue(pieceID, out PieceData pd))
                {
                    thumb = pd.thumbnail;

                    //tooltip = pd.connections.Count.ToString("000") + " - " + pd.meta.designname;
                    tooltip = pd.meta.designname + $"\n({pieceID})";

                }

                GUIContent content = thumb != null
                    ? new GUIContent(thumb, tooltip)
                    : new GUIContent($"{pieceID}", tooltip);

                if (thumb != null)
                {
                    GUI.Label(cellRect, content);
                    //if(GUI.Button(cellRect, content, GUI.skin.label))
                }
                else
                {
                    GUI.Box(cellRect, content);
                }

                col++;
            }

            GUILayout.EndHorizontal();
            

            EditorGUILayout.Space(4);
        }
    }

    public class Group
    {
        public string name;
        public List<int> pieces;
        public int id;

        [HideInInspector] public (Texture2D, Texture2D, Texture2D) _groupButtonTextures = (null, null, null);

        [HideInInspector, NonSerialized] private GUIStyle _groupbuttonstyle = null;
        [HideInInspector, NonSerialized] private GUIStyle _groupbuttonstylestatic = null;
        
        [HideInInspector]
        public GUIStyle GroupButtonStyle
        {
            get
            {
                if (_groupbuttonstyle != null) { return _groupbuttonstyle; }
                _groupbuttonstyle = new GUIStyle(GUI.skin.button);

                if (_groupButtonTextures == (null, null, null)) { return _groupbuttonstyle; }
                _groupbuttonstyle.normal.background = _groupButtonTextures.Item1;
                _groupbuttonstyle.hover.background = _groupButtonTextures.Item2;
                _groupbuttonstyle.active.background = _groupButtonTextures.Item3;

                return _groupbuttonstyle;
                
            }
        }

        [HideInInspector]
        public GUIStyle GroupButtonStyleStatic
        {
            get
            {
                if (_groupbuttonstylestatic != null) { return _groupbuttonstylestatic; }
                _groupbuttonstylestatic = new GUIStyle(GUI.skin.button);

                if (_groupButtonTextures == (null, null, null)) { return _groupbuttonstylestatic; }

                _groupbuttonstylestatic.normal.background = _groupButtonTextures.Item1;

                return _groupbuttonstylestatic;
            }
        }
    }

    private bool loadedPieces() => (LDD_Main.Instance.Pieces == null || LDD_Main.Instance.Pieces.Count == 0 || LDD_Main.Instance.Pieces.First().Value.mesh == null);
}
