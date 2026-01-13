using UnityEngine;
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform _panel;
    private Rect _lastSafeArea = Rect.zero;
    private ScreenOrientation _lastOrientation = ScreenOrientation.AutoRotation;
    private Vector2Int _lastResolution = Vector2Int.zero;
    private void Awake()
    {
        _panel = GetComponent<RectTransform>();
        ApplySafeArea();
    }
    private void OnEnable()
    {
        ApplySafeArea();
    }
    // Ekran boyutu / orientation deðiþince tekrar uygula
    private void OnRectTransformDimensionsChange()
    {
        ApplySafeArea();
    }
    private void ApplySafeArea()
    {
        // BURASI ÖNEMLÝ: Null korumasý
        if (_panel == null)
        {
            _panel = GetComponent<RectTransform>();
            if (_panel == null)
            {
                // UI objesi deðilse veya bir sorun varsa sessizce çýk
                return;
            }
        }
        Rect safeArea = Screen.safeArea;
        if (safeArea == _lastSafeArea
            && Screen.orientation == _lastOrientation
            && _lastResolution.x == Screen.width
            && _lastResolution.y == Screen.height)
        {
            return; // Deðiþiklik yok
        }
        _lastSafeArea = safeArea;
        _lastOrientation = Screen.orientation;
        _lastResolution = new Vector2Int(Screen.width, Screen.height);
        // Safe area -> anchor
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        _panel.anchorMin = anchorMin;
        _panel.anchorMax = anchorMax;
        _panel.offsetMin = Vector2.zero;
        _panel.offsetMax = Vector2.zero;
    }
}