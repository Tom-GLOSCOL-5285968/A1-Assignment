using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor.Internal;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEditor.Toolbars;
using UnityEngine;

public class LDD_UI
{
    private static GUIStyle labelStyle;
    private static GUIStyle LabelStyle
    {
        get
        {
            if (labelStyle == null) { labelStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, fontSize = 16 }; }
            return labelStyle;
        }
    }

    private static GUIStyle buttonStyle;
    private static GUIStyle ButtonStyle
    {
        get
        {
            if (buttonStyle == null) { buttonStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold }; }
            return buttonStyle;
        }
    }

    private static (GUIStyle left, GUIStyle mid, GUIStyle right) toolbarButtons;
    private static (GUIStyle left, GUIStyle mid, GUIStyle right) ToolbarButtons
    {
        get
        {
            if (toolbarButtons.left == null || toolbarButtons.mid == null || toolbarButtons.right == null)
            {
                GUIStyle sty = new GUIStyle();
                GUISkin skin = EditorGUIUtility.GetBuiltinSkin(EditorSkin.Inspector);

                toolbarButtons = (new GUIStyle(skin.FindStyle("ButtonLeft")), new GUIStyle(skin.FindStyle("ButtonMid")), new GUIStyle(skin.FindStyle("ButtonRight")));

                toolbarButtons.left.normal = sty.normal;
                toolbarButtons.left.hover = sty.hover;
                toolbarButtons.left.active = sty.active;
                toolbarButtons.left.focused = sty.focused;
                toolbarButtons.left.padding = new RectOffset(3, 3, 3, 3);

                toolbarButtons.mid.normal = sty.normal;
                toolbarButtons.mid.hover = sty.hover;
                toolbarButtons.mid.active = sty.active;
                toolbarButtons.mid.focused = sty.focused;
                toolbarButtons.mid.padding = new RectOffset(3, 3, 3, 3);

                toolbarButtons.right.normal = sty.normal;
                toolbarButtons.right.hover = sty.hover;
                toolbarButtons.right.active = sty.active;
                toolbarButtons.right.focused = sty.focused;
                toolbarButtons.right.padding = new RectOffset(2, 2, 2, 2);
            }
            return toolbarButtons;
        }
    }

    private static GUIStyle boxIcon;
    private static GUIStyle BoxIcon
    {
        get
        {
            if(boxIcon == null)
            {
                boxIcon = new GUIStyle(GUIStyle.none);
                boxIcon.alignment = TextAnchor.MiddleCenter;
            }
            return boxIcon;
        }
    }

    private static GUIStyle noneCentered;
    private static GUIStyle NoneCentered
    {
        get
        {
            if(noneCentered == null)
            {
                noneCentered = new GUIStyle(GUIStyle.none);
                noneCentered.alignment = TextAnchor.MiddleCenter;
                noneCentered.normal.textColor = new Color32(0xD2, 0xD2, 0xD2, 0xFF);
            }
            return noneCentered;
        }
    }

    // Save vars

    private static bool _firstSwatchSelected;
    private static bool firstSwatchSelected {
        get => _firstSwatchSelected;
        set { EditorPrefs.SetBool("LDD.firstSwatchSelected", value); _firstSwatchSelected = value; }
    }

    private static int _firstSwatchColor;
    private static int firstSwatchColor {
        get => _firstSwatchColor;
        set { EditorPrefs.SetInt("LDD.firstSwatchColor", value); _firstSwatchColor = value; }
    }

    private static int _secondSwatchColor;
    private static int secondSwatchColor {
        get => _secondSwatchColor;
        set { EditorPrefs.SetInt("LDD.secondSwatchColor", value); _secondSwatchColor = value;  }
    }

    private static List<int> _expandedGroups = new List<int>();
    private static List<int> expandedGroups {
        get { EditorPrefs.SetString("LDD.expandedGroups", string.Join(' ', _expandedGroups)); return _expandedGroups; }
        set { EditorPrefs.SetString("LDD.expandedGroups", string.Join(' ', value)); _expandedGroups = value; }
    }

    private static float _itemSize;
    private static float itemSize {
        get => _itemSize;
        set { EditorPrefs.SetFloat("LDD.itemSize", value); _itemSize = value; }
    }

    private static Vector2 _scrollPos;
    private static Vector2 scrollPos {
        get => _scrollPos;
        set { EditorPrefs.SetFloat("LDD.scrollPos", value.y); _scrollPos = value; }
    }

    private static GUIContent[] icons;
    private static Texture2D[] foldoutIcon;
    
    private static int _toolselectIndex = -1;    
    public static int ToolselectIndex
    {
        set
        {
            if(_toolselectIndex != value) { OnSwitchTab(_toolselectIndex, value); }
            _toolselectIndex = value;
        }
        get
        {
            return _toolselectIndex;
        }
    }

    public static int ActiveSwatchColor => _firstSwatchSelected ? _firstSwatchColor : _secondSwatchColor;
    
    private static string hoveredPiecePath = "";
    private static int toolbarButtonsCount = 4;

    private static bool isColorWindowOpen = false;
    public static bool usedOutsideElementColorWindow = false;
    private static ColorPickerPopup currentPickerPopup = null;

    private static string searchText;
    private static List<int> searchedPieces = new List<int>();

    public static void Enable()
    {
        firstSwatchSelected = EditorPrefs.GetBool("LDD.firstSwatchSelected", true);
        firstSwatchColor = EditorPrefs.GetInt("LDD.firstSwatchColor", 1);
        secondSwatchColor = EditorPrefs.GetInt("LDD.secondSwatchColor", 26);
        try { expandedGroups = EditorPrefs.GetString("LDD.expandedGroups", "").Split(' ').Select(x => Int32.Parse(x)).ToList(); } catch { _expandedGroups = new List<int>(); }
        itemSize = EditorPrefs.GetFloat("LDD.itemSize", 66);
        scrollPos = new Vector2(0, EditorPrefs.GetFloat("LDD.scrollPos", 0));

        icons = new GUIContent[]
        {
            new GUIContent(EditorGUIUtility.IconContent("d_Grid.Default@2x").image),
            new GUIContent(EditorIcons.Move.Raw),
            new GUIContent(EditorIcons.Refresh.Raw),
            new GUIContent(EditorGUIUtility.IconContent("d_Grid.PaintTool@2x").image),
        };

        foldoutIcon = new Texture2D[2]
        {
            Resources.Load<Texture2D>("Textures/Close_Group"),
            Resources.Load<Texture2D>("Textures/Expand_Group"),
        };
    }

    private static void UpdateSearch()
    {
        searchedPieces.Clear();
        scrollPosSearch = Vector2.zero;
        if(string.IsNullOrWhiteSpace(searchText)) { return; }

        //Debug.Log("Starting Search of pieces: " + searchedPieces.Count);

        Task.Run(async () =>
        {
            searchedPieces = await FastDictionarySearch.SearchAsync(LDD_Main.Instance.Pieces, searchText);
            //Debug.Log("Searched Pieces: " + searchedPieces.Count);
        });

        
    }

    private static void OnHoverItem(Event e, int pieceID)
    {
        if(ToolselectIndex != 0) { return; }
        if(e.type == EventType.MouseDrag)
        {
            DragAndDrop.PrepareStartDrag();
            DragAndDrop.SetGenericData("CustomPieceDrag", pieceID);
            
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            DragAndDrop.StartDrag("Piece Drag");
            e.Use();
        }

        //if(e.type == EventType.MouseDown) { LDD_Builder.DraggingPiece = LDD_Main.Instance.Pieces[pieceID]; Debug.Log("Dragging Piece Set"); }
    }

    private static void OnSwitchTab(int wasIndex, int nowIndex)
    {
        //if(wasIndex == 0) { LDD_Builder.DraggingPiece = null; }
        if(wasIndex == 0)
        {
            DragAndDrop.PrepareStartDrag(); // Clears all custom generic data and object references
            DragAndDrop.visualMode = DragAndDropVisualMode.None;
            
            SceneView.RepaintAll();
        }
        //Debug.Log("OnSwitchTab");

        switch(nowIndex)
        {
            case 0:
                if(ToolManager.activeToolType != typeof(PlaceTool)) {
                    ToolManager.SetActiveTool<PlaceTool>();
                }
                
                break;
            case 1:
                if(ToolManager.activeToolType != typeof(MoveTool)) {
                    ToolManager.SetActiveTool<MoveTool>();
                }
                break;
            case 2:
                if(ToolManager.activeToolType != typeof(PivotTool)) {
                    ToolManager.SetActiveTool<PivotTool>();
                }
                break;
            case 3:
                if(ToolManager.activeToolType != typeof(PaintTool)) {
                    ToolManager.SetActiveTool<PaintTool>();
                }
                break;
        }

        if(nowIndex == -1 && LDD_Builder.activeToolBefore != null) { Debug.Log("Seting active tool: " + LDD_Builder.activeToolBefore.Name); Task.Run(async () => { await Task.Yield(); ToolManager.SetActiveTool(LDD_Builder.activeToolBefore); }); ToolManager.RefreshAvailableTools(); }
    }

    public static void OnGUI(Rect position)
    {
        Event e = Event.current;
        bool searchHadFocus = GUI.GetNameOfFocusedControl() == "SearchField"; 

        if (LDD_Main.Instance.Pieces == null || LDD_Main.Instance.Pieces.Count == 0 || LDD_Main.Instance.Pieces.First().Value.mesh == null)
        {
            GUI.Label(new Rect(-(150 / 2) + (position.width / 2), (-(25 / 2) + (position.height / 2)) - 15, 150, 25), "Pieces List Empty", LabelStyle);

            if (GUI.Button(new Rect(-(100 / 2) + (position.width / 2), (-(25 / 2) + (position.height / 2)) + 15, 100, 25), "Load Pieces"))
            {
                LDD_Main.Instance.PopulatePieces();
            }
            return;
        }

        Rect colorSwatchRect = new Rect(15, 35, 80, 25);
        Rect bottomPanelRect = new Rect(0, position.height - 20, position.width, 20);

        // Main Peices Pallete

        if (LDD_Settings.instance.groupsDef != null)
        {
            
            Rect fullRect = new Rect(0, colorSwatchRect.y + colorSwatchRect.height + 6 + 3, position.width, position.height - bottomPanelRect.height - (colorSwatchRect.y + colorSwatchRect.height + 6 + 3));
            float itemPadding = itemSize * itemPaddingRatio;

            float cumliatveWidth = outsideOffset.x;
            int itemsPerRow = 0;
            for (int i = 0; i < LDD_Main.Instance.Pieces.Count; i++)
            {
                cumliatveWidth += itemSize + itemPadding;

                if((cumliatveWidth - itemPadding) > position.width - 13) { break; }
                itemsPerRow++;
            }

            string tooltipText = "";

            
            if(!string.IsNullOrWhiteSpace(searchText))
            {
                int totalItems = searchedPieces.Count;

                int rowsNumber = Mathf.CeilToInt((float)totalItems / (float)itemsPerRow);
                float contentHeight = ((outsideOffset.y * 2) + ((itemSize + itemPadding) * rowsNumber)) - itemPadding;

                Vector2 mousePos = e.mousePosition;

                scrollPosSearch = GUI.BeginScrollView(fullRect, scrollPosSearch, new Rect(0, 0, position.width - 13, contentHeight), false, true);

                //SirenixEditorGUI.DrawSolidRect(new Rect(0, 0, position.width - 13, contentHeight), new Color(0, 0, 0, 0.5f));
                

                

                
                float xOffset = outsideOffset.x;
                float yOffset = outsideOffset.y;

                int item = 0;
                hoveredPiecePath = "";

                
                for (int i = 0; i < searchedPieces.Count; i++)
                {
                    int pieceID = searchedPieces[i];
                    Rect itemRect = new Rect(xOffset, yOffset, itemSize, itemSize);

                    //SirenixEditorGUI.DrawSolidRect(new Rect(xOffset, yOffset, itemSize, itemSize), Color.black);
                    GUI.DrawTexture(itemRect, LDD_Main.Instance.Pieces[pieceID].thumbnail);
                    //GUI.Label(itemRect, new GUIContent("", LDD_Main.Instance.Pieces[pieceID].meta.designname));

                    

                    
                    if(e.IsMouseOver(itemRect) && fullRect.Contains(mousePos)) {
                        tooltipText = LDD_Main.Instance.Pieces[pieceID].meta.designname;

                        hoveredPiecePath = $"{LDD_Main.Instance.Pieces[pieceID].meta.maingroupname}/{LDD_Main.Instance.Pieces[pieceID].meta.designname} ({LDD_Main.Instance.Pieces[pieceID].meta.aliases.Split(';')[0]})";

                        OnHoverItem(e, pieceID);
                    }
                    

                    

                    xOffset += itemSize + itemPadding;

                    if ((item + 1) % itemsPerRow == 0 && item != 0) { xOffset = outsideOffset.x; yOffset += itemSize + itemPadding; }

                    item++;
                }
                
                

                if(tooltipText != "" && !isColorWindowOpen)
                {
                    GUIContent content = new GUIContent(tooltipText);
                    Vector2 size = GUI.skin.box.CalcSize(content);
                    Vector2 offset = new Vector2(-(size.x / 2) + 1, (size.y / 2) + 1);

                    GUI.depth = 0;

                    SirenixEditorGUI.DrawSolidRect(new Rect((e.mousePosition.x - 2) + offset.x, (e.mousePosition.y - 1) + offset.y, size.x + 2, size.y + 2), new Color32(0x37, 0x37, 0x37, 0xFF));
                    GUI.Box(new Rect(e.mousePosition + offset, size), content, NoneCentered);
                    SirenixEditorGUI.DrawBorders(new Rect((e.mousePosition.x - 3) + offset.x, (e.mousePosition.y - 2) + offset.y, size.x + 4, size.y + 4), 1, new Color32(0x19, 0x19, 0x19, 0xFF));
                }

                GUI.EndScrollView();
            }
            else
            {
                int totalItems = 0;
                //foreach(KeyValuePair<int, LDD_Groups.Group> group in LDD_Settings.instance.groupsDef.groups)
                foreach(int groupKey in LDD_Settings.instance.groupsDef.groupsOrder)
                {
                    totalItems++; // add group element
                    if(expandedGroups.Contains(groupKey)) { totalItems += LDD_Settings.instance.groupsDef.groups[groupKey].pieces.Count; }
                }

                int rowsNumber = Mathf.CeilToInt((float)totalItems / (float)itemsPerRow);
                float contentHeight = ((outsideOffset.y * 2) + ((itemSize + itemPadding) * rowsNumber)) - itemPadding;

                

                Vector2 mousePos = e.mousePosition;

                scrollPos = GUI.BeginScrollView(fullRect, scrollPos, new Rect(0, 0, position.width - 13, contentHeight), false, true);

                //SirenixEditorGUI.DrawSolidRect(new Rect(0, 0, position.width - 13, contentHeight), new Color(0, 0, 0, 0.5f));
                

                
                float xOffset = outsideOffset.x;
                float yOffset = outsideOffset.y;

                int item = 0;
                hoveredPiecePath = "";

                //foreach(KeyValuePair<int, LDD_Groups.Group> group in LDD_Settings.instance.groupsDef.groups)
                foreach(int groupKey in LDD_Settings.instance.groupsDef.groupsOrder)
                {

                    {
                        //SirenixEditorGUI.DrawSolidRect(new Rect(xOffset, yOffset, itemSize, itemSize), Color.cyan);
                        if(isColorWindowOpen)
                        {
                            GUI.Box(new Rect(xOffset, yOffset, itemSize, itemSize), GUIContent.none, LDD_Settings.instance.groupsDef.groups[groupKey].GroupButtonStyleStatic);
                            GUI.DrawTexture(new Rect((xOffset + itemSize) - (itemSize * 0.28f) - (itemSize * 0.06f), (yOffset + itemSize) - (itemSize * 0.28f) - (itemSize * 0.06f), itemSize * 0.28f, itemSize * 0.28f), foldoutIcon[expandedGroups.Contains(groupKey) ? 0 : 1]);
                        }
                        else
                        {
                            //SirenixEditorGUI.DrawSolidRect(new Rect(xOffset, yOffset, itemSize, itemSize), Color.black);

                            if(GUI.Button(new Rect(xOffset, yOffset, itemSize, itemSize), GUIContent.none, LDD_Settings.instance.groupsDef.groups[groupKey].GroupButtonStyle))
                            {
                                if(expandedGroups.Contains(groupKey)) { expandedGroups.Remove(groupKey); }
                                else if(!expandedGroups.Contains(groupKey)) { expandedGroups.Add(groupKey); }
                            }

                            GUI.DrawTexture(new Rect((xOffset + itemSize) - (itemSize * 0.28f) - (itemSize * 0.06f), (yOffset + itemSize) - (itemSize * 0.28f) - (itemSize * 0.06f), itemSize * 0.28f, itemSize * 0.28f), foldoutIcon[expandedGroups.Contains(groupKey) ? 0 : 1]);
                        }

                        

                        xOffset += itemSize + itemPadding;

                        if ((item + 1) % itemsPerRow == 0 && item != 0) { xOffset = outsideOffset.x; yOffset += itemSize + itemPadding; }

                        item++;
                    }

                    if(expandedGroups.Contains(groupKey))
                    {
                        for (int i = 0; i < LDD_Settings.instance.groupsDef.groups[groupKey].pieces.Count; i++)
                        {
                            int pieceID = LDD_Settings.instance.groupsDef.groups[groupKey].pieces[i];
                            Rect itemRect = new Rect(xOffset, yOffset, itemSize, itemSize);

                            //SirenixEditorGUI.DrawSolidRect(new Rect(xOffset, yOffset, itemSize, itemSize), Color.black);
                            GUI.DrawTexture(itemRect, LDD_Main.Instance.Pieces[pieceID].thumbnail);
                            //GUI.Label(itemRect, new GUIContent("", LDD_Main.Instance.Pieces[pieceID].meta.designname));


                            if (e.IsMouseOver(itemRect) && fullRect.Contains(mousePos))
                            {
                                tooltipText = LDD_Main.Instance.Pieces[pieceID].meta.designname;

                                hoveredPiecePath = $"{LDD_Settings.instance.groupsDef.groups[groupKey].name}/{LDD_Main.Instance.Pieces[pieceID].meta.designname} ({LDD_Main.Instance.Pieces[pieceID].meta.aliases.Split(';')[0]})";
                                
                                OnHoverItem(e, pieceID);
                            }
                            

                            

                            xOffset += itemSize + itemPadding;

                            if ((item + 1) % itemsPerRow == 0 && item != 0) { xOffset = outsideOffset.x; yOffset += itemSize + itemPadding; }

                            item++;
                        }
                    }
                }

                if(tooltipText != "" && !isColorWindowOpen)
                {
                    GUIContent content = new GUIContent(tooltipText);
                    Vector2 size = GUI.skin.box.CalcSize(content);
                    Vector2 offset = new Vector2(-(size.x / 2) + 1, (size.y / 2) + 1);

                    GUI.depth = 0;

                    SirenixEditorGUI.DrawSolidRect(new Rect((e.mousePosition.x - 2) + offset.x, (e.mousePosition.y - 1) + offset.y, size.x + 2, size.y + 2), new Color32(0x37, 0x37, 0x37, 0xFF));
                    GUI.Box(new Rect(e.mousePosition + offset, size), content, NoneCentered);
                    SirenixEditorGUI.DrawBorders(new Rect((e.mousePosition.x - 3) + offset.x, (e.mousePosition.y - 2) + offset.y, size.x + 4, size.y + 4), 1, new Color32(0x19, 0x19, 0x19, 0xFF));
                }

                GUI.EndScrollView();
            }



            
        }



        // ----



        // Toolbar
        Rect toolbarRect = new Rect((position.width / 2) - (150 / 2), 5, 150, 22); // 225

        bool selected = false;
        for (int i = 0; i < toolbarButtonsCount; i++)
        {
            GUIStyle sty = ToolbarButtons.mid;
            if(i == 0) { sty = ToolbarButtons.left; } else if(i == toolbarButtonsCount - 1) { sty = ToolbarButtons.right; }

            Rect rect = new Rect(toolbarRect.x + ((toolbarRect.width / toolbarButtonsCount) * i), toolbarRect.y, toolbarRect.width / toolbarButtonsCount, toolbarRect.height);
            if(GUI.Toggle(rect, i == ToolselectIndex, icons[i], sty))
            {
                ToolselectIndex = i;
                selected = true;

            }
        }
        if(selected == false) { ToolselectIndex = -1; }

        // Seperator
        SirenixEditorGUI.DrawHorizontalLineSeperator(3, colorSwatchRect.y + colorSwatchRect.height + 6, position.width - (3 * 2));

        // Color Window
        DrawColorWindow(e, colorSwatchRect);

        // Swatches
        Rect swatchRect1 = new Rect(colorSwatchRect.x, colorSwatchRect.y, colorSwatchRect.width / 2, colorSwatchRect.height);
        Rect swatchRect2 = new Rect(colorSwatchRect.x + (colorSwatchRect.width / 2), colorSwatchRect.y, colorSwatchRect.width / 2, colorSwatchRect.height);

        SirenixEditorGUI.DrawRoundRect(swatchRect1, LDD_Settings.instance.colorsDef.colorsDef[firstSwatchColor].Color, 5, 0, 5, 0);
        SirenixEditorGUI.DrawRoundRect(swatchRect2, LDD_Settings.instance.colorsDef.colorsDef[secondSwatchColor].Color, 0, 5, 0, 5);

        if(e.type == EventType.MouseDown && e.button == 0)
        {
            if(e.IsMouseOver(swatchRect1)) { firstSwatchSelected = true; }
            else if(e.IsMouseOver(swatchRect2)) { firstSwatchSelected = false; }
        }

        SirenixEditorGUI.DrawRoundRect(colorSwatchRect, new Color(0, 0, 0, 0), 5, Color.black, 1);
        if(firstSwatchSelected) { SirenixEditorGUI.DrawRoundRect(swatchRect1, new Color(0, 0, 0, 0), 5, 0, 5, 0, Color.white, 1); }
        else { SirenixEditorGUI.DrawRoundRect(swatchRect2, new Color(0, 0, 0, 0), 0, 5, 0, 5, Color.white, 1); }

        
        // Search Field
        Rect searchBarRect = new Rect(position.width - 200 - 0, (colorSwatchRect.y + (colorSwatchRect.height / 2)) - 9, 200, 12);
        
        EditorGUI.BeginChangeCheck();
        searchText = SirenixEditorGUI.SearchField(searchBarRect, searchText, false, "SearchField");
        if (EditorGUI.EndChangeCheck()) { UpdateSearch(); }

        // Bottom Panel
        SirenixEditorGUI.DrawSolidRect(new Rect(bottomPanelRect.x, bottomPanelRect.y, bottomPanelRect.width, 1), new Color32(0x59, 0x59, 0x59, 0xFF));
        EditorGUI.LabelField(new Rect(bottomPanelRect.x + 3, bottomPanelRect.y, bottomPanelRect.width, bottomPanelRect.height), hoveredPiecePath);

        Rect horizSliderRect = new Rect(bottomPanelRect.width - 3 - 70, bottomPanelRect.y, 70, bottomPanelRect.height);
        itemSize = GUI.HorizontalSlider(horizSliderRect, itemSize, 40, 125);
        GUI.Label(horizSliderRect, new GUIContent("", "" + itemSize));

        if (searchHadFocus) GUI.FocusControl("SearchField");
    }

    private static Vector2 outsideOffset = new Vector2(15, 15);
    private static float itemPaddingRatio = 0.2f;
    private static Vector2 scrollPosSearch = Vector2.zero;

    private static void DrawColorWindow(Event e, Rect colorSwatchRect)
    {
        float materialItemsPerRow = 12;
        float materialItemsSize = 22;
        float materialItemsPadding = 2;

        //float windowWidth = 3 + 3 + (materialItemsPerRow * materialItemsSize) + ((materialItemsPerRow - 1) * materialItemsPadding);
        float windowWidth = 3 + materialItemsPadding + ((materialItemsPerRow - 1) * (materialItemsSize + materialItemsPadding)) + materialItemsSize + materialItemsPadding + 3;

        float totalContentHeight = 40f; // top area before palettes start
        if (LDD_Settings.instance.colorsDef != null)
        {
            foreach (LDD_Colors.Pallete colorPallete in LDD_Settings.instance.colorsDef.palletes)
            {
                if (colorPallete.pallete == null) { colorPallete.pallete = new List<int>(); }

                int rows = Mathf.CeilToInt(colorPallete.pallete.Count / materialItemsPerRow);
                rows = (colorPallete.pallete.Count % materialItemsPerRow == 0) ? rows + 1 : rows;

                float heightOffset = (rows - 1) * (materialItemsSize + materialItemsPadding);
                totalContentHeight += 50 + heightOffset;
            }
        }
        totalContentHeight += 10 + 20; // bottom padding


        Rect colorWindowRect = new Rect(colorSwatchRect.x - 5, colorSwatchRect.y - 5, windowWidth, totalContentHeight);
        float hoverPaddingX = 10;
        float hoverPaddingY = 10;

        bool mouseOverSwatch = e.IsMouseOver(colorSwatchRect);
        bool mouseOverColorWindow = e.IsMouseOver(new Rect(colorWindowRect.x - hoverPaddingX, colorWindowRect.y - hoverPaddingY, colorWindowRect.width + (hoverPaddingX * 2), colorWindowRect.height + (hoverPaddingY * 2)));



        if (mouseOverSwatch) { isColorWindowOpen = true; }

        if (mouseOverColorWindow && isColorWindowOpen && usedOutsideElementColorWindow == true) { usedOutsideElementColorWindow = false; }
        //Debug.Log("pickerPopupUsed: " + usedPickerPopup);

        bool pickerClosed = currentPickerPopup == null ? true : currentPickerPopup.isClosed;

        if (!mouseOverSwatch && !mouseOverColorWindow && e.type == EventType.MouseMove && usedOutsideElementColorWindow == false && pickerClosed) { isColorWindowOpen = false; currentPickerPopup?.editorWindow.Close(); }

        if (isColorWindowOpen)
        {
            SirenixEditorGUI.DrawSolidRect(colorWindowRect, new Color32(0x3C, 0x3C, 0x3C, 0xFF));
            SirenixEditorGUI.DrawBorders(colorWindowRect, 1);


            GUI.Box(
                new Rect((colorWindowRect.x + colorWindowRect.width) - colorSwatchRect.height - 5, (colorWindowRect.y + 5) - 1, colorSwatchRect.height, colorSwatchRect.height),
                EditorGUIUtility.IconContent("EyeDropper.Large"),
                BoxIcon
            );

            //SirenixEditorGUI.DrawHorizontalLineSeperator(10, colorSwatchRect.y + colorSwatchRect.height + 6, position.width - (10 * 2));
            //SirenixEditorGUI.DrawRoundRect(new Rect(colorWindowRect.x + 3, colorWindowRect.y + 35, colorWindowRect.width - 6, 2), Color.gray, 2);

            if (LDD_Settings.instance.colorsDef != null)
            {
                float yOffset = 0;
                bool mouseOverTextField = false;

                int removeID = -1;

                foreach (LDD_Colors.Pallete colorPallete in LDD_Settings.instance.colorsDef.palletes)
                {
                    //SirenixEditorGUI.DrawSolidRect(new Rect(colorWindowRect.x + 3, colorWindowRect.y + 40 + yOffset + 22, colorWindowRect.width - 6, 22 + 2 + 2), Color.black);

                    int rows = Mathf.CeilToInt(colorPallete.pallete.Count / materialItemsPerRow);
                    rows = (colorPallete.pallete.Count % materialItemsPerRow == 0) ? rows + 1 : rows;

                    float heightOffset = (rows - 1) * (materialItemsSize + materialItemsPadding);

                    Rect titleLabel = new Rect(colorWindowRect.x + 3, colorWindowRect.y + 40 + yOffset, colorWindowRect.width - 6, 50 + heightOffset);


                    Rect newLabelRect = new Rect(titleLabel.x, titleLabel.y, titleLabel.width, EditorGUIUtility.singleLineHeight);
                    //SirenixEditorGUI.DrawSolidRect(newLabelRect, Color.black);

                    //EditorGUI.LabelField(newLabelRect, colorPallete.name);
                    colorPallete.name = EditorGUI.TextField(newLabelRect, colorPallete.name, GUI.skin.label);

                    if (e.IsMouseOver(newLabelRect))
                    {
                        if (e.type == EventType.MouseDown && e.button == 1)
                        {
                            usedOutsideElementColorWindow = true;
                            bool confirmDelete = EditorUtility.DisplayDialog("Remove Pallete", "Are you sure you want to remove Pallete " + "'" + colorPallete.name + "'?", "Yes", "No");
                            if (confirmDelete)
                            {
                                int colorPalleteIndex = LDD_Settings.instance.colorsDef.palletes.IndexOf(colorPallete);
                                removeID = colorPalleteIndex;
                            }
                        }

                        if (mouseOverTextField == false) { mouseOverTextField = true; }
                    }

                    // Position the title at x=15, y=70 with width of 200
                    GUILayout.BeginArea(titleLabel);
                    SirenixEditorGUI.Title("", "", TextAlignment.Left, true, false);
                    GUILayout.EndArea();




                    //GUI.Label(new Rect(titleLabel.x, (titleLabel.y), titleLabel.width, titleLabel.height), colorPallete.name);

                    //EditorGUILayout.GetControlRect()

                    //SirenixEditorGUI.DrawSolidRect(new Rect(colorWindowRect.x + 3, colorWindowRect.y + 40 + yOffset + 22, colorWindowRect.width - 6, 22 + 2 + 2 + heightOffset), Color.black);



                    float localYOffset = 0;
                    int localXOffset = 0;

                    for (int i = 0; i < colorPallete.pallete.Count; i++)
                    {
                        Color col = LDD_Settings.instance.colorsDef.colorsDef[colorPallete.pallete[i]].Color;
                        Rect colorRect = new Rect(colorWindowRect.x + 3 + materialItemsPadding + (localXOffset * (materialItemsSize + materialItemsPadding)), colorWindowRect.y + 40 + yOffset + 22 + materialItemsPadding + localYOffset, materialItemsSize, materialItemsSize);

                        bool colorPalleteSelected = firstSwatchSelected ? colorPallete.pallete[i] == firstSwatchColor : colorPallete.pallete[i] == secondSwatchColor;

                        SirenixEditorGUI.DrawSolidRect(new Rect(colorRect.x - (materialItemsPadding / 2), colorRect.y - (materialItemsPadding / 2), colorRect.width + materialItemsPadding, colorRect.height + materialItemsPadding), colorPalleteSelected ? Color.white : Color.black);
                        SirenixEditorGUI.DrawSolidRect(colorRect, col);

                        if (e.type == EventType.MouseDown)
                        {
                            bool mouseOver = e.IsMouseOver(colorRect);
                            if (e.button == 1 && mouseOver)
                            {
                                colorPallete.pallete.RemoveAt(i);
                                return;
                            }

                            if (e.button == 0 && mouseOver)
                            {
                                if (firstSwatchSelected) { firstSwatchColor = colorPallete.pallete[i]; } else { secondSwatchColor = colorPallete.pallete[i]; }
                            }
                        }

                        if ((i + 1) % materialItemsPerRow == 0) { localYOffset += materialItemsSize + materialItemsPadding; localXOffset = -1; }
                        localXOffset++;
                    }

                    {
                        Rect colorRect = new Rect(colorWindowRect.x + 3 + materialItemsPadding + (localXOffset * (materialItemsSize + materialItemsPadding)), colorWindowRect.y + 40 + yOffset + 22 + materialItemsPadding + localYOffset, materialItemsSize, materialItemsSize);

                        SirenixEditorGUI.DrawSolidRect(new Rect(colorRect.x - (materialItemsPadding / 2), colorRect.y - (materialItemsPadding / 2), colorRect.width + materialItemsPadding, colorRect.height + materialItemsPadding), Color.black);
                        SirenixEditorGUI.DrawSolidRect(colorRect, new Color32(0x3C, 0x3C, 0x3C, 0xFF));

                        GUI.Box(
                            new Rect(colorRect.x + (materialItemsPadding / 2), colorRect.y + (materialItemsPadding / 2), colorRect.width - materialItemsPadding, colorRect.height - materialItemsPadding),
                            EditorGUIUtility.IconContent("d_CreateAddNew"),
                            BoxIcon
                        );

                        if (GUI.Button(colorRect, GUIContent.none, GUIStyle.none))
                        {
                            currentPickerPopup = new ColorPickerPopup(colorPallete, LDD_Settings.instance.colorsDef);
                            PopupWindow.Show(colorRect, currentPickerPopup);
                        }


                        if ((colorPallete.pallete.Count + 1) % materialItemsPerRow == 0) { localYOffset += materialItemsSize + materialItemsPadding; localXOffset = -1; }
                        localXOffset++;
                    }




                    yOffset += 50 + heightOffset;
                }

                if (removeID != -1) { LDD_Settings.instance.colorsDef.palletes.RemoveAt(removeID); }

                if (!mouseOverTextField && e.type == EventType.MouseDown) { GUI.FocusControl(null); }

                if (GUI.Button(new Rect(colorWindowRect.x + 3, colorWindowRect.y + 45 + yOffset, colorWindowRect.width - 6, 20), "Add Pallete"))
                {
                    LDD_Settings.instance.colorsDef.palletes.Add(new LDD_Colors.Pallete() { name = "Untitled", pallete = new List<int>() });
                }
            }



        }
    }
}




public class ColorPickerPopup : PopupWindowContent
{
    private const float ITEM_HEIGHT = 24f;
    private const float SWATCH_SIZE = 16f;
    private const float PADDING = 4f;
    private const float SEARCH_H = 22f;
    private const float WIDTH = 280f;
    private const float HEIGHT = 320f;
    private const string SEARCH_CTRL = "ColorPickerSearch";

    private string searchText = "";
    private int keyboardIndex = 0;
    private Vector2 scrollPos;
    private bool focusSet = false;

    private readonly LDD_Colors.Pallete targetPallete;
    private List<(int id, LDD_Colors.ColorDef def)> allColors;
    private List<(int id, LDD_Colors.ColorDef def)> filteredColors;

    public bool isClosed = false;

    public ColorPickerPopup(LDD_Colors.Pallete pallete, LDD_Colors colorTable)
    {
        targetPallete = pallete;

        allColors = colorTable.colorsDefRarity
            .Where(id => colorTable.colorsDef.ContainsKey(id) && !pallete.pallete.Contains(id))
            .Select(id => (id, colorTable.colorsDef[id]))
            .ToList();

        filteredColors = new List<(int, LDD_Colors.ColorDef)>(allColors);

        isClosed = false;
    }

    public override Vector2 GetWindowSize() => new Vector2(WIDTH, HEIGHT);

    public override void OnClose()
    {
        isClosed = true;
    }

    public override void OnGUI(Rect rect)
    {
        Event e = Event.current;

        // Search bar
        //Rect searchRect = new Rect(rect.x + PADDING, rect.y + PADDING, rect.width - PADDING * 2, SEARCH_H);
        //Rect searchRect = new Rect((rect.x + (rect.width / 2)) - ((rect.width - (PADDING * 2)) / 2), (rect.y + (SEARCH_H / 2)) - (SEARCH_H / 2), rect.width - (PADDING * 2), SEARCH_H);
        float headerH = SEARCH_H + PADDING;
        float fieldH = 18f;
        Rect searchRect = new Rect(rect.x + PADDING + 5, (rect.y + (headerH - fieldH) * 0.5f) + 2, rect.width - PADDING * 2, fieldH);

        GUI.SetNextControlName(SEARCH_CTRL);
        EditorGUI.BeginChangeCheck();
        searchText = SirenixEditorGUI.SearchField(searchRect, searchText, true);
        if (EditorGUI.EndChangeCheck()) { UpdateFilter(); keyboardIndex = 0; scrollPos = Vector2.zero; }

        if (!focusSet) { GUI.FocusControl(SEARCH_CTRL); focusSet = true; }

        // Keyboard navigation
        if (e.type == EventType.KeyDown)
        {
            if (e.keyCode == KeyCode.DownArrow)
            {
                keyboardIndex = Mathf.Min(keyboardIndex + 1, filteredColors.Count - 1);
                EnsureVisible(keyboardIndex); e.Use();
            }
            else if (e.keyCode == KeyCode.UpArrow)
            {
                keyboardIndex = Mathf.Max(keyboardIndex - 1, 0);
                EnsureVisible(keyboardIndex); e.Use();
            }
            else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                if (keyboardIndex >= 0 && keyboardIndex < filteredColors.Count)
                    SelectAndClose(filteredColors[keyboardIndex].id);
                e.Use();
            }
            else if (e.keyCode == KeyCode.Escape) { editorWindow.Close(); e.Use(); }
        }

        // Separator
        float listY = searchRect.yMax + PADDING;
        SirenixEditorGUI.DrawHorizontalLineSeperator(rect.x, listY, rect.width);
        listY += 1f;

        // Scroll view
        Rect scrollRect = new Rect(rect.x, listY, rect.width, rect.height - listY);
        Rect contentRect = new Rect(0, 0, scrollRect.width - 16f, filteredColors.Count * ITEM_HEIGHT);
        scrollPos = GUI.BeginScrollView(scrollRect, scrollPos, contentRect);

        for (int i = 0; i < filteredColors.Count; i++)
        {
            var (id, def) = filteredColors[i];

            Rect row = new Rect(0, i * ITEM_HEIGHT, contentRect.width, ITEM_HEIGHT);

            bool isHovered = row.Contains(e.mousePosition);
            if (i == keyboardIndex)      EditorGUI.DrawRect(row, new Color(0.3f, 0.5f, 0.85f, 0.35f));
            else if (isHovered)          EditorGUI.DrawRect(row, new Color(1f, 1f, 1f, 0.06f));
            if (isHovered && e.type == EventType.MouseMove) keyboardIndex = i;

            // Swatch
            float cy = row.y + (ITEM_HEIGHT - SWATCH_SIZE) * 0.5f;
            EditorGUI.DrawRect(new Rect(PADDING - 1, cy - 1, SWATCH_SIZE + 2, SWATCH_SIZE + 2), Color.black);
            EditorGUI.DrawRect(new Rect(PADDING, cy, SWATCH_SIZE, SWATCH_SIZE), def.Color);

            // Name
            Rect nameRect = new Rect(PADDING + SWATCH_SIZE + PADDING, row.y, contentRect.width - SWATCH_SIZE - PADDING * 3 - 42f, ITEM_HEIGHT);
            GUI.Label(nameRect, def.Name, EditorStyles.label);

            // ID (right-aligned)
            GUI.Label(new Rect(contentRect.width - 42f, row.y, 42f, ITEM_HEIGHT), id.ToString(), EditorStyles.centeredGreyMiniLabel);

            if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
            { SelectAndClose(id); e.Use(); }
        }

        GUI.EndScrollView();
        editorWindow.Repaint();
    }

    private void UpdateFilter()
    {
        if (string.IsNullOrWhiteSpace(searchText)) { filteredColors = new List<(int, LDD_Colors.ColorDef)>(allColors); return; }
        string q = searchText.ToLowerInvariant();
        filteredColors = allColors.Where(c => c.def.Name.ToLowerInvariant().Contains(q) || c.id.ToString().Contains(q)).ToList();
    }

    private void EnsureVisible(int index)
    {
        float top = index * ITEM_HEIGHT;
        float bot = top + ITEM_HEIGHT;
        float viewH = HEIGHT - SEARCH_H - PADDING * 3 - 1f;
        if (top < scrollPos.y) scrollPos.y = top;
        else if (bot > scrollPos.y + viewH) scrollPos.y = bot - viewH;
    }

    private void SelectAndClose(int id)
    {
        if (!targetPallete.pallete.Contains(id)) targetPallete.pallete.Add(id);
        LDD_UI.usedOutsideElementColorWindow = true;
        editorWindow.Close();
    }
}
