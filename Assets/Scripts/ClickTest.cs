using UnityEngine;
using UnityEngine.InputSystem;

public class ClickTest : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        var p = Pointer.current;
        if (p == null || !p.press.wasPressedThisFrame) return;
        
        Vector2 screen = p.position.ReadValue();
        Vector2 world = Camera.main.ScreenToWorldPoint(screen);
        bool inside = GetComponent<Collider2D>().OverlapPoint(world);
        Debug.Log($"screen {screen}, world {world}, inside {inside}");
        
    }
}
