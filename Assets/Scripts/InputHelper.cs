using UnityEngine;

public class InputHelper : MonoBehaviour
{
    Camera cam;


    void Awake()
    {
        cam = Camera.main;
    }


    void Update()
    {
        // Ignore UI clicks (UI system should block raycasts)


        // Touch support
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Ended)
            {
                TrySelectAt(t.position);
            }
            return;
        }


        // Mouse support
        if (Input.GetMouseButtonDown(0))
        {
            TrySelectAt(Input.mousePosition);
        }
    }


    void TrySelectAt(Vector2 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
           
            var selectable = hit.collider.GetComponent<WallSelectable>();
            SelectionManager.Instance.Select(selectable);
        }
        else
        {
            // clicked empty space: deselect
           // SelectionManager.Instance.Select(null);
        }
    }
}