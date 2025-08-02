using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Camera Views (Drag 3 Transforms)")]
    public Transform[] cameraViews = new Transform[3]; // 0: FP, 1: 2ndP, 2: Drone

    [Header("Offset for Smooth Views (2ndP / Drone)")]
    public Vector3 baseOffset = new Vector3(0f, 6f, -12f);
    public float followSpeed = 5f;

    [Header("Rotation Settings (for dynamic views)")]
    public float yawSmoothness = 5f;
    public float fixedPitchAngle = 15f;

    private Vector3 velocity;
    private int currentViewIndex = 0;

    void Update()
    {
        // Toggle camera mode
        if (Input.GetKeyDown(KeyCode.C))
        {
            currentViewIndex = (currentViewIndex + 1) % cameraViews.Length;
        }
    }

    void FixedUpdate()
    {
        if (target == null || cameraViews.Length < 3 || cameraViews[currentViewIndex] == null)
            return;

        Transform viewTransform = cameraViews[currentViewIndex];

        if (currentViewIndex == 0)
        {
            // 🟢 First Person: fully fixed
            transform.position = viewTransform.position;
            transform.rotation = viewTransform.rotation;
        }
        else
        {
            // 🟡 Second Person / Drone View: smooth follow with offset
            Vector3 desiredPosition = viewTransform.TransformPoint(baseOffset);
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / followSpeed);

            Vector3 flatForward = target.forward;
            flatForward.y = 0;

            if (flatForward.sqrMagnitude > 0.001f)
            {
                Quaternion yawRotation = Quaternion.LookRotation(flatForward);
                Vector3 euler = yawRotation.eulerAngles;
                euler.x = fixedPitchAngle;
                Quaternion finalRotation = Quaternion.Euler(euler);

                transform.rotation = Quaternion.Slerp(transform.rotation, finalRotation, Time.fixedDeltaTime * yawSmoothness);
            }
        }
    }
}
