using UnityEngine;
using UnityEngine.InputSystem;

public class ViewRightHover : MonoBehaviour
{
    [SerializeField] private RoomViewController roomViewController;

    private RectTransform rectTransform;
    private Canvas parentCanvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    private void Update()
    {
        if (roomViewController == null || rectTransform == null)
            return;

        if (Mouse.current == null)
            return;

        if (!roomViewController.CanChangeView())
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Camera uiCamera = null;

        if (parentCanvas != null &&
            parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = parentCanvas.worldCamera;
        }

        if (RectTransformUtility.RectangleContainsScreenPoint(
            rectTransform,
            mousePosition,
            uiCamera))
        {
            roomViewController.MoveToRightView();
        }
    }
}