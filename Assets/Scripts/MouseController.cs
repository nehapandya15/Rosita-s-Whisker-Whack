using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseController : MonoBehaviour
{
    [SerializeField] private float riseHeight = 0.8f;
    [SerializeField] private float moveTime = 0.25f;
    [SerializeField] private float stayUpTime = 1f;

    private Vector3 hiddenPos, upPos;
    private bool isUp, wasHit;
    private Collider2D col;
    private Camera cam;
    private int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hiddenPos = transform.position;
        upPos = hiddenPos + Vector3.up * riseHeight;
        col = GetComponent<Collider2D>();
        cam = Camera.main;
        StartCoroutine(PopRoutine());
        
    }

    // Update is called once per frame
    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        if (!isUp || wasHit) return;

        Vector2 world = cam.ScreenToWorldPoint(pointer.position.ReadValue());
        if (col.OverlapPoint(world))
        {
            wasHit = true;
            score++;
            Debug.Log("Hit! Scrore: "+score);
        }
    }

    IEnumerator PopRoutine(){
        while (true)
        {
            wasHit = false;
            yield return MoveTo(upPos);
            isUp = true;
            float t = 0f;
            while(t < stayUpTime && !wasHit){
                t += Time.deltaTime; 
                yield return null;
            }
            isUp = false;
            yield return MoveTo(hiddenPos);
            yield return new WaitForSeconds(Random.Range(0.5f,1.5f));
        }
    }

    IEnumerator MoveTo(Vector3 target){
        Vector3 start = transform.position;
        float t = 0f;
        while(t < moveTime){
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, t/moveTime);
            yield return null;
        }
        transform.position = target;
    }
}
