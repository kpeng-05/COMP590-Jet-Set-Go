using UnityEngine;

// Engine loop picked by speed, plus the crash and finish effects.
[RequireComponent(typeof(Rigidbody))]
public class JetAudio : MonoBehaviour
{
    [SerializeField] private AudioClip engineBase;
    [SerializeField] private AudioClip engine25;
    [SerializeField] private AudioClip engine50;
    [SerializeField] private AudioClip crash1;
    [SerializeField] private AudioClip crash2;
    [SerializeField] private AudioClip finish;

    private Rigidbody jet;
    private AudioSource engine;
    private AudioSource effects;

    private void Awake()
    {
        jet = GetComponent<Rigidbody>();
        engine = gameObject.AddComponent<AudioSource>();
        engine.loop = true;
        effects = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        float speed = jet.linearVelocity.magnitude;
        AudioClip clip = null; // silent when stopped, which includes crashed and finished

        if (speed > 0.5f)
        {
            // shortcut: no hysteresis, add some if the loop stutters while hovering at a boundary
            int third = Third(speed, jet.maxLinearVelocity);
            clip = third == 0 ? engineBase : third == 1 ? engine25 : engine50;
        }

        if (engine.clip == clip) return;

        engine.clip = clip;
        if (clip != null) engine.Play();
        else engine.Stop();
    }

    // 0, 1 or 2: which third of the speed range this is.
    public static int Third(float speed, float maxSpeed) =>
        Mathf.Clamp(Mathf.CeilToInt(speed / maxSpeed * 3f) - 1, 0, 2);

    public void PlayCrash() => effects.PlayOneShot(Random.value < 0.5f ? crash1 : crash2);

    public void PlayFinish() => effects.PlayOneShot(finish);
}
