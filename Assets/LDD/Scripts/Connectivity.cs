using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using MessagePack;
using Sirenix.Serialization;
using System.Linq;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Drawing;
using static LDD_DataFiles;

[ExecuteInEditMode]
public class Connectivity : SerializedMonoBehaviour, Drawing.IDrawGizmos
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "GetConnectionName")]
    public List<BaseConnection> connections = new List<BaseConnection>();
    public int pieceID;
    public int colorID;

    public Vector3 boundsMin;
    public Vector3 boundsMax;
    

    void OnEnable() {
        //Debug.Log("Enable Connectivity " + gameObject.name);
        DrawingManager.Register(this);
    }

    public void DrawGizmos()
    {
        
        for (int i = 0; i < connections.Count; i++)
        {
            using (Draw.WithMatrix(transform.localToWorldMatrix)) {
                //connections[i].DrawGizmos();

                Color32 purple = new Color32(0x94, 0x00, 0xD3, 0xFF);

                Draw.Line(boundsMin, boundsMin + (Vector3.up * 0.5f), purple);
                Draw.Line(boundsMin, boundsMin + (Vector3.forward * 0.5f), purple);
                Draw.Line(boundsMin, boundsMin + (Vector3.right * 0.5f), purple);

                Draw.Line(boundsMax, boundsMax + (-Vector3.up * 0.5f), purple);
                Draw.Line(boundsMax, boundsMax + (-Vector3.forward * 0.5f), purple);
                Draw.Line(boundsMax, boundsMax + (-Vector3.right * 0.5f), purple);

            }
            
        }

        
        
    }

    [MessagePackObject]
    [Union(0, typeof(Connectivity.Fixed))]
    [Union(1, typeof(Connectivity.Custom2DField))]
    [Union(2, typeof(Connectivity.Axel))]
    [Union(3, typeof(Connectivity.Hinge))]
    [Union(4, typeof(Connectivity.Gear))]
    [Union(5, typeof(Connectivity.Slider))]
    [Union(6, typeof(Connectivity.Ball))]
    [Union(7, typeof(Connectivity.Rail))]
    public abstract class BaseConnection
    {
        [Key(0)] public int type;
        [Key(1)] public Vector3 a;
        [Key(2)] public Vector3 t;

        [IgnoreMemberAttribute] public bool active = true;

        public virtual string GetConnectionName()
        {
            return this.GetType().Name;
        }

        public virtual void DrawGizmos() {  }
    }


    [MessagePackObject]
    public class Fixed : BaseConnection
    {
        [Key(3)] public int axes;
        [Key(4)] public float angle;
        [Key(5)] public string tag;

        public override string GetConnectionName()
        {
            return $"Fixed (Type: {type})";
        }
    } 

    
    [MessagePackObject]
    public class Custom2DField : BaseConnection
    {
        [Key(3)] public float width;
        [Key(4)] public float height;
        [Key(5)] public float angle;

        [Key(6)] public List<List<(int type, int rotation, int variant)>> field = new List<List<(int type, int rotation, int variant)>>();

        public override string GetConnectionName()
        {
            return $"Custom2D ({width}x{height})";
        }

        static readonly int[] hideTypes = { 22, 23, 29 };

        public override void DrawGizmos()
        {
            if(!active) { return; }
            

            // offset 0.4
            for (int x = 0; x < field.Count; x++)
            {
                for (int y = 0; y < field[x].Count; y++)
                {
                    if(hideTypes.Contains(field[x][y].type)) { continue; }

                    Vector3 localPosition = new Vector3((x * 0.4f), 0, ((y * 0.4f)));
                    Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

                    Draw.WireSphere(mainTransformation, 0.2f, Color.HSVToRGB((field[x][y].type * 7.2f) / 360.0f, 100 / 100.0f, 100 / 100.0f));
                }
            }

        }
    }


    [MessagePackObject]
    public class Axel : BaseConnection
    {
        [Key(3)] public float length;
        [Key(4)] public int grabbing; // claw like (minifigure hand)
        [Key(5)] public int startCapped;
        [Key(6)] public int endCapped;
        [Key(7)] public float angle;
        [Key(8)] public int requireGrabbing; // shaft (minifigure hand connect) that is capped on both sides.

        public override string GetConnectionName()
        {
            return $"Axel (Length: {length})";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            /*
            if (GizmoContext.InSelection(thisC)) {
                using (Draw.WithLineWidth(2)) { DrawAxel(); }
            }
            else { DrawAxel(); }
            */

            DrawAxel();

            void DrawAxel()
            {
                Draw.Line(mainTransformation, mainTransformation + ((Quaternion.AngleAxis(angle, a) * Vector3.up) * length), Color.blue);

                if(startCapped == 1) { Draw.Circle(mainTransformation, (Quaternion.AngleAxis(angle, a) * Vector3.up), 0.2f, Color.blue); }
                if(endCapped == 1) { Draw.Circle(mainTransformation + ((Quaternion.AngleAxis(angle, a) * Vector3.up) * length), (Quaternion.AngleAxis(angle, a) * Vector3.up), 0.2f, Color.blue); }
            }
        }
    }


    [MessagePackObject]
    public class Hinge : BaseConnection
    {
        [Key(3)] public int oriented; // bool 0 or 1
        [Key(4)] public float angle;
        [Key(5)] public float LimMin; // abs ! < 2
        [Key(6)] public float LimMax; // abs ! < 2
        [Key(7)] public float FlipLimMin; // abs ! < 2
        [Key(8)] public float FlipLimMax; // abs ! < 2
        [Key(9)] public string tag;

        public override string GetConnectionName()
        {
            return $"Hinge ({oriented})";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            
            DrawHinge();
            

            void DrawHinge()
            {
                //Draw.Line(mainTransformation, mainTransformation + ((Quaternion.AngleAxis(angle, a) * Vector3.up) * length), Color.blue);

                Draw.Circle(mainTransformation, (Quaternion.AngleAxis(angle, a) * Vector3.up), 0.3f, new Color32(0xFF, 0x79, 0x00, 0xFF));
            }
        }
    }


    [MessagePackObject]
    public class Gear : BaseConnection
    {
        [Key(3)] public int toothCount;
        [Key(4)] public float radius;
        [Key(5)] public float angle;

        public override string GetConnectionName()
        {
            return $"Gear ({toothCount} teeth)";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            
            using (Draw.WithLineWidth(2)) {
                DrawGear();
            }

            void DrawGear()
            {
                Draw.Circle(mainTransformation, (Quaternion.AngleAxis(angle, a) * Vector3.forward), radius, new Color32(0x94, 0x00, 0xD3, 0xFF));

                using (Draw.WithLineWidth(4)) {
                    for (int i = 0; i < toothCount; i++)
                    {
                        Vector3 dirNormal = ((Quaternion.AngleAxis(angle, a) * Vector3.forward));
                        dirNormal = (Quaternion.AngleAxis(i * (360f / toothCount), dirNormal) * (Quaternion.LookRotation(dirNormal) * Vector3.up)).normalized;
                        
                        Draw.Line(mainTransformation + dirNormal * (radius - 0.1f), mainTransformation + dirNormal * (radius + 0.1f), new Color32(0x94, 0x00, 0xD3, 0xFF));
                    }
                }

                

                
            }
        }
    }


    [MessagePackObject]
    public class Slider : BaseConnection
    {
        [Key(3)] public float length;
        [Key(4)] public int startCapped;
        [Key(5)] public int endCapped;
        [Key(6)] public float angle;
        [Key(7)] public int cylindrical; // allow rotating around axis
        [Key(8)] public float[] spring; // not used
        [Key(9)] public string tag;

        public override string GetConnectionName()
        {
            return $"Slider (Length: {length})";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            using (Draw.WithLineWidth(2)) {
                DrawSlider();
            }

            void DrawSlider()
            {
                Draw.Line(mainTransformation, mainTransformation + ((Quaternion.AngleAxis(angle, a) * Vector3.up) * length), new Color32(0x00, 0x64, 0x00, 0xFF));

                if(startCapped == 1) { Draw.Circle(mainTransformation, (Quaternion.AngleAxis(angle, a) * Vector3.up), 0.2f, new Color32(0x00, 0x64, 0x00, 0xFF)); }
                if(endCapped == 1) { Draw.Circle(mainTransformation + ((Quaternion.AngleAxis(angle, a) * Vector3.up) * length), (Quaternion.AngleAxis(angle, a) * Vector3.up), 0.2f, new Color32(0x00, 0x64, 0x00, 0xFF)); }
            }
        }
    }


    [MessagePackObject]
    public class Ball : BaseConnection
    {
        [Key(3)] public float angle;

        public override string GetConnectionName()
        {
            return $"Ball (Type: {type})";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            using (Draw.WithLineWidth(2)) {
                DrawBall();
            }

            void DrawBall()
            {
                Draw.WireSphere(mainTransformation, 0.25f, new Color32(0xFF, 0xED, 0x29, 0xFF));
            }
        }
    }

    [MessagePackObject]
    public class Rail : BaseConnection
    {
        [Key(3)] public float length;
        [Key(4)] public float angle;

        public override string GetConnectionName()
        {
            return $"Rail (Length: {length})";
        }

        public override void DrawGizmos()
        {
            if(!active) { return; }

            Vector3 localPosition = new Vector3(0, 0, 0);
            Vector3 mainTransformation = t + (Quaternion.AngleAxis(angle, a) * localPosition);

            using (Draw.WithLineWidth(5)) {
                DrawRail();
            }

            void DrawRail()
            {
                Draw.Line(mainTransformation, mainTransformation + ((Quaternion.AngleAxis(angle, a) * -Vector3.forward) * length), new Color32(0x42, 0x76, 0xA6, 0xFF));
            }
        }
    }
}

public class Custom2DFieldDrawer : OdinValueDrawer<Connectivity.Custom2DField>
{
    protected override void DrawPropertyLayout(GUIContent label)
    {
        var prop = this.Property;
        EditorGUILayout.BeginVertical(GUI.skin.box);
        if (label != null) GUILayout.Label(label, EditorStyles.boldLabel);

        prop.Children.FirstOrDefault(c => c.Name == "width")?.Draw(null);
        prop.Children.FirstOrDefault(c => c.Name == "height")?.Draw(null);
        prop.Children.FirstOrDefault(c => c.Name == "angle")?.Draw(null);

        var fieldProp = prop.Children.FirstOrDefault(c => c.Name == "field");
        if (fieldProp != null)
        {
            const float cellSize = 64f;
            var cellStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };

            for (int x = 0; x < fieldProp.Children.Count; x++)
            {
                var row = fieldProp.Children[x];
                EditorGUILayout.BeginHorizontal();
                for (int y = 0; y < row.Children.Count; y++)
                {
                    var cell = row.Children[y];

                    var typeProp = cell.Children.FirstOrDefault(c => c.Name == "type") ?? cell.Children.FirstOrDefault(c => c.Name == "Item1");
                    var rotProp  = cell.Children.FirstOrDefault(c => c.Name == "rotation") ?? cell.Children.FirstOrDefault(c => c.Name == "Item2");
                    var varProp  = cell.Children.FirstOrDefault(c => c.Name == "variant") ?? cell.Children.FirstOrDefault(c => c.Name == "Item3");

                    int t = TryGetInt(typeProp);
                    int r = TryGetInt(rotProp);
                    int v = TryGetInt(varProp);

                    Color col = Color.HSVToRGB((t * 7.2f) / 360f, 1f, 1f);

                    // draw colored rect and labels
                    Rect rect = GUILayoutUtility.GetRect(cellSize, cellSize, GUILayout.Width(cellSize));
                    EditorGUI.DrawRect(rect, col);

                    // show values as centered text
                    string text = $"{t}\n{r}, {v}";
                    GUI.Label(rect, new GUIContent(text, $"type: {t}\nrotation: {r}\nvariant: {v}"), cellStyle);

                    // small click opens the property's default drawer in inspector (optional)
                    if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                    {
                        // focus the sub-property so the user can edit it below (keeps behavior simple)
                        // Draw the editable property inline beneath the grid if desired:
                        EditorGUIUtility.PingObject((Object)prop.Tree.WeakTargets.FirstOrDefault());
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.EndVertical();
    }

    private static int TryGetInt(Sirenix.OdinInspector.Editor.InspectorProperty prop)
    {
        if (prop?.ValueEntry == null) return 0;
        var sv = prop.ValueEntry.WeakSmartValue;
        if (sv is int i) return i;
        try { return System.Convert.ToInt32(sv); } catch { return 0; }
    }
}
