using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class JetControllers : MonoBehaviour
{
    [Header("Tracked controller transforms")]
    [SerializeField] private Transform trackingSpace;
    [SerializeField] private Transform leftController;
    [SerializeField] private Transform rightController;

    [Header("Angle to input")]
    [SerializeField, Range(1f, 90f)] private float maxTiltDegrees = 25f;
    [SerializeField, Range(0f, 15f)] private float deadZoneDegrees = 2f;
    [SerializeField] private bool calibrateOnStart = true;
    [SerializeField] private bool invertThrust;
    [SerializeField] private bool invertYaw;
    [SerializeField] private bool invertPitch;
    [SerializeField] private bool invertRoll;

    [Header("Flight response")]
    [SerializeField] private float thrustFactor = 100f;
    [SerializeField] private float yawFactor = 25f;
    [SerializeField] private float pitchFactor = 25f;
    [SerializeField] private float rollFactor = 25f;

    private Rigidbody jet;
    private Quaternion leftNeutralRotation;
    private Quaternion rightNeutralRotation;
    private bool neutralPoseCaptured;

    private float forwardThrust;
    private float yawInput;
    private float pitchInput;
    private float rollInput;

    private void Start()
    {
        jet = GetComponent<Rigidbody>();

        if (calibrateOnStart)
        {
            CalibrateNeutralPose();
        }
    }

    private void Update()
    {
        if (!neutralPoseCaptured || trackingSpace == null || leftController == null || rightController == null)
        {
            return;
        }

        Vector3 leftAngles = ReadRelativeAngles(leftController, leftNeutralRotation);
        Vector3 rightAngles = ReadRelativeAngles(rightController, rightNeutralRotation);

        // Keep the same initial axis mapping as JetControls:
        // left X = thrust, left Z = yaw, right Z = pitch, right X = roll.
        forwardThrust = MapAngle(leftAngles.x, invertThrust);
        yawInput = MapAngle(leftAngles.z, invertYaw);
        pitchInput = MapAngle(rightAngles.z, invertPitch);
        rollInput = MapAngle(rightAngles.x, invertRoll);
    }

    private void FixedUpdate()
    {
        if (jet == null || !neutralPoseCaptured)
        {
            return;
        }

        jet.AddForce(forwardThrust * thrustFactor * transform.forward, ForceMode.Force);

        Quaternion yawRotation = Quaternion.Euler(0f, yawInput * yawFactor * Time.fixedDeltaTime, 0f);
        Quaternion pitchRotation = Quaternion.Euler(pitchInput * pitchFactor * Time.fixedDeltaTime, 0f, 0f);
        Quaternion rollRotation = Quaternion.Euler(0f, 0f, rollInput * rollFactor * Time.fixedDeltaTime);

        jet.MoveRotation(jet.rotation * yawRotation * pitchRotation * rollRotation);
    }

    [ContextMenu("Calibrate Neutral Controller Pose")]
    public void CalibrateNeutralPose()
    {
        if (trackingSpace == null || leftController == null || rightController == null)
        {
            Debug.LogError(
                "Assign Tracking Space, Left Controller, and Right Controller before calibrating JetControllers.",
                this);
            neutralPoseCaptured = false;
            return;
        }

        leftNeutralRotation = RotationInTrackingSpace(leftController);
        rightNeutralRotation = RotationInTrackingSpace(rightController);
        neutralPoseCaptured = true;
    }

    private Vector3 ReadRelativeAngles(Transform controller, Quaternion neutralRotation)
    {
        Quaternion delta = Quaternion.Inverse(neutralRotation) * RotationInTrackingSpace(controller);
        Vector3 euler = delta.eulerAngles;

        return new Vector3(
            Mathf.DeltaAngle(0f, euler.x),
            Mathf.DeltaAngle(0f, euler.y),
            Mathf.DeltaAngle(0f, euler.z));
    }

    private Quaternion RotationInTrackingSpace(Transform controller)
    {
        return Quaternion.Inverse(trackingSpace.rotation) * controller.rotation;
    }

    private float MapAngle(float angle, bool invert)
    {
        float maxAngle = Mathf.Max(0.1f, maxTiltDegrees);
        float deadZone = Mathf.Clamp(deadZoneDegrees, 0f, maxAngle - 0.01f);
        float magnitude = Mathf.Abs(angle);

        if (magnitude <= deadZone)
        {
            return 0f;
        }

        float input = Mathf.Clamp01((magnitude - deadZone) / (maxAngle - deadZone));
        input *= Mathf.Sign(angle);
        return invert ? -input : input;
    }
}
