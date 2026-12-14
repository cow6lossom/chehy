using System;
using Chahn._00.Scripts.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopOfferSlotUI : MonoBehaviour
{
    private ShopOffer CurrentOffer { get; set; }

    [SerializeField] private TextMeshProUGUI offerNameText;
    [SerializeField] private TextMeshProUGUI offerDescriptionText;
    [SerializeField] private TextMeshProUGUI offerLevelText;
    [SerializeField] private TextMeshProUGUI offerPriceText;
    [SerializeField] private Image offerIcon;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI buyButtonText;
    
    public event Action<ShopOffer> OnPurchaseRequested;


    private void Awake()
    {
        ClearOfferText();
        MenuButtonFeedback.Attach(buyButton);
        buyButton.onClick.AddListener(HandleBuyButtonClicked); //버튼 누루면
    }

    private void OnDestroy()
    {
        buyButton.onClick.RemoveListener(HandleBuyButtonClicked);
    }


    private void HandleBuyButtonClicked() //buy button clicked execute
    {
        if (CurrentOffer == null || CurrentOffer.IsPurchased) return; 
        
        OnPurchaseRequested?.Invoke(CurrentOffer); //이 슬롯 정보 넘겨준다, 지금 어떤 패시브를 보여주고 있는지도 그리고 구독한 함수 실행
    }
    
    
    public void Bind(ShopOffer offer) 
    {
        CurrentOffer = offer;
        offerNameText.text = string.IsNullOrWhiteSpace(CurrentOffer.Name) ? "이름 없는 패시브" : CurrentOffer.Name;
        offerDescriptionText.text = CurrentOffer.PassiveDesc ?? string.Empty;
        offerLevelText.text = $"{CurrentOffer.Level}레벨";
        offerPriceText.text = CurrentOffer.Price.ToString();
        offerIcon.sprite = CurrentOffer.PassiveIcon;
        SetPurchaseAvailable(true);
    }

    public void SetPurchaseAvailable(bool value)
    {
        buyButton.interactable = 
            value && 
            CurrentOffer != null && 
            !CurrentOffer.IsPurchased;

        if (buyButtonText != null)
            buyButtonText.text = CurrentOffer != null && CurrentOffer.IsPurchased ? "매진" : "구매";
    }

    private void ClearOfferText()
    {
        offerNameText.text = string.Empty;
        offerDescriptionText.text = string.Empty;
        offerLevelText.text = string.Empty;
        offerPriceText.text = string.Empty;
    }
}
