using UnityEngine;
using UnityEngine.EventSystems;

public class VoiceButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Refs")]
    public VoiceWhisperLT voiceWhisper;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (voiceWhisper != null)
            voiceWhisper.BeginRecordingFromUI();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (voiceWhisper != null)
            voiceWhisper.EndRecordingFromUI();
    }
}