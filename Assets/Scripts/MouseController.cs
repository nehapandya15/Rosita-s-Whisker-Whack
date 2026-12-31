using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MouseState { Hidden, Rising, Up, Hit, Hiding }

public class MouseController : MonoBehaviour
{
    [SerializeField] private float riseHeight = 0.8f;
    [SerializeField] private float moveTime = 0.25f;
    [SerializeField] private float stayUpTime = 1f;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float hitPauseTime = 0.15f;
    [SerializeField] private Vector3 squashScale = new Vector3(1.2f, 0.6f, 1f);

    private Vector3 hiddenPos, upPos, normalScale;
    private Collider2D col;
    private Camera cam;
    private int score;

    private MouseState state = MouseState.Hidden;
    private SpriteRenderer sr;
    private Color normalColor;

    public bool IsBusy => state != MouseState.Hidden;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hiddenPos = transform.localPosition;
        upPos = hiddenPos + Vector3.up * riseHeight;
        col = GetComponent<Collider2D>();
        cam = Camera.main;
        sr = GetComponent<SpriteRenderer>();
        normalColor = sr.color;
        normalScale = transform.localScale;
        Invoke(nameof(Pop), 1f);

    }

    // Update is called once per frame
    void Update()
    {
        if (state != MouseState.Up) return;

        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;

        Vector2 world = cam.ScreenToWorldPoint(pointer.position.ReadValue());
        if (col.OverlapPoint(world))
        {
            state = MouseState.Hit;
            sr.color = hitColor;
            transform.localScale = Vector3.Scale(normalScale, squashScale);
            score++;
            Debug.Log("Hit! Scrore: " + score);
        }
    }

    public void Pop()
    {
        if (!IsBusy)
            StartCoroutine(PopRoutine());
    }

    IEnumerator PopRoutine()
    {
        sr.color = normalColor;
        transform.localScale = normalScale;
        state = MouseState.Rising;
        yield return MoveTo(upPos);

        state = MouseState.Up;
        float t = 0f;
        while (t < stayUpTime && state == MouseState.Up)
        {
            t += Time.deltaTime;
            yield return null;
        }

        if (state == MouseState.Hit)
            yield return new WaitForSeconds(hitPauseTime);

        state = MouseState.Hiding;
        yield return MoveTo(hiddenPos);

        state = MouseState.Hidden;
        // yield return new WaitForSeconds(Random.Range(0.5f, 1.5f));
    }

    IEnumerator MoveTo(Vector3 target)
    {
        Vector3 start = transform.localPosition;
        float t = 0f;
        while (t < moveTime)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(start, target, t / moveTime);
            yield return null;
        }
        transform.localPosition = target;
    }
}
