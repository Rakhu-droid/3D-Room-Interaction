using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class WallSelectable : MonoBehaviour
{
    Renderer rend;
    MaterialPropertyBlock propsBase;

    Color currentColor;

    static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        rend = GetComponent<Renderer>();
        propsBase = new MaterialPropertyBlock();

        if (rend.sharedMaterials[0].HasProperty("_BaseColor"))
            currentColor = rend.sharedMaterials[0].GetColor("_BaseColor");
        else
            currentColor = Color.white;

        ApplyColor(currentColor);
        Highlight(false);
    }

    public void SetColor(Color c)
    {
        currentColor = c;
        ApplyColor(c);
    }

    void ApplyColor(Color c)
    {
        propsBase.SetColor(BaseColorID, c);
        rend.SetPropertyBlock(propsBase, 0); // apply to material slot 0 (the base wall shader)
    }

    public void Highlight(bool on)
    {
        if (on)
        {
            Color hl = currentColor * 1.9f;
            propsBase.SetColor(BaseColorID, hl);
        }
        else
        {
            propsBase.SetColor(BaseColorID, currentColor);
        }

        rend.SetPropertyBlock(propsBase, 0); // apply to material slot 0
    }
}
