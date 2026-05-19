using UnityEngine;

public class ModelSelectorUI : MonoBehaviour
{
    [Header("Refs")]
    public TapPlace_MIN placer;

    [Header("UI")]
    public int buttonWidth = 280;
    public int buttonHeight = 60;
    public int margin = 20;

    void OnGUI()
    {
        if (placer == null)
        {
            GUI.Label(new Rect(margin, margin, Screen.width - 2 * margin, 40),
                "ModelSelectorUI: nepriskirtas 'placer' (TapPlace_MIN).");
            return;
        }

        if (placer.modelPrefabs == null || placer.modelPrefabs.Length == 0)
        {
            GUI.Label(new Rect(margin, margin, Screen.width - 2 * margin, 40),
                "TapPlace_MIN.modelPrefabs tuščias.");
            return;
        }

        string selName = placer.modelPrefabs[Mathf.Clamp(placer.selectedIndex, 0, placer.modelPrefabs.Length - 1)].name;
        GUI.Label(new Rect(margin, margin, Screen.width - 2 * margin, 40),
            $"Pasirinkta: [{placer.selectedIndex}] {selName}");

        for (int i = 0; i < placer.modelPrefabs.Length; i++)
        {
            string label = $"{i + 1}. {placer.modelPrefabs[i].name}";
            var r = new Rect(margin, margin + 50 + i * (buttonHeight + 10), buttonWidth, buttonHeight);

            if (GUI.Button(r, label))
            {
                placer.SetSelectedIndex(i);
                Debug.Log($"[ModelSelectorUI] Click -> {i} ({placer.modelPrefabs[i].name})");
            }
        }
    }
}