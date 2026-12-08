using UnityEngine;
using UnityEngine.UI;

// Shows the jet's speed in km/h, capped at 3 digits.
public class SpeedGauge : MonoBehaviour
{
    [SerializeField] private Rigidbody jet;
    [SerializeField] private Text label;

    private void Update()
    {
        label.text = Mathf.Min(999, Mathf.RoundToInt(jet.linearVelocity.magnitude * 3.6f)).ToString();
    }
}
