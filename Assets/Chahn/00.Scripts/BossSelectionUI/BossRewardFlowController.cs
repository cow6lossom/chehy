using UnityEngine;

public class BossRewardFlowController : MonoBehaviour
{

    [SerializeField] private Stage stage;
    
    public void BeginRewardSelection()
    {
        GameSession.Instance.CurrencyWallet.Add(250);
    }

    private void HandlePassiveSelectionCompleted()
    {
        
   
    }
    
    private void HandlePouchSelectionCompleted()
    {
        stage.Execute();
    }
}
