using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class JetControls : MonoBehaviour
{
    [SerializeField] private GameObject joystick;
    [SerializeField] private float thrustFactor = 100;
    [SerializeField] private float yawFactor = 25;

    private Rigidbody jet;
    private float forwardThrust;
    private float yawAngle;
    private float pitchAngle;
    private float rollAngle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jet = GetComponent<Rigidbody>();
        forwardThrust = 0;
        yawAngle = 0;
    }

    void Update()
    {
        forwardThrust = Mathf.DeltaAngle(0f, joystick.transform.localEulerAngles.x);
        yawAngle = Mathf.DeltaAngle(0f, joystick.transform.localEulerAngles.z);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Play around with clamps here if you can test

        //
        
        jet.AddForce(transform.forward * forwardThrust * thrustFactor, ForceMode.Force);

        Quaternion yawRotation = Quaternion.Euler(0f, yawAngle * yawFactor * Time.fixedDeltaTime, 0f);
        jet.MoveRotation(jet.rotation * yawRotation);
    }
}
