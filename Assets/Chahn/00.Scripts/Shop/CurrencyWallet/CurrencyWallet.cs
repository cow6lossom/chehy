using System;
using UnityEngine;

public class CurrencyWallet : MonoBehaviour //보유하고 있는 엽전과 엽전 추가 spending을 다루고 있음
{
    [SerializeField, Min(0)] private int startingCoins; //게임 시작 시 가지고 있을 엽전
    
    public int CurrentCoins { get; private set; }
    
    public event Action<int> OnCoinChanged; //나중에 엽전 수 변경된다면 그 수를 전달하는 이벤트
    //UI 엽전 이 이벤트 구독한다

    private void Awake()
    {
        CurrentCoins = startingCoins;
        PassiveEvents.RaiseCoinCheck(CurrentCoins);
    }
    
    public void Add(int amount)
    {
        if (amount <= 0) return;

        amount = PassiveEvents.RaiseCalculateCoinReward(amount);

        PassiveEvents.RaiseCoinReward(amount);
        CurrentCoins += amount;
        OnCoinChanged?.Invoke(CurrentCoins);
        PassiveEvents.RaiseCoinCheck(CurrentCoins);
    }
    

    public bool TrySpend(int price)
    {
        if (price <= 0)
        {
            Debug.LogWarning("There is no negative price");
            return false;
        }

        if (CurrentCoins < price) return false;

        CurrentCoins -= price;
        OnCoinChanged?.Invoke(CurrentCoins);
        PassiveEvents.RaiseCoinCheck(CurrentCoins);
        return true;
    }

    public void LoseHalfCoins()
    {
        if (CurrentCoins <= 0)
            return;

        CurrentCoins /= 2;
        OnCoinChanged?.Invoke(CurrentCoins);
        PassiveEvents.RaiseCoinCheck(CurrentCoins);
    }
    
    public void ResetWallet()
    {
        CurrentCoins = startingCoins;

        OnCoinChanged?.Invoke(CurrentCoins);
        PassiveEvents.RaiseCoinCheck(CurrentCoins);
    }
    
}
