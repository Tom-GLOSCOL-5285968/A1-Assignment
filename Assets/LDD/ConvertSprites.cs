using System.Collections;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

public class ConvertSprites : OdinEditorWindow
{

    public Sprite[] sprites;
    public string outPath;

    [MenuItem("Window/Tools/ConvertSprites")]
    public static void ShowWindow()
    {
        GetWindow<ConvertSprites>("Convert Sprites");
    }

    new void OnEnable()
    {
        
    }

    
    protected override void OnImGUI()
    {
        base.OnImGUI();
    }

    [Button]
    public void ConvertSpritesToTextures()
    {
        foreach(Sprite sprite in sprites)
        {
            string path = Path.Combine(outPath, sprite.name + ".png");
            Debug.Log("path: " + path);

            Rect rect = sprite.rect;
            Texture2D sliced = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
            sliced.SetPixels(sprite.texture.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height));
            sliced.Apply();

            File.WriteAllBytes(path, sliced.EncodeToPNG());
        }
    }
}
