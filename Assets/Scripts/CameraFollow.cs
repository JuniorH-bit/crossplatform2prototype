using UnityEngine;

/// <summary>
/// Makes the (orthographic) camera follow the player horizontally and a little vertically,
/// without showing space beyond the left/right edges of the level.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;
    public float yOffset = 2f;
    public float minY = 2.5f;      // Camera never goes lower, so falling into a pit is visible.
    public float levelLeft = -10f;
    public float levelRight = 59f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private Vector3 DesiredPosition()
    {
        float halfWidth = cam.orthographicSize * cam.aspect;
        float minX = levelLeft + halfWidth;
        float maxX = levelRight - halfWidth;

        float x = minX < maxX
            ? Mathf.Clamp(target.position.x, minX, maxX)
            : (levelLeft + levelRight) * 0.5f;
        float y = Mathf.Max(target.position.y + yOffset, minY);

        return new Vector3(x, y, transform.position.z);
    }

    /// <summary>Jumps straight to the target (used once at level start).</summary>
    public void Snap()
    {
        if (target == null) return;
        if (cam == null) cam = GetComponent<Camera>();
        transform.position = DesiredPosition();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float t = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, DesiredPosition(), t);
    }
}
