using System;
using UnityEngine;
using UnityEngine.UI;

public class BossSelectionUI : MonoBehaviour
{
    [SerializeField] private Stage stage;
    [SerializeField] private BossProgressSO bossProgress;
    [SerializeField] private GameObject[] pages;
    [SerializeField] private BossCardUI[] bossCards;
    
    [SerializeField] private Button leftArrow;
    [SerializeField] private Button rightArrow;
    [SerializeField] private Button confirmButton;

    private int currentPage;
    private BossCardUI currentSelectedCard;

    private Input lockedInput;

    private void OnDisable()
    {
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, false);
        lockedInput = null;
    }

    private void OnEnable()
    {
        Player player = GameSession.Instance != null ? GameSession.Instance.player : null;
        lockedInput = player != null ? player.InputCompo : null;
        if (lockedInput != null && !lockedInput.isActiveAndEnabled)
            lockedInput = null;
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, true);

        currentPage = 0;
        
        ClearSelection();
        RefreshBossCards();
        ShowPage();
    }

    private void Awake()
    {
        MenuButtonFeedback.Attach(leftArrow);
        MenuButtonFeedback.Attach(rightArrow);
        MenuButtonFeedback.Attach(confirmButton);

        leftArrow.onClick.AddListener(OnLeftArrowClicked);
        rightArrow.onClick.AddListener(OnRightArrowClicked);
        confirmButton.onClick.AddListener(LoadBossScene);
        
        foreach (BossCardUI card in bossCards)
        {
            card.OnSelected += HandleCardSelected;
        }
    }

    private void Start()
    {
        ClearSelection();
        ShowPage();
    }
    
    private void ShowPage()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(currentPage == i);
        }

        leftArrow.interactable = currentPage > 0;
        rightArrow.interactable = currentPage < pages.Length - 1;
    }

    
    private void OnDestroy()
    {
        leftArrow.onClick.RemoveListener(OnLeftArrowClicked);
        rightArrow.onClick.RemoveListener(OnRightArrowClicked);
        confirmButton.onClick.RemoveListener(LoadBossScene);
        
        foreach (BossCardUI card in bossCards)
        {
            card.OnSelected -= HandleCardSelected;
        }
    }

    private void HandleCardSelected(BossCardUI card)
    {
        ClearSelection();
        
        card.SetSelected(true);
        currentSelectedCard = card;
        confirmButton.interactable = true;
    }
    
    
    private void OnLeftArrowClicked()
    {
        if (currentPage <= 0) return;
        currentPage--;
        ShowPage();
    }

    private void OnRightArrowClicked()
    {
        if (currentPage >= pages.Length - 1) return;
        currentPage++;
        ShowPage();
    }

    private void ClearSelection()
    {
        currentSelectedCard = null;
        confirmButton.interactable = false;
        
        ClearCardHighlights();
    }

    private void ClearCardHighlights()
    {
        foreach (var card in bossCards)
        {
            card.SetSelected(false);
        }
    }

    private void RefreshBossCards()
    {
        if (bossProgress == null)
        {
            return;
        }
        
        foreach (BossCardUI card in bossCards)
        {
            if (card == null || card.BossUIData == null)
                continue;

            bool isDefeated =
                bossProgress.IsBossDefeated(card.BossUIData.BossId);

            card.SetDefeated(isDefeated);
        }
    }
    
    
    private void LoadBossScene()
    {
        if (currentSelectedCard == null)
        {
            Debug.LogError("Nothing selected");
            return;
        }
        stage.ChangeStage(currentSelectedCard.BossUIData.SceneId);
    }
}
