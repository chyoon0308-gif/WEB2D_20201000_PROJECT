using UnityEngine;
using UnityEngine.Tilemaps;

// Runs after the starter CameraFollow. The supplied package has no camera rig.
[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(Camera))]
public class Week04CameraBounds : MonoBehaviour
{
    public Tilemap ground;
    Camera view;
    void Awake() => view = GetComponent<Camera>();
    void LateUpdate()
    {
        if (!ground || !view.orthographic) return;
        var cells = ground.cellBounds;
        var min = ground.CellToWorld(cells.min);
        var max = ground.CellToWorld(cells.max);
        float halfY = view.orthographicSize, halfX = halfY * view.aspect;
        var p = transform.position;
        p.x = Limit(p.x, min.x, max.x, halfX);
        p.y = Limit(p.y, min.y, max.y, halfY);
        transform.position = p;
    }
    static float Limit(float value, float min, float max, float halfView)
        => max - min <= 2 * halfView ? (min + max) * 0.5f
            : Mathf.Clamp(value, min + halfView, max - halfView);
}
