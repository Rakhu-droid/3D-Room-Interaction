using UnityEngine;


public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }


    WallSelectable current;


    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    public void Select(WallSelectable w)
    {
        Debug.Log("Wall Selected " + w.name);
        if (current == w) return;
        if (current != null) current.Highlight(false);
        current = w;
        if (current != null) current.Highlight(true);
        // Optionally notify UI
        ColorPickerUI.Instance?.OnSelectionChanged(current); 
    }


    public WallSelectable GetSelected() => current;
}