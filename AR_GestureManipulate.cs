using UnityEngine;

public class AR_GestureManipulate : MonoBehaviour
{
    [Header("Refs")]
    public TapPlace_MIN placer;

    [Header("Rotation & Scale")]
    public float dragRotateSpeed = 0.25f;
    public float minScale = 0.04f;
    public float maxScale = 0.28f;

    GameObject Target => placer != null ? placer.lastPlaced : null;

    float pinchStartDist;
    Vector3 startScale;
    float lastTwistAngle;

    void Update()
    {
        var go = Target;
        if (go == null) return;

        int tc = Input.touchCount;
        if (tc == 0) return;

        var t0 = Input.GetTouch(0);

        if (tc == 1 && t0.phase == TouchPhase.Moved)
        {
            float rotY = t0.deltaPosition.x * dragRotateSpeed;
            go.transform.Rotate(0f, rotY, 0f, Space.World);
            return;
        }
        if (tc >= 2)
        {
            var t1 = Input.GetTouch(1);

            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
            {
                pinchStartDist = Vector2.Distance(t0.position, t1.position);
                startScale = go.transform.localScale;
                lastTwistAngle = AngleBetween(t0.position, t1.position);
                return;
            }

            float currDist = Vector2.Distance(t0.position, t1.position);
            if (pinchStartDist > 0.01f)
            {
                float factor = currDist / pinchStartDist;
                float s = Mathf.Clamp(startScale.x * factor, minScale, maxScale);
                go.transform.localScale = new Vector3(s, s, s);
            }

            float currAngle = AngleBetween(t0.position, t1.position);
            float delta = Mathf.DeltaAngle(lastTwistAngle, currAngle);
            go.transform.Rotate(0f, delta, 0f, Space.World);
            lastTwistAngle = currAngle;
        }
    }

    float AngleBetween(Vector2 a, Vector2 b) =>
        Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
}