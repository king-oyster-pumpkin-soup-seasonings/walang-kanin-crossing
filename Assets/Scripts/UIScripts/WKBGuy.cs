using UnityEngine;

public class WKBGuy : MonoBehaviour
{
    [SerializeField] private float floatHeight = 12f;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float fps = 6f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.localPosition;
    }

    private void Update()
    {
        // Step time so movement snaps like a pixel-art animation
        float t = Mathf.Floor(Time.time * fps) / fps;
        float y = Mathf.Round(Mathf.Sin(t * floatSpeed) * floatHeight);

        transform.localPosition = startPos + new Vector3(0f, y, 0f);
    }
}
