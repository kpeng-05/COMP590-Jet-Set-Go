using Oculus.Interaction.HandGrab;
using UnityEngine;

public class ReleaseHandGrabAtDistance : MonoBehaviour
{
    [SerializeField] private HandGrabInteractor handInteractor;
    [SerializeField] private HandGrabInteractable joystick;
    [SerializeField] private float releaseDistance = 0.25f;

    private void Update()
    {
        if (handInteractor == null || joystick == null || joystick.Colliders == null)
            return;

        if (handInteractor.SelectedInteractable != joystick)
            return;

        Transform handPoint = handInteractor.PinchPoint != null
            ? handInteractor.PinchPoint
            : handInteractor.WristPoint;

        if (handPoint == null)
            return;

        float closestDistance = float.PositiveInfinity;
        foreach (Collider targetCollider in joystick.Colliders)
        {
            if (targetCollider == null || !targetCollider.enabled)
                continue;

            Vector3 closestPoint = targetCollider.ClosestPoint(handPoint.position);
            closestDistance = Mathf.Min(closestDistance,
                Vector3.Distance(handPoint.position, closestPoint));
        }

        if (closestDistance > releaseDistance)
        {
            handInteractor.ForceRelease();
        }
    }
}
