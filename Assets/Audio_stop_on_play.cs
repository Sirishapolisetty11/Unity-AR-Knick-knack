using UnityEngine;
using Vuforia;

public class TargetTrackingState : MonoBehaviour
{
    private ObserverBehaviour observerBehaviour;

    public bool IsTracked { get; private set; }

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
            UpdateTrackingFlag(observerBehaviour.TargetStatus);
        }
    }

    void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        UpdateTrackingFlag(targetStatus);
    }

    private void UpdateTrackingFlag(TargetStatus targetStatus)
    {
        IsTracked =
            targetStatus.Status == Status.TRACKED ||
            targetStatus.Status == Status.EXTENDED_TRACKED;
    }
}