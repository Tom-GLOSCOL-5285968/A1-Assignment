using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

public class PivotTool : LDDTool
{
    public override void OnActivated()
    {
        LDD_UI.ToolselectIndex = 2;
        base.OnActivated();
    }

    public override void OnToolGUI(EditorWindow window)
    {
        base.OnToolGUI(window);
    }

    public override void OnWillBeDeactivated()
    {
        base.OnWillBeDeactivated();
    }
}
