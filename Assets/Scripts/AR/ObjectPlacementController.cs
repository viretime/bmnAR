using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class ObjectPlacementController : MonoBehaviour
{
    private enum PlacementState { WaitingForTap, Editing, Locked }

    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;

    [Header("Object Settings")]
    [SerializeField] private GameObject objectPrefab;

    [Header("UI")]
    [SerializeField] private Button confirmButton;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject placedObject;
    private PlacementState state = PlacementState.WaitingForTap;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (state != PlacementState.WaitingForTap) return;
        if (Touch.activeTouches.Count == 0) return;

        Touch touch = Touch.activeTouches[0];
        if (touch.phase != TouchPhase.Began) return;
        if (EventSystem.current.IsPointerOverGameObject(touch.touchId)) return;

        if (raycastManager.Raycast(touch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            PlaceObject(hits[0].pose);
        }
    }

    private void PlaceObject(Pose pose)
    {
        placedObject = Instantiate(objectPrefab, pose.position, pose.rotation);
        state = PlacementState.Editing;
        confirmButton.gameObject.SetActive(true);
    }

    public void ConfirmPlacement()
    {
        state = PlacementState.Locked;
        confirmButton.gameObject.SetActive(false);
    }
}