using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class SettingsManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject settingsPanel;
    public ModelMenuToggleUI modelMenuToggleUI;

    [Header("Core Refs")]
    public TapPlace_MIN placer;
    public ARPlaneManager planeManager;
    public ARCameraBackground arCameraBackground;
    public Camera mainCamera;

    [Header("Mode Buttons")]
    public Image planeModeButtonImage;
    public Image freeModeButtonImage;

    [Header("Plane Visibility Buttons")]
    public Image showPlanesButtonImage;
    public Image hidePlanesButtonImage;

    [Header("Background Buttons")]
    public Image backgroundOnButtonImage;
    public Image backgroundOffButtonImage;

    [Header("Colors")]
    public Color activeColor = new Color32(96, 150, 255, 255);
    public Color inactiveColor = new Color32(255, 255, 255, 85);

    [Header("Background Colors")]
    public Color darkBackgroundColor = new Color32(60, 60, 60, 255);

    [Header("Panel Animation")]
    public float animationDuration = 0.18f;
    public float closedScale = 0.92f;
    public float openScale = 1.0f;

    private bool planesVisible = true;
    private bool darkBackgroundEnabled = false;
    private bool panelOpen = false;
    private Coroutine panelAnimCoroutine;

    public bool IsOpen => panelOpen;

    void Start()
    {
        if (placer != null)
            UpdateModeUI(placer.usePlanePlacement);
        else
            UpdateModeUI(true);

        UpdatePlanesUI(planesVisible);
        UpdateBackgroundUI(darkBackgroundEnabled);
        ApplyBackgroundMode();
        ApplyPlaneVisibility();

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            settingsPanel.transform.localScale = Vector3.one * openScale;
            panelOpen = true;
        }
    }

    public void ToggleSettingsPanel()
    {
        if (settingsPanel == null) return;

        if (panelOpen)
            CloseSettingsPanel();
        else
            OpenSettingsPanel();
    }

    public void OpenSettingsPanel()
    {
        if (settingsPanel == null) return;

        if (modelMenuToggleUI != null && modelMenuToggleUI.IsOpen)
            modelMenuToggleUI.ClosePanel();

        panelOpen = true;

        if (panelAnimCoroutine != null)
            StopCoroutine(panelAnimCoroutine);

        panelAnimCoroutine = StartCoroutine(AnimateOpen());
    }

    public void CloseSettingsPanel()
    {
        if (settingsPanel == null) return;

        panelOpen = false;

        if (panelAnimCoroutine != null)
            StopCoroutine(panelAnimCoroutine);

        panelAnimCoroutine = StartCoroutine(AnimateClose());
    }

    IEnumerator AnimateOpen()
    {
        settingsPanel.SetActive(true);

        RectTransform rt = settingsPanel.transform as RectTransform;
        if (rt == null) yield break;

        Vector3 start = Vector3.one * closedScale;
        Vector3 end = Vector3.one * openScale;

        rt.localScale = start;

        float t = 0f;
        while (t < animationDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / animationDuration);
            p = 1f - Mathf.Pow(1f - p, 3f);
            rt.localScale = Vector3.LerpUnclamped(start, end, p);
            yield return null;
        }

        rt.localScale = end;
    }

    IEnumerator AnimateClose()
    {
        RectTransform rt = settingsPanel.transform as RectTransform;
        if (rt == null)
        {
            settingsPanel.SetActive(false);
            yield break;
        }

        Vector3 start = rt.localScale;
        Vector3 end = Vector3.one * closedScale;

        float t = 0f;
        while (t < animationDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / animationDuration);
            p = p * p;
            rt.localScale = Vector3.LerpUnclamped(start, end, p);
            yield return null;
        }

        rt.localScale = end;
        settingsPanel.SetActive(false);
    }

    public void SetPlaneMode()
    {
        if (placer != null)
        {
            placer.usePlanePlacement = true;

            if (!darkBackgroundEnabled)
                placer.ExitPreviewMode();
        }

        UpdateModeUI(true);
        Debug.Log("[SettingsManager] Plane mode enabled");
    }

    public void SetFreeMode()
    {
        if (placer != null)
        {
            placer.usePlanePlacement = false;

            if (!darkBackgroundEnabled)
                placer.PlaceOrMoveInFrontOfCamera();
        }

        UpdateModeUI(false);
        Debug.Log("[SettingsManager] Free mode enabled");
    }

    void UpdateModeUI(bool planeModeActive)
    {
        if (planeModeButtonImage != null)
            planeModeButtonImage.color = planeModeActive ? activeColor : inactiveColor;

        if (freeModeButtonImage != null)
            freeModeButtonImage.color = planeModeActive ? inactiveColor : activeColor;
    }

    public void ShowPlanes()
    {
        planesVisible = true;
        ApplyPlaneVisibility();
        UpdatePlanesUI(true);
        Debug.Log("[SettingsManager] Plane visibility ON");
    }

    public void HidePlanes()
    {
        planesVisible = false;
        ApplyPlaneVisibility();
        UpdatePlanesUI(false);
        Debug.Log("[SettingsManager] Plane visibility OFF");
    }

    void ApplyPlaneVisibility()
    {
        if (planeManager == null) return;

        if (darkBackgroundEnabled)
        {
            planeManager.enabled = false;

            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);

            return;
        }

        planeManager.enabled = true;

        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(planesVisible);
    }

    void UpdatePlanesUI(bool showActive)
    {
        if (showPlanesButtonImage != null)
            showPlanesButtonImage.color = showActive ? activeColor : inactiveColor;

        if (hidePlanesButtonImage != null)
            hidePlanesButtonImage.color = showActive ? inactiveColor : activeColor;
    }

    public void SetBackgroundOn()
    {
        darkBackgroundEnabled = true;

        if (placer != null)
            placer.EnterPreviewMode();

        ApplyBackgroundMode();
        ApplyPlaneVisibility();
        UpdateBackgroundUI(true);

        Debug.Log("[SettingsManager] Dark preview background ON");
    }

    public void SetBackgroundOff()
    {
        darkBackgroundEnabled = false;

        if (placer != null)
        {
            placer.ExitPreviewMode();

            if (!placer.usePlanePlacement)
                placer.PlaceOrMoveInFrontOfCamera();
        }

        ApplyBackgroundMode();
        ApplyPlaneVisibility();
        UpdateBackgroundUI(false);

        Debug.Log("[SettingsManager] AR camera background ON");
    }

    void ApplyBackgroundMode()
    {
        if (arCameraBackground != null)
            arCameraBackground.enabled = !darkBackgroundEnabled;

        if (mainCamera != null)
        {
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = darkBackgroundEnabled ? darkBackgroundColor : Color.black;
        }
    }

    void UpdateBackgroundUI(bool darkBgOn)
    {
        if (backgroundOnButtonImage != null)
            backgroundOnButtonImage.color = darkBgOn ? activeColor : inactiveColor;

        if (backgroundOffButtonImage != null)
            backgroundOffButtonImage.color = darkBgOn ? inactiveColor : activeColor;
    }
}