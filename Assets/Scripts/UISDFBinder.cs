using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform), typeof(Graphic))]
public class UISDFMeshData : BaseMeshEffect
{
    private RectTransform _rectTransform;
    public RectTransform rectTransform
    {
        get
        {
            if(_rectTransform == null) { _rectTransform = GetComponent<RectTransform>(); }
            return _rectTransform;
        }
        
    }

    [Header("Shape Settings (Pixels)")]
    [Min(0f)] public float cornerRadius = 20f;
    [Min(0f)] public float outlineWidth = 6f;

    [Header("Colors")]
    public Color fillColor = Color.white;
    public Color outlineColor = Color.black;
    

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        Rect rect = rectTransform.rect;
        Vector4 shapeData = new Vector4(rect.width, rect.height, cornerRadius, outlineWidth);
        Vector4 outlineVec = new Vector4(outlineColor.r, outlineColor.g, outlineColor.b, outlineColor.a);
        Vector4 fillVec = new Vector4(fillColor.r, fillColor.g, fillColor.b, fillColor.a);

        UIVertex vertex = new UIVertex();
        int count = vh.currentVertCount;

        for (int i = 0; i < count; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            vertex.uv1 = shapeData;   // x: Width, y: Height, z: Radius, w: OutlineWidth
            vertex.uv2 = outlineVec;  // rgba: OutlineColor
            vertex.uv3 = fillVec;     // rgba: FillColor
            vh.SetUIVertex(vertex, i);
        }
    }

    protected override void OnRectTransformDimensionsChange()
    {
        base.OnRectTransformDimensionsChange();
        Refresh();
    }

    #if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        Refresh();
    }
    #endif

    public void Refresh()
    {
        if (graphic != null)
            graphic.SetVerticesDirty();
    }
}
