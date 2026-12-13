using TMPro;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(TextMeshProUGUI))]
public sealed class CutsceneDialogueTypewriter : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField, Min(0f)] private float dialogueStartTime;
    [SerializeField, Min(1f)] private float charactersPerSecond = 13f;
    [SerializeField, Min(0f)] private float tremble = 0.65f;
    [SerializeField, Min(0f)] private float linePause = 0.45f;

    private TextMeshProUGUI dialogue;
    private Material dialogueMaterial;
    private float elapsed;

    private void Awake()
    {
        dialogue = GetComponent<TextMeshProUGUI>();
        dialogue.color = new Color32(255, 54, 54, 255);
        dialogue.fontStyle |= FontStyles.Bold;
        dialogue.outlineColor = new Color32(0, 0, 0, 255);
        dialogue.outlineWidth = 0.24f;
        dialogueMaterial = dialogue.fontMaterial;
    }

    private void OnEnable()
    {
        dialogue.maxVisibleCharacters = 0;
        dialogue.OnPreRenderText += TrembleGlyphs;
    }

    private void OnDisable()
    {
        dialogue.OnPreRenderText -= TrembleGlyphs;
    }

    private void LateUpdate()
    {
        elapsed = director != null ? Mathf.Max(0f, (float)director.time - dialogueStartTime) : 0f;
        int lineBreak = dialogue.text.IndexOf('\n');
        float typeTime = elapsed * charactersPerSecond;
        if (lineBreak >= 0 && typeTime >= lineBreak)
            typeTime = Mathf.Max(lineBreak, typeTime - linePause * charactersPerSecond);
        dialogue.maxVisibleCharacters = Mathf.FloorToInt(typeTime);
        dialogue.ForceMeshUpdate();
    }

    private void TrembleGlyphs(TMP_TextInfo info)
    {
        int visible = Mathf.Min(info.characterCount, dialogue.maxVisibleCharacters);
        for (int index = 0; index < visible; index++)
        {
            TMP_CharacterInfo character = info.characterInfo[index];
            if (!character.isVisible)
                continue;

            float phase = index * 2.4f;
            Vector3 offset = new(
                Mathf.Sin(elapsed * 27f + phase) * tremble * 0.65f,
                Mathf.Sin(elapsed * 34f + phase * 1.3f) * tremble,
                0f);
            Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;
            for (int corner = 0; corner < 4; corner++)
                vertices[character.vertexIndex + corner] += offset;
        }
    }

    private void OnDestroy()
    {
        if (dialogueMaterial != null)
            Destroy(dialogueMaterial);
    }
}
