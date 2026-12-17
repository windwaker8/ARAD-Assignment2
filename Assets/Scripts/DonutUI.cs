using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARTrackedImageManager))]
public class DonutScanUI : MonoBehaviour
{
    ARTrackedImageManager imageManager;

    void OnEnable()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
        imageManager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackablesChanged.RemoveListener(OnChanged);
    }

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var trackedImage in args.added)
            trackedImage.gameObject.name = trackedImage.referenceImage.name;
    }
}