using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class AIAnswerer : MonoBehaviour
{
    [Header("OpenAI")]
    public string OpenAiApiKey = "";
    public string model = "gpt-4o-mini";

    [Range(0f, 1f)]
    public float temperature = 0.2f;

    [Header("Refs")]
    public TapPlace_MIN placer;
    public TMP_Text answerText;
    public GameObject answerPanel;
    public VoiceWhisperLT voiceWhisper;

    [Header("Auto Hide")]
    public float autoHideDelay = 6f;

    [Header("Model Contexts")]
    [TextArea(8, 24)]
    public string heartContextLt =
@"Širdis yra raumeninis organas, pumpuojantis kraują po visą kūną.

Šiame modelyje:
- <b><color=red>Raudona</color></b> spalva pažymėtos kraujagyslės, kuriomis dažniausiai vaizduojamas deguonies prisotintas kraujas.
- <b><color=#4DA6FF>Mėlyna</color></b> spalva pažymėtos kraujagyslės, kuriomis dažniausiai vaizduojamas veninis kraujas.
- Stambios vamzdelio formos struktūros reiškia didžiąsias kraujagysles.
- Smulkesnės šakotos linijos ant širdies paviršiaus vaizduoja vainikines kraujagysles.
- Apatinė didesnė širdies dalis vaizduoja skilvelių sritį, o viršutinė dalis susijusi su prieširdžiais ir didžiosiomis kraujagyslėmis.

Šis modelis skirtas paaiškinti širdies sandarą, kraujagysles ir kraujo tekėjimo kryptis.";

    [TextArea(8, 24)]
    public string covidContextLt =
@"COVID-19 viruso modelis vaizduoja sferinę viruso dalelę su paviršiaus baltymais.

Šiame modelyje:
- Apvali forma reiškia viruso dalelės apvalkalą.
- Paviršiuje esantys išsikišę smaigaliai reiškia spyglio baltymus.
- <b><color=#4DA6FF>Mėlyna</color></b> spalva pažymėti paviršiaus baltymai, kurie padeda virusui prisijungti prie žmogaus ląstelių.
- <b><color=#C28A52>Ruda</color></b> spalva pažymėta pagrindinė viruso dalelės struktūra.

Šis modelis skirtas paaiškinti bendrą viruso sandarą ir jo prisijungimo prie ląstelių principą.";

    [TextArea(8, 24)]
    public string plantCellContextLt =
@"Augalinė ląstelė turi ląstelės sienelę, membraną, branduolį, vakuolę, chloroplastus, mitochondrijas ir kitas organeles.

Šiame modelyje:
- <b><color=green>Žalia</color></b> spalva pažymėta ląstelės sienelė ir kai kurios žalios organelės.
- Didelė pailga <b><color=#7B68EE>violetinė</color></b> struktūra centre reiškia vakuolę.
- <b><color=orange>Oranžinė</color></b> ir <b><color=#C28A52>ruda</color></b>  sluoksniuota struktūra vaizduoja Goldžio aparatą arba vidinių membranų sistemą.
- <b><color=red>Raudona</color></b> spalva branduolio viduje žymi branduolėlį.
- Ovalios <b><color=green>žalios</color></b>  struktūros reiškia chloroplastus, kuriuose vyksta fotosintezė.
- Ovalios <b><color=#4DA6FF>mėlynos</color></b> struktūros su vidinėmis linijomis reiškia mitochondrijas.
- Apvalios ir ovalios formos modelyje dažniausiai reiškia skirtingas ląstelės organeles.

Šis modelis skirtas paaiškinti pagrindines augalinės ląstelės dalis ir jų funkcijas.";

    [TextArea(8, 24)]
    public string animalCellContextLt =
 @"Gyvūninė ląstelė yra eukariotinė ląstelė, turinti branduolį, citoplazmą, mitochondrijas, Goldžio aparatą ir kitas organeles.

Šiame modelyje:
- <b><color=#4DA6FF>Mėlyna</color></b> spalva pažymėta ląstelės membrana ir kai kurios vidinės struktūros.
- <b><color=#D8B6FF>Šviesiai violetinė</color></b> spalva pažymėta citoplazma.
- Centre esantis didelis apvalus branduolys pažymėtas <b><color=#C85A7A>rausvai violetine</color></b> spalva.
- Branduolio viduje matoma <b><color=yellow>geltona</color></b> ovali struktūra reiškia branduolėlį.
- <b><color=#63D297>Žalios</color></b> ovalios struktūros reiškia mitochondrijas arba kitas organeles.
- Sluoksniuotos išlenktos struktūros reiškia Goldžio aparatą arba endoplazminį tinklą.
- Maži taškai modelyje vaizduoja smulkias ląstelės daleles, pavyzdžiui ribosomas.
- Apvalios ir ovalios formos modelyje reiškia skirtingas ląstelės organeles.

Gyvūninė ląstelė neturi ląstelės sienelės ir chloroplastų, todėl jos forma yra lankstesnė negu augalinės ląstelės.

Šis modelis skirtas paaiškinti gyvūninės ląstelės sandarą ir pagrindines jos organeles.";

    [TextArea(8, 24)]
    public string guanineContextLt =
@"Guaninas yra azotinė bazė, randama DNR ir RNR molekulėse.

Šiame modelyje:
- <b><color=black>Juodi</color></b> rutuliai reiškia anglies atomus.
- <b><color=blue>Mėlyni</color></b> rutuliai reiškia azoto atomus.
- <b><color=red>Raudoni</color></b> rutuliai reiškia deguonies atomus.
- <b><color=white>Balti</color></b> rutuliai reiškia vandenilio atomus.
- Rutulio forma reiškia atomą.
- Lazdelės arba jungtys tarp rutulių reiškia cheminius ryšius.
- Žiedinė atomų struktūra rodo guanino molekulės pagrindinį cheminį karkasą.

Šis modelis skirtas parodyti guanino molekulės sandarą ir jos reikšmę genetinėje informacijoje.";

    [TextArea(8, 24)]
    public string mitochondriaContextLt =
    @"Mitochondrija yra organelė, atsakinga už energijos gamybą ląstelėje.

Šiame modelyje:
- Pailga ovali forma reiškia bendrą mitochondrijos struktūrą.
- <b><color=#B8E0B0>Šviesiai žalia</color></b> išorinė dalis pažymi išorinę mitochondrijos membraną.
- <b><color=#E5E09A>Geltonos</color></b> išlenktos vidinės struktūros reiškia kristas – vidinės membranos raukšles.
- <b><color=#8E7CC3>Violetinė</color></b> vidinė sritis reiškia mitochondrijos matricą.
- <b><color=#E6C85C>Geltoni</color></b> rutuliukai modelyje vaizduoja smulkias molekules arba energijos gamyboje dalyvaujančias daleles.
- <b><color=red>Raudoni</color></b>, <b><color=black>juodi</color></b> ir smulkūs spalvoti taškai vaizduoja papildomas molekulines struktūras.
- Linijinės ir banguotos struktūros mitochondrijos centre vaizduoja vidines genetines arba baltymines struktūras.
- Sluoksniuotos ir raukšlėtos formos padeda padidinti energijos gamybos paviršiaus plotą.

Mitochondrijose vyksta ląstelinis kvėpavimas ir ATP energijos gamyba.

Šis modelis skirtas paaiškinti mitochondrijos sandarą ir jos vaidmenį energijos apykaitoje.";

    [TextArea(8, 24)]
    public string atpContextLt =
@"ATP, arba adenozintrifosfatas, yra pagrindinė energiją kaupianti ir perduodanti molekulė ląstelėje.

Šiame modelyje:
- <b><color=green>Žali</color></b> rutuliai reiškia fosforo atomus arba fosfato grupes.
- <b><color=red>Raudoni</color></b> rutuliai reiškia deguonies atomus.
- <b><color=blue>Mėlyni</color></b> rutuliai reiškia azoto atomus.
- <b><color=black>Juodi</color></b> rutuliai reiškia anglies atomus.
- <b><color=white>Balti</color></b> rutuliai reiškia vandenilio atomus.
- Rutulio forma reiškia atomą.
- Lazdelės arba jungtys tarp rutulių reiškia cheminius ryšius.
- Juoda linija vaizduoja molekulės cheminį karkasą ir atomų jungčių struktūrą.
- Trijų fosfato grupių dalis yra svarbi, nes jose kaupiama ir perduodama energija.

Šis modelis skirtas paaiškinti ATP molekulės sandarą ir jos svarbą gyvybiniams procesams.";

    Coroutine autoHideCoroutine;

    void Start()
    {
        HideAnswerPanel();
    }

    public void Ask(string userQuestionLt)
    {
        HideAnswerPanel();

        if (string.IsNullOrWhiteSpace(OpenAiApiKey))
        {
            if (answerText != null)
                answerText.text = "Nepavyko gauti AI atsakymo: API key tuščias.";

            ShowAnswerPanel();

            if (voiceWhisper != null)
                voiceWhisper.ResetToReadyState();

            Debug.LogError("[AIAnswerer] OpenAI API key tuščias.");
            return;
        }

        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (answerText != null)
                answerText.text = "Nėra interneto ryšio.";

            ShowAnswerPanel();

            if (voiceWhisper != null)
                voiceWhisper.ResetToReadyState();

            return;
        }

        if (string.IsNullOrWhiteSpace(userQuestionLt))
        {
            if (voiceWhisper != null)
                voiceWhisper.ResetToReadyState();
            return;
        }

        StartCoroutine(AskCoroutine(userQuestionLt));
    }

    IEnumerator AskCoroutine(string userQuestionLt)
    {
        string activeModelName = GetActiveModelName();
        string activeContext = GetContextForModel(activeModelName);

        string systemPrompt =
$@"Tu esi edukacinis asistentas lietuvių kalba.
Atsakinėji apie pasirinktą 3D gamtos mokslų modelį papildytoje realybėje.

Aktyvus modelis: {activeModelName}

Taisyklės:
- Atsakyk trumpai ir aiškiai, 2–4 sakiniais.
- Remkis tik pateiktu aktyvaus modelio kontekstu.
- Jei klausimas nesusijęs su aktyviu modeliu, pasakyk, kad šiuo metu paaiškini pasirinktą modelį.
- Jei trūksta informacijos, taip ir parašyk.
- Jei atsakyme minima spalva, tik spalvos žodį formatuok TMP Rich Text žymomis. Visada formatuok spalvos žodį.
- Spalvos žodis turi būti paryškintas ir nuspalvintas, pvz.: <b><color=red>raudona</color></b>.
- Visa kita teksto dalis turi likti įprasta.
- Jei atsakai apie formas, paaiškink ką reiškia rutuliai, ovalai, smaigaliai, linijos ar jungtys.
- Nenaudok markdown simbolių, tokių kaip ** arba #. Naudok tik TMP žymas <b> ir <color>.
- Nepridėk informacijos, kurios nėra kontekste.

KONTEKSTAS:
{activeContext}";

        var payload = new ChatRequest
        {
            model = model,
            temperature = temperature,
            messages = new[]
            {
                new ChatMessage { role = "system", content = systemPrompt },
                new ChatMessage { role = "user", content = userQuestionLt }
            }
        };

        string jsonBody = JsonUtility.ToJson(payload);

        using (UnityWebRequest req = new UnityWebRequest("https://api.openai.com/v1/chat/completions", "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonBody));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("Authorization", "Bearer " + OpenAiApiKey);
            req.timeout = 60;

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    if (answerText != null)
                        answerText.text = "Nėra interneto ryšio.";
                }
                else
                {
                    if (answerText != null)
                        answerText.text = "Nepavyko pasiekti dirbtinio intelekto paslaugos.";
                }

                ShowAnswerPanel();

                if (voiceWhisper != null)
                    voiceWhisper.ResetToReadyState();

                yield break;
            }

            string resp = req.downloadHandler.text;
            string answer = ExtractAssistantText(resp);

            if (answerText != null)
                answerText.text = answer;

            ShowAnswerPanel();

            if (voiceWhisper != null)
                voiceWhisper.ResetToReadyState();
        }
    }

    void ShowAnswerPanel()
    {
        if (answerPanel != null)
            answerPanel.SetActive(true);

        if (autoHideCoroutine != null)
            StopCoroutine(autoHideCoroutine);

        autoHideCoroutine = StartCoroutine(AutoHidePanelAfterDelay());
    }

    IEnumerator AutoHidePanelAfterDelay()
    {
        yield return new WaitForSeconds(autoHideDelay);
        HideAnswerPanel();
    }

    void HideAnswerPanel()
    {
        if (autoHideCoroutine != null)
        {
            StopCoroutine(autoHideCoroutine);
            autoHideCoroutine = null;
        }

        if (answerText != null)
            answerText.text = "";

        if (answerPanel != null)
            answerPanel.SetActive(false);
    }

    public void HideAnswerPanelPublic()
    {
        HideAnswerPanel();
    }

    string GetActiveModelName()
    {
        if (placer == null || placer.modelPrefabs == null || placer.modelPrefabs.Length == 0)
            return "Modelis";

        int idx = Mathf.Clamp(placer.selectedIndex, 0, placer.modelPrefabs.Length - 1);
        GameObject prefab = placer.modelPrefabs[idx];
        return prefab != null ? prefab.name : "Modelis";
    }

    string GetContextForModel(string modelName)
    {
        string m = modelName.ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("_", "");

        if (m.Contains("heart") || m.Contains("sird"))
            return heartContextLt;

        if (m.Contains("covid") || m.Contains("virus"))
            return covidContextLt;

        if (m.Contains("plantcell") || m.Contains("plant") || m.Contains("augal"))
            return plantCellContextLt;

        if (m.Contains("animalcell") || m.Contains("animal") || m.Contains("gyvun"))
            return animalCellContextLt;

        if (m.Contains("guanine") || m.Contains("guanin"))
            return guanineContextLt;

        if (m.Contains("mitochondria") || m.Contains("mitochondr") || m.Contains("mitochondrij"))
            return mitochondriaContextLt;

        if (m == "atp" || m.Contains("atpmolecule") || m.Contains("atpmolekul"))
            return atpContextLt;

        return "Šiam modeliui dar nėra pridėtas konkretus edukacinis aprašymas.";
    }

    string ExtractAssistantText(string json)
    {
        int i = json.IndexOf("\"content\"");
        if (i < 0) return "Nepavyko nuskaityti atsakymo.";

        i = json.IndexOf(':', i);
        if (i < 0) return "Nepavyko nuskaityti atsakymo.";

        int q1 = json.IndexOf('"', i + 1);
        if (q1 < 0) return "Nepavyko nuskaityti atsakymo.";

        int q2 = q1 + 1;
        while (q2 < json.Length)
        {
            q2 = json.IndexOf('"', q2);
            if (q2 < 0) break;
            if (json[q2 - 1] != '\\') break;
            q2++;
        }

        if (q2 < 0) return "Nepavyko nuskaityti atsakymo.";

        string raw = json.Substring(q1 + 1, q2 - q1 - 1);
        return UnescapeJsonString(raw);
    }

    string UnescapeJsonString(string s)
    {
        return s.Replace("\\n", "\n")
                .Replace("\\t", "\t")
                .Replace("\\\"", "\"")
                .Replace("\\\\", "\\");
    }

    [Serializable]
    class ChatRequest
    {
        public string model;
        public float temperature;
        public ChatMessage[] messages;
    }

    [Serializable]
    class ChatMessage
    {
        public string role;
        public string content;
    }
}