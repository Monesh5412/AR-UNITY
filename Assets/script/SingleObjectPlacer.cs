using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SingleObjectPlacer : MonoBehaviour
{
    public GameObject prefab; // Assign your prefab in Inspector (e.g., Modern Chair)

    private ARRaycastManager raycastManager;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        // Automatically find ARRaycastManager in the scene
        raycastManager = FindObjectOfType<ARRaycastManager>();

        if (raycastManager == null)
        {
            Debug.LogError("ARRaycastManager not found in scene! Add it to AR Session Origin.");
        }
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            GameObject newObject = Instantiate(prefab, hitPose.position, hitPose.rotation);
            spawnedObjects.Add(newObject);
        }
    }

    // Deletes the last spawned object
    public void DeleteLastObject()
    {
        if (spawnedObjects.Count > 0)
        {
            GameObject lastObj = spawnedObjects[spawnedObjects.Count - 1];
            Destroy(lastObj);
            spawnedObjects.RemoveAt(spawnedObjects.Count - 1);
        }
    }

    // Deletes all spawned objects
    public void DeleteAllObjects()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedObjects.Clear();
    }
}
