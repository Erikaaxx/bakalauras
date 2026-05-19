using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class VoiceWhisperLT : MonoBehaviour
{
    [Header("OpenAI")]
    public string OpenAiApiKey = "";

    [Header("Refs")]
    public TapPlace_MIN placer;
    public AIAnswerer ai;
    public TMP_Text statusText;
    public Image voiceButtonImage;

    [Header("Record Settings")]
    public int sampleRate = 16000;
    public int maxRecordSeconds = 15;

    [Header("Commands")]
    public float scaleUpFactor = 1.2f;
    public float scaleDownFactor = 1f / 1.2f;
    public float rotateStepDeg = 30f;

    [Header("Button Colors")]
    public Color readyColor = new Color32(255, 255, 255, 210);
    public Color recordingColor = new Color32(220, 60, 60, 230);
    public Color sendingColor = new Color32(245, 190, 60, 230);

    [Header("Pulse Animation")]
    public float pulseSpeed = 6f;
    public float pulseAmount = 0.05f;

    [Header("Auto Reset")]
    public float statusResetDelay = 2.5f;

    private AudioClip recording;
    private bool isRecording;
    private float recordStartTime;
    private Coroutine readyResetCoroutine;

    IEnumerator Start()
    {
        SetButtonColor(readyColor);
        UpdateStatus("Prašomas mikrofono leidimas...");

        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);

        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            UpdateStatus("Nėra mikrofono leidimo.");
            SetButtonColor(readyColor);
        }
        else
        {
            ResetToReadyState();
        }
    }

    void Update()
    {
        if (voiceButtonImage == null) return;

        if (isRecording)
        {
            float scale = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
            voiceButtonImage.transform.localScale = new Vector3(scale, scale, scale);
        }
        else
        {
            voiceButtonImage.transform.localScale = Vector3.one;
        }
    }

    public void BeginRecordingFromUI()
    {
        if (isRecording) return;

        CancelReadyReset();

        if (string.IsNullOrEmpty(OpenAiApiKey))
        {
            UpdateStatus("API key tuščias.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            UpdateStatus("Nėra interneto ryšio.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (!Application.HasUserAuthorization(UserAuthorization.Microphone) || Microphone.devices.Length == 0)
        {
            UpdateStatus("Mikrofonas neprieinamas.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        recording = Microphone.Start(null, false, maxRecordSeconds, sampleRate);
        recordStartTime = Time.unscaledTime;
        isRecording = true;

        UpdateStatus("Įrašoma...");
        SetButtonColor(recordingColor);
    }

    public void EndRecordingFromUI()
    {
        if (!isRecording) return;

        isRecording = false;

        int samples = Mathf.FloorToInt((Time.unscaledTime - recordStartTime) * sampleRate);
        Microphone.End(null);

        if (samples < sampleRate * 0.4f)
        {
            UpdateStatus("Įrašas per trumpas.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        float[] data = new float[samples * recording.channels];
        recording.GetData(data, 0);
        var wav = WavEncoder.FromFloatArray(data, recording.channels, sampleRate);

        UpdateStatus("Siunčiama balso apdorojimui.");
        SetButtonColor(sendingColor);
        StartCoroutine(SendToWhisper(wav));
        recording = null;
    }

    IEnumerator SendToWhisper(byte[] wavBytes)
    {
        const string url = "https://api.openai.com/v1/audio/transcriptions";

        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavBytes, "voice.wav", "audio/wav");
        form.AddField("model", "whisper-1");
        form.AddField("language", "lt");
        form.AddField("response_format", "json");

        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            req.timeout = 60;
            req.SetRequestHeader("Authorization", "Bearer " + OpenAiApiKey);

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    UpdateStatus("Nėra interneto ryšio.");
                }
                else
                {
                    UpdateStatus("Nepavyko pasiekti balso atpažinimo paslaugos.");
                }

                SetButtonColor(readyColor);
                ScheduleReadyReset();
                yield break;
            }

            string json = req.downloadHandler.text;
            string text = ExtractTextField(json);

            if (string.IsNullOrWhiteSpace(text))
            {
                UpdateStatus("Balsinė užklausa neatpažinta.");
                SetButtonColor(readyColor);
                ScheduleReadyReset();
                yield break;
            }

            HandleCommandLT(text.ToLowerInvariant());
        }
    }

    string ExtractTextField(string json)
    {
        int i = json.IndexOf("\"text\"");
        if (i < 0) return null;
        i = json.IndexOf(':', i);
        if (i < 0) return null;

        int q1 = json.IndexOf('"', i + 1);
        if (q1 < 0) return null;

        int q2 = json.IndexOf('"', q1 + 1);
        if (q2 < 0) return null;

        return json.Substring(q1 + 1, q2 - q1 - 1);
    }

    void HandleCommandLT(string t)
    {
        if (placer == null || placer.lastPlaced == null)
        {
            UpdateStatus("Pirma pastatykite modelį.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        var obj = placer.lastPlaced;

        if (t.Contains("padidink") || t.Contains("didink") || t.Contains("didesn"))
        {
            ChangeScale(obj, scaleUpFactor);
            UpdateStatus("Objektas padidintas.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (t.Contains("sumažink") || t.Contains("mazink") || t.Contains("mažesn"))
        {
            ChangeScale(obj, scaleDownFactor);
            UpdateStatus("Objektas sumažintas.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (t.Contains("kair") || t.Contains("kaire"))
        {
            RotateY(obj, -rotateStepDeg);
            UpdateStatus("Pasukta į kairę.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (t.Contains("dešin") || t.Contains("desin"))
        {
            RotateY(obj, rotateStepDeg);
            UpdateStatus("Pasukta į dešinę.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
            return;
        }

        if (ai != null)
        {
            UpdateStatus("Klausimas perduodamas dirbtiniam intelektui.");
            SetButtonColor(sendingColor);
            ai.Ask(t);
        }
        else
        {
            UpdateStatus("Nėra priskirto dirbtinio intelekto.");
            SetButtonColor(readyColor);
            ScheduleReadyReset();
        }
    }

    void ChangeScale(GameObject obj, float factor)
    {
        var s = obj.transform.localScale.x * factor;
        s = Mathf.Clamp(s, 0.05f, 0.6f);
        obj.transform.localScale = new Vector3(s, s, s);
    }

    void RotateY(GameObject obj, float deg)
    {
        obj.transform.Rotate(0f, deg, 0f, Space.World);
    }

    float TryParseNumber(string txt)
    {
        var parts = txt.Split(' ', '\t', ',', '.', ';', ':');
        foreach (var p in parts)
            if (float.TryParse(p.Replace(',', '.'), out var v)) return v;
        return 0f;
    }

    void UpdateStatus(string newStatus)
    {
        if (statusText != null)
            statusText.text = newStatus;
    }

    public void ResetToReadyState()
    {
        CancelReadyReset();
        UpdateStatus("Paruošta. Laikykite nuspaudę mikrofoną.");
        SetButtonColor(readyColor);

        if (voiceButtonImage != null)
            voiceButtonImage.transform.localScale = Vector3.one;
    }

    void ScheduleReadyReset()
    {
        CancelReadyReset();
        readyResetCoroutine = StartCoroutine(ResetReadyAfterDelay());
    }

    void CancelReadyReset()
    {
        if (readyResetCoroutine != null)
        {
            StopCoroutine(readyResetCoroutine);
            readyResetCoroutine = null;
        }
    }

    IEnumerator ResetReadyAfterDelay()
    {
        yield return new WaitForSeconds(statusResetDelay);
        ResetToReadyState();
    }

    void SetButtonColor(Color newColor)
    {
        if (voiceButtonImage != null)
            voiceButtonImage.color = newColor;
    }
}