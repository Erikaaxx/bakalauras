using System.Collections;
using UnityEngine;

public class ModelMenuToggleUI : MonoBehaviour
{
    [Header("Refs")]
    public GameObject modelsPanel;
    public SettingsManager settingsManager;

    [Header("Animation")]
    public float animationDuration = 0.18f;
    public float closedScale = 0.92f;
    public float openScale = 1.0f;

    private bool isOpen = false;
    private Coroutine panelAnimCoroutine;

    public bool IsOpen => isOpen;

    void Start()
    {
        if (modelsPanel != null && modelsPanel.activeSelf)
        {
            modelsPanel.transform.localScale = Vector3.one * openScale;
            isOpen = true;
        }
    }

    public void TogglePanel()
    {
        if (modelsPanel == null) return;

        if (isOpen)
            ClosePanel();
        else
            OpenPanel();
    }

    public void OpenPanel()
    {
        if (modelsPanel == null) return;

        if (settingsManager != null && settingsManager.IsOpen)
            settingsManager.CloseSettingsPanel();

        isOpen = true;

        if (panelAnimCoroutine != null)
            StopCoroutine(panelAnimCoroutine);

        panelAnimCoroutine = StartCoroutine(AnimateOpen());
    }

    public void ClosePanel()
    {
        if (modelsPanel == null) return;

        isOpen = false;

        if (panelAnimCoroutine != null)
            StopCoroutine(panelAnimCoroutine);

        panelAnimCoroutine = StartCoroutine(AnimateClose());
    }

    IEnumerator AnimateOpen()
    {
        modelsPanel.SetActive(true);

        RectTransform rt = modelsPanel.transform as RectTransform;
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
        RectTransform rt = modelsPanel.transform as RectTransform;
        if (rt == null)
        {
            modelsPanel.SetActive(false);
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
        modelsPanel.SetActive(false);
    }
}