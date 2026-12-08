using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Race rules: crashing, respawning, checkpoints and winning.
[RequireComponent(typeof(Rigidbody), typeof(JetControllers))]
public class JetRace : MonoBehaviour
{
    [SerializeField] private OVRScreenFade screenFade;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private float fadeSeconds = 0.4f;

    private readonly HashSet<RaceZone> passed = new HashSet<RaceZone>();
    private Rigidbody jet;
    private JetControllers controls;
    private JetAudio sounds;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private int checkpointCount;
    private bool frozen; // crashed or won: ignore further hits

    private void Awake()
    {
        jet = GetComponent<Rigidbody>();
        controls = GetComponent<JetControllers>();
        sounds = GetComponent<JetAudio>();
        jet.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    private void Start()
    {
        foreach (RaceZone zone in FindObjectsByType<RaceZone>())
        {
            if (zone.type == RaceZone.Type.Checkpoint) checkpointCount++;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Anything solid that is not part of the jet is a crash: ground, walls, future obstacles.
        if (!frozen && !collision.collider.transform.IsChildOf(transform)) StartCoroutine(Crash());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (frozen || !other.TryGetComponent(out RaceZone zone)) return;

        switch (zone.type)
        {
            case RaceZone.Type.Kill:
                StartCoroutine(Crash());
                break;
            case RaceZone.Type.Checkpoint:
                if (passed.Add(zone)) Debug.Log($"Checkpoint {passed.Count}/{checkpointCount}", zone);
                break;
            case RaceZone.Type.Finish:
                if (passed.Count < checkpointCount) break;
                Freeze();
                if (sounds) sounds.PlayFinish();
                winPanel.SetActive(true);
                break;
        }
    }

    // Wired to the win panel's "Play Again" button.
    public void Restart()
    {
        winPanel.SetActive(false);
        StartCoroutine(Respawn());
    }

    private IEnumerator Crash()
    {
        Freeze();
        if (sounds) sounds.PlayCrash();
        yield return Fade(0f, 1f);
        yield return Respawn();
    }

    private IEnumerator Respawn()
    {
        // Set both: the transform moves the camera now, the Rigidbody keeps physics in step.
        transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        jet.position = spawnPosition;
        jet.rotation = spawnRotation;
        passed.Clear();

        yield return Fade(screenFade.currentAlpha, 0f);

        jet.isKinematic = false;
        controls.enabled = true;
        frozen = false;
    }

    private void Freeze()
    {
        frozen = true;
        controls.enabled = false; // MoveRotation would still turn a kinematic body
        jet.linearVelocity = Vector3.zero;
        jet.angularVelocity = Vector3.zero;
        jet.isKinematic = true;
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
        {
            screenFade.SetExplicitFade(Mathf.Lerp(from, to, t / fadeSeconds));
            yield return null;
        }

        screenFade.SetExplicitFade(to);
    }
}
