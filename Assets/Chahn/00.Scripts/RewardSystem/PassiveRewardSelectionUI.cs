using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.RewardSystem
{
    public class PassiveRewardSelectionUI : MonoBehaviour
    {
        [Header("Slots")] [SerializeField] private PassiveSlotUI slotPrefab;
        [SerializeField] private Transform slotContainer;
        
        [Header("Buttons")]
        [SerializeField] private Button confirmButton;

        private readonly List<PassiveSlotUI> slotInstances = new List<PassiveSlotUI>();
        private readonly List<PassiveBase> currentCandidates = new();
        
        private PassiveBase selectedPassive;
        
        public event Action<PassiveBase> OnConfirmed;  //확인 버튼 누르면 invoke함

        private void Awake()
        {
            confirmButton.onClick.AddListener(HandleConfirmClicked);
            
            confirmButton.interactable = false;
        }

        private void OnDestroy()
        {
            confirmButton.onClick.RemoveListener(HandleConfirmClicked);
        }
        
        
        private void HandleConfirmClicked()
        {
            if (selectedPassive == null) return;
            OnConfirmed?.Invoke(selectedPassive);
        }

        public void Open(IReadOnlyList<PassiveBase> passiveCandidates)
        {
            ClearSlots();

            selectedPassive = null; //선택 전이기 때문에 전에 선택한게 있다면 비운다.
            confirmButton.interactable = false; //선택 전이기 때문에 확인 버튼 비활성화
            
            gameObject.SetActive(true);

            foreach (PassiveBase passive in passiveCandidates)
            {
                if (passive == null) continue;
                
                currentCandidates.Add(passive);

                PassiveSlotUI slot = Instantiate(slotPrefab, slotContainer);
                
                slot.SetPassive(passive, HandlePassiveClicked, false);
                
                slotInstances.Add(slot);
            }
            
        }

        public void Close()
        {
            selectedPassive = null;
            confirmButton.interactable = false;

            ClearSlots();
            gameObject.SetActive(false);
        }

        private void HandlePassiveClicked(PassiveBase passive, RectTransform slotRect)
        {
            if (passive == null) return;
            
            //이미 선택한 패시브를 다시 누르면 선택 해제 굿
            if (selectedPassive == passive)
                selectedPassive = null;
            else //아니면 다시 할당한다
                selectedPassive = passive;
            
            confirmButton.interactable = selectedPassive != null;

            RefreshSelectionHighlights();
        }

        private void RefreshSelectionHighlights()
        {
            for (int i = 0; i < slotInstances.Count; i++)
            {
                PassiveBase passive = currentCandidates[i];
                bool isSelected = passive == selectedPassive;
                
                slotInstances[i].SetPassive(passive, HandlePassiveClicked, isSelected);
            }
        }
        
        
        private void ClearSlots()
        {
            foreach (PassiveSlotUI slot in slotInstances)
            {
                if (slot != null)
                    Destroy(slot.gameObject);
            }

            slotInstances.Clear();
            currentCandidates.Clear();
        }
        
        
    }
}