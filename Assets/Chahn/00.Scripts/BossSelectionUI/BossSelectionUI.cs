using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BossSelectionUI : MonoBehaviour
{
    [SerializeField] private Stage stage;
    [SerializeField] private BossProgressSO bossProgress;
    [Tooltip("시안 순서(왼쪽부터)대로 놓인 보스 카드")]
    [SerializeField] private BossCardUI[] bossCards;

    [SerializeField] private Button leftArrow;
    [SerializeField] private Button rightArrow;
    [SerializeField] private Button confirmButton;
    [SerializeField] private TMP_Text confirmLabel;

    [Header("Background Map")]
    [Tooltip("고른 보스의 전투 맵을 겹쳐 바꾸는 두 장")]
    [SerializeField] private RawImage mapFront;
    [SerializeField] private RawImage mapBack;
    [SerializeField] private Color mapTint = new(0.42f, 0.42f, 0.42f);
    [SerializeField, Min(0f)] private float mapFadeDuration = 0.45f;

    [Header("Confirm")]
    [Tooltip("인장을 찍은 뒤 로딩 화면으로 넘어가기 전 대기")]
    [SerializeField, Min(0f)] private float loadingDelay = 0.34f;
    [SerializeField] private BossLoadingScreen.Settings loadingScreen = new();

    private int current = -1;
    private bool locked;
    private Coroutine mapRoutine;

    private void Awake()
    {
        MenuButtonFeedback.Attach(leftArrow);
        MenuButtonFeedback.Attach(rightArrow);
        MenuButtonFeedback.Attach(confirmButton);

        leftArrow.onClick.AddListener(SelectPrevious);
        rightArrow.onClick.AddListener(SelectNext);
        confirmButton.onClick.AddListener(Confirm);

        foreach (BossCardUI card in bossCards)
            card.OnSelected += HandleCardSelected;
    }

    private void OnEnable()
    {
        locked = false;
        current = -1;
        if (confirmLabel != null)
            confirmLabel.SetText("도전하기");

        foreach (BossCardUI card in bossCards)
            card.ResetPresentation();

        RefreshBossCards();
        Select(NextAvailable(-1, 1), true);
    }

    private void OnDestroy()
    {
        leftArrow.onClick.RemoveListener(SelectPrevious);
        rightArrow.onClick.RemoveListener(SelectNext);
        confirmButton.onClick.RemoveListener(Confirm);

        foreach (BossCardUI card in bossCards)
            card.OnSelected -= HandleCardSelected;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (locked || keyboard == null)
            return;

        if (keyboard.leftArrowKey.wasPressedThisFrame)
            SelectPrevious();
        else if (keyboard.rightArrowKey.wasPressedThisFrame)
            SelectNext();
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            Confirm();
    }

    private void HandleCardSelected(BossCardUI card)
    {
        Select(System.Array.IndexOf(bossCards, card), false);
    }

    private void SelectPrevious() => Select(NextAvailable(current, -1), false);
    private void SelectNext() => Select(NextAvailable(current, 1), false);

    // 처치한 보스는 건너뛰고 다음으로 고를 수 있는 카드를 찾는다. 없으면 지금 카드를 유지한다.
    private int NextAvailable(int from, int step)
    {
        for (int i = from + step; i >= 0 && i < bossCards.Length; i += step)
        {
            if (bossCards[i].IsAvailable)
                return i;
        }

        return from;
    }

    private void Select(int index, bool instantMap)
    {
        if (locked || index < 0 || index >= bossCards.Length)
        {
            RefreshControls();
            return;
        }

        bool changed = index != current;
        if (changed && !instantMap)
            GameAudio.Play("PaperSlide");
        current = index;
        for (int i = 0; i < bossCards.Length; i++)
            bossCards[i].SetSelected(i == current);

        if (changed)
            ShowMap(bossCards[current].BossUIData, instantMap);

        RefreshControls();
    }

    private void RefreshControls()
    {
        bool hasCurrent = current >= 0 && current < bossCards.Length && bossCards[current].IsAvailable;
        leftArrow.interactable = !locked && NextAvailable(current, -1) != current;
        rightArrow.interactable = !locked && NextAvailable(current, 1) != current;
        confirmButton.interactable = !locked && hasCurrent;
    }

    private void Confirm()
    {
        if (locked || current < 0 || !bossCards[current].IsAvailable)
            return;

        locked = true;
        GameAudio.Play("Stamp");
        RefreshControls();
        if (confirmLabel != null)
            confirmLabel.SetText("도전 확정");

        for (int i = 0; i < bossCards.Length; i++)
        {
            if (i == current)
                bossCards[i].PlayConfirm();
            else
                bossCards[i].SetLockedOut();
        }

        StartCoroutine(BeginLoading(bossCards[current].BossUIData));
    }

    private IEnumerator BeginLoading(BossUIDataSO boss)
    {
        yield return new WaitForSecondsRealtime(loadingDelay);

        if (!BossLoadingScreen.Show(boss.BossName, () => stage.ChangeStage(boss.SceneId), loadingScreen))
            stage.ChangeStage(boss.SceneId);
    }

    private void RefreshBossCards()
    {
        if (bossProgress == null)
            return;

        foreach (BossCardUI card in bossCards)
        {
            if (card == null || card.BossUIData == null)
                continue;

            card.SetDefeated(bossProgress.IsBossDefeated(card.BossUIData.BossId));
        }
    }

    private void ShowMap(BossUIDataSO boss, bool instant)
    {
        if (mapFront == null || mapBack == null)
            return;

        if (mapRoutine != null)
            StopCoroutine(mapRoutine);

        // 지금 앞장을 뒤로 돌리고, 새 맵을 앞장에 올려 서서히 드러낸다.
        mapBack.texture = mapFront.texture;
        mapBack.uvRect = mapFront.uvRect;
        mapBack.rectTransform.sizeDelta = mapFront.rectTransform.sizeDelta;
        mapBack.rectTransform.anchoredPosition = mapFront.rectTransform.anchoredPosition;
        mapBack.color = mapFront.color;
        mapBack.enabled = mapBack.texture != null;

        Texture2D map = boss != null ? boss.SelectionMap : null;
        mapFront.texture = map;
        mapFront.enabled = map != null;
        if (map != null)
            FitMap(mapFront, map, boss.SelectionMapArea);

        if (instant || !isActiveAndEnabled)
        {
            SetAlpha(mapFront, 1f);
            mapBack.enabled = false;
            return;
        }

        mapRoutine = StartCoroutine(FadeMap());
    }

    // 맵 영역을 화면(1920x1080)을 덮는 가장 작은 정수 배율로 키워 가운데 위쪽에 맞춘다.
    private static void FitMap(RawImage image, Texture2D map, RectInt area)
    {
        if (area.width <= 0 || area.height <= 0)
            area = new RectInt(0, 0, map.width, map.height);

        image.uvRect = new Rect(
            (float)area.x / map.width, (float)area.y / map.height,
            (float)area.width / map.width, (float)area.height / map.height);

        int scale = Mathf.CeilToInt(Mathf.Max(1920f / area.width, 1080f / area.height));
        RectTransform rect = image.rectTransform;
        rect.sizeDelta = new Vector2(area.width, area.height) * scale;
        rect.anchoredPosition = new Vector2(0f, 540f - area.height * scale / 2f);
    }

    private IEnumerator FadeMap()
    {
        for (float time = 0f; time < mapFadeDuration; time += Time.unscaledDeltaTime)
        {
            SetAlpha(mapFront, time / mapFadeDuration);
            yield return null;
        }

        SetAlpha(mapFront, 1f);
        mapBack.enabled = false;
        mapRoutine = null;
    }

    private void SetAlpha(RawImage image, float alpha)
    {
        image.color = new Color(mapTint.r, mapTint.g, mapTint.b, alpha);
    }
}
