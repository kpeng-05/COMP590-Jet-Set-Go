using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class JetControls : MonoBehaviour
{
    [SerializeField] private GameObject rightJoystick;
    [SerializeField] private GameObject leftJoystick;
    [SerializeField] private float thrustFactor = 0.005f;
    [SerializeField] private float yawFactor = 25;
    [SerializeField] private float pitchFactor = 25;
    [SerializeField] private float rollFactor = 25;

    [SerializeField] private GameObject leftAileron;
    [SerializeField] private GameObject rightAileron;
    [SerializeField] private float aileronRotationFactor = 1f;

    private Rigidbody jet;
    private float forwardThrust;
    private float yawAngle;
    private float pitchAngle;
    private float rollAngle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jet = GetComponent<Rigidbody>();
        jet.centerOfMass = Vector3.zero;
        forwardThrust = 0;
        yawAngle = 0;
        pitchAngle = 0;
        rollAngle = 0;
    }

    void Update()
    {
        forwardThrust = Mathf.DeltaAngle(0f, leftJoystick.transform.localEulerAngles.x);
        Debug.Log("angle:"+ forwardThrust);
        //forwardThrust = Mathf.Clamp(Mathf.Abs(leftJoystick.transform.localPosition.x) , 0, 10);
        // yawAngle = Mathf.DeltaAngle(0f, leftJoystick.transform.localEulerAngles.z);

        // pitchAngle = Mathf.DeltaAngle(0f, rightJoystick.transform.localEulerAngles.z);
        // rollAngle = Mathf.DeltaAngle(0f, rightJoystick.transform.localEulerAngles.x);
    }

    // Update is called once per frame
    void FixedUpdate()
    {        
        // Play around with clamps here if you can test

        //
        
        //jet.AddForce(forwardThrust * thrustFactor * transform.forward, ForceMode.Force);
        transform.Translate(transform.forward * forwardThrust * thrustFactor * Time.fixedDeltaTime); 
        Debug.Log(forwardThrust);
        Quaternion yawRotation = Quaternion.Euler(0f, yawAngle * yawFactor * Time.fixedDeltaTime, 0f);
        Quaternion pitchRotation = Quaternion.Euler(pitchAngle * pitchFactor * Time.fixedDeltaTime, 0f, 0f);
        Quaternion rollRotation = Quaternion.Euler(0f, 0f, rollAngle * rollFactor * Time.fixedDeltaTime);

        jet.MoveRotation(jet.rotation * yawRotation * pitchRotation * rollRotation);
    }
}
