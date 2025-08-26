using UnityEngine;

public class DynamicCamera : MonoBehaviour
{
    public Transform target;           // Xe hoặc nhân vật cần theo dõi
    public float minZoom = 5f;         // Zoom gần nhất
    public float maxZoom = 15f;        // Zoom xa nhất
    public float zoomSpeed = 10f;      // Tốc độ thay đổi zoom
    public Rigidbody2D targetRb;       // Rigidbody của xe để lấy tốc độ

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (target == null || targetRb == null) return;

        // Tính tốc độ hiện tại của xe
        float speed = targetRb.linearVelocity.magnitude;

        // Nội suy giá trị zoom dựa trên tốc độ
        float targetZoom = Mathf.Lerp(minZoom, maxZoom, speed / zoomSpeed);

        // Làm mượt chuyển động zoom
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * 3f);

        // Theo dõi vị trí xe
        Vector3 newPos = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Lerp(transform.position, newPos, Time.deltaTime * 5f);
    }
}
