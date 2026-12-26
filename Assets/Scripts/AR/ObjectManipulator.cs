using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TMPro;

// Вешается на объект в сцене, рядом с ObjectPlacementController.
// 1 палец: переместить. 2 пальца: повернуть и изменить размер.
public class ObjectManipulator : MonoBehaviour
{
    [SerializeField] private float minScale = 0.25f;   // во сколько раз можно уменьшить
    [SerializeField] private float maxScale = 3f;      // во сколько раз можно увеличить

    [SerializeField] private ObjectPlacementController placement;

    private Transform target;                          // установленный детектор
    private Vector3 initialScale;
    private Vector3 anchorLocal;                       // середина дна объекта
    private float scale = 1f;
    private bool ready;                                // палец после установки уже убран
    private readonly List<RaycastResult> uiHits = new();

    private void OnEnable() => EnhancedTouchSupport.Enable();
    private void OnDisable() => EnhancedTouchSupport.Disable();

    private void Update()
    {
        // Изменять можно только после установки и до нажатия «Готово»
        if (placement == null || !placement.IsEditing)
        {
            ready = false;
            return;
        }

        if (target == null) Remember(placement.PlacedObject.transform);

        var touches = Touch.activeTouches;

        // Тап, которым поставили объект, не должен его двигать
        if (!ready)
        {
            ready = touches.Count == 0;
            return;
        }

        if (touches.Count == 0 || IsOverUI(touches[0].startScreenPosition)) return;

        if (touches.Count == 1) Move(touches[0]);
        else RotateAndScale(touches[0], touches[1]);
    }

    // Запоминаем исходный размер и середину дна объекта
    private void Remember(Transform placed)
    {
        target = placed;
        initialScale = target.localScale;
        scale = 1f;

        var renderers = target.GetComponentsInChildren<Renderer>();
        var bounds = new Bounds(target.position, Vector3.zero);
        if (renderers.Length > 0) bounds = renderers[0].bounds;
        foreach (var r in renderers) bounds.Encapsulate(r.bounds);

        // Ваш скрипт ставит на плоскость точку отсчёта (pivot) модели.
        // Поднимаем объект так, чтобы на плоскости оказалось дно.
        float lift = target.position.y - bounds.min.y;
        target.position += Vector3.up * lift;

        // Середину дна берём уже после подъёма
        anchorLocal = target.InverseTransformPoint(
            new Vector3(bounds.center.x, bounds.min.y + lift, bounds.center.z));
    }

    private void Move(Touch touch)
    {
        // Двигаем по горизонтальной плоскости на высоте дна объекта
        var floor = new Plane(Vector3.up, target.TransformPoint(anchorLocal));
        Vector2 current = touch.screenPosition;
        Vector2 previous = current - touch.delta;

        if (TryPoint(floor, previous, out var from) && TryPoint(floor, current, out var to))
            target.position += to - from;
    }

    private static bool TryPoint(Plane floor, Vector2 screenPoint, out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPoint);
        bool hit = floor.Raycast(ray, out float distance) && distance < 10f;
        point = hit ? ray.GetPoint(distance) : Vector3.zero;
        return hit;
    }

    private void RotateAndScale(Touch a, Touch b)
    {
        Vector2 now = b.screenPosition - a.screenPosition;
        Vector2 before = (b.screenPosition - b.delta) - (a.screenPosition - a.delta);
        if (before.magnitude < 1f) return;

        // Поворот только вокруг вертикальной оси
        float angle = Vector2.SignedAngle(before, now);
        target.RotateAround(target.TransformPoint(anchorLocal), Vector3.up, -angle);

        // Масштаб: дно объекта остаётся на месте
        Vector3 anchor = target.TransformPoint(anchorLocal);
        scale = Mathf.Clamp(scale * now.magnitude / before.magnitude, minScale, maxScale);
        target.localScale = initialScale * scale;
        target.position += anchor - target.TransformPoint(anchorLocal);
    }

    private bool IsOverUI(Vector2 position)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = position };
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits.Count > 0;
    }
}
