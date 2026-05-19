using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ARRaycastManager))]
public class TapPlace_MIN : MonoBehaviour
{
    [Header("AR")]
    public ARRaycastManager raycaster;

    [Header("Refs")]
    public AIAnswerer aiAnswerer;

    [Header("Models (10 prefabų)")]
    public GameObject[] modelPrefabs;
    [Tooltip("Kurį modelį statyti (0..9)")]
    public int selectedIndex = 0;

    [Header("Model Default Scales")]
    public Vector3[] modelDefaultScales;

    [Header("Placement Mode")]
    public bool usePlanePlacement = true;

    [Header("Free Placement")]
    public float freePlacementDistance = 0.8f;

    [Header("Preview / Background Mode")]
    public bool previewMode = false;
    public float previewDistance = 1.0f;
    public float previewVerticalOffset = -0.05f;

    [Header("Last placed")]
    public GameObject lastPlaced;

    static readonly List<ARRaycastHit> hits = new();

    void Awake()
    {
        if (!raycaster) raycaster = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (previewMode)
            return;

        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

        if (touch.phase != TouchPhase.Began) return;

        if (!usePlanePlacement)
        {
            PlaceOrMoveInFrontOfCamera();
            return;
        }

        if (raycaster.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            PlaceOrMoveObject(hitPose);
        }
        else
        {
            Debug.Log("[TapPlace_MIN] No plane hit!");
        }
    }

    public void SetSelectedIndex(int index)
    {
        selectedIndex = Mathf.Clamp(index, 0, (modelPrefabs?.Length ?? 1) - 1);
        Debug.Log($"[TapPlace_MIN] Selected index={selectedIndex}");

        if (aiAnswerer != null)
            aiAnswerer.HideAnswerPanelPublic();

        if (lastPlaced != null)
        {
            ReplacePlacedWithSelected();
        }

        if (previewMode)
        {
            MoveModelToPreviewPosition();
        }
    }

    public void PlaceOrMoveInFrontOfCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 position = cam.transform.position + cam.transform.forward * freePlacementDistance;

        Vector3 forward = -cam.transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        Quaternion rotation = Quaternion.LookRotation(forward);
        Pose freePose = new Pose(position, rotation);

        PlaceOrMoveObject(freePose);
        Debug.Log("[TapPlace_MIN] Free placement used");
    }

    public void EnterPreviewMode()
    {
        previewMode = true;

        if (lastPlaced == null)
        {
            GameObject prefabToPlace = GetSelectedPrefab();
            if (prefabToPlace == null)
            {
                Debug.LogError("[TapPlace_MIN] modelPrefabs tuščias.");
                return;
            }

            Camera cam = Camera.main;
            if (cam == null) return;

            Vector3 position = cam.transform.position + cam.transform.forward * previewDistance;
            position += cam.transform.up * previewVerticalOffset;

            Vector3 forward = -cam.transform.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.001f)
                forward = Vector3.forward;

            Quaternion rotation = Quaternion.LookRotation(forward);

            lastPlaced = Instantiate(prefabToPlace, position, rotation);
            ApplySelectedModelScale(lastPlaced);
            EnsureCollider(lastPlaced);
        }
        else
        {
            MoveModelToPreviewPosition();
        }

        Debug.Log("[TapPlace_MIN] Preview mode enabled");
    }

    public void ExitPreviewMode()
    {
        previewMode = false;
        Debug.Log("[TapPlace_MIN] Preview mode disabled");
    }

    public void MoveModelToPreviewPosition()
    {
        if (lastPlaced == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 position = cam.transform.position + cam.transform.forward * previewDistance;
        position += cam.transform.up * previewVerticalOffset;

        lastPlaced.transform.position = position;
    }

    void PlaceOrMoveObject(Pose pose)
    {
        if (lastPlaced == null)
        {
            GameObject prefabToPlace = GetSelectedPrefab();
            if (prefabToPlace == null)
            {
                Debug.LogError("[TapPlace_MIN] modelPrefabs tuščias. Įdėk prefab'us Inspector'iuje.");
                return;
            }

            lastPlaced = Instantiate(prefabToPlace, pose.position, pose.rotation);
            ApplySelectedModelScale(lastPlaced);
            EnsureCollider(lastPlaced);
            Debug.Log($"[TapPlace_MIN] Object placed! ({prefabToPlace.name})");
        }
        else
        {
            lastPlaced.transform.SetPositionAndRotation(pose.position, pose.rotation);
            Debug.Log("[TapPlace_MIN] Object moved!");
        }
    }

    void ReplacePlacedWithSelected()
    {
        GameObject prefabToPlace = GetSelectedPrefab();
        if (prefabToPlace == null)
        {
            Debug.LogError("[TapPlace_MIN] Negaliu pakeisti – modelPrefabs tuščias.");
            return;
        }

        Vector3 pos = Vector3.zero;
        Quaternion rot = Quaternion.identity;

        if (lastPlaced != null)
        {
            pos = lastPlaced.transform.position;
            rot = lastPlaced.transform.rotation;
            Destroy(lastPlaced);
        }

        lastPlaced = Instantiate(prefabToPlace, pos, rot);
        ApplySelectedModelScale(lastPlaced);
        EnsureCollider(lastPlaced);

        Debug.Log($"[TapPlace_MIN] Replaced with: {prefabToPlace.name}");
    }

    GameObject GetSelectedPrefab()
    {
        if (modelPrefabs == null || modelPrefabs.Length == 0) return null;
        int idx = Mathf.Clamp(selectedIndex, 0, modelPrefabs.Length - 1);
        return modelPrefabs[idx];
    }

    void ApplySelectedModelScale(GameObject obj)
    {
        if (obj == null) return;

        if (modelDefaultScales != null &&
            selectedIndex >= 0 &&
            selectedIndex < modelDefaultScales.Length &&
            modelDefaultScales[selectedIndex] != Vector3.zero)
        {
            obj.transform.localScale = modelDefaultScales[selectedIndex];
        }
        else
        {
            if (obj.transform.localScale.magnitude < 1e-3f)
                obj.transform.localScale = Vector3.one * 0.1f;
        }
    }

    void EnsureCollider(GameObject obj)
    {
        if (obj == null) return;

        if (!obj.TryGetComponent<Collider>(out _))
            obj.AddComponent<BoxCollider>();
    }
}