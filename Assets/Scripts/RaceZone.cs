using UnityEngine;

// Invisible trigger "plane". JetRace reacts when the jet crosses it.
[RequireComponent(typeof(BoxCollider))]
public class RaceZone : MonoBehaviour
{
    public enum Type { Kill, Checkpoint, Finish }

    public Type type = Type.Checkpoint;

    private void Reset() => GetComponent<BoxCollider>().isTrigger = true;

    // Editor-only outline, so the zones can be placed even though the game never draws them.
    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = type == Type.Kill ? Color.red : type == Type.Checkpoint ? Color.yellow : Color.green;
        Gizmos.DrawWireCube(box.center, box.size);
    }
}
