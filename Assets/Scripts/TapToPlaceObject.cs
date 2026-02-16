using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class TapToPlaceObject : MonoBehaviour
{
    [Header("Placement")]
    public GameObject placeablePrefab;

    [Header("AR Managers (from XR Origin)")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    private GameObject spawnedObject;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        // do nothing if object already placed
        if (spawnedObject != null)
            return;

        // touch detection
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (raycastManager.Raycast(Input.GetTouch(0).position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;

                // spawn object
                spawnedObject = Instantiate(placeablePrefab, hitPose.position, hitPose.rotation);

                // stop further plane detection
                planeManager.enabled = false;

                foreach (var plane in planeManager.trackables)
                {
                    plane.gameObject.SetActive(false);
                }
            }
        }
    }
}
