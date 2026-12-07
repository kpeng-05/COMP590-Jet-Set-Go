using UnityEngine;

public class SpinPropeller : MonoBehaviour
{
    [SerializeField] private float speed = 500f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(0f, speed * Time.fixedDeltaTime, 0f);
    }
}
