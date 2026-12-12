using System;
using Chahn._00.Scripts.BattleHUD;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.RewardSystem
{
    public class BossPouchSelectionUI : MonoBehaviour
    {
        [Header("Pouch Buttons")] [SerializeField]
        private Button currentPouchButton;

        [SerializeField] private Button bossPouchButton;
        
        [SerializeField] private Button confirmButton;

        [Header("Pouch Selection")] 
        [SerializeField] private GameObject currentPouchHighlight; //현재 복주머니 선택시 보이는 테두리
        
        [SerializeField] private GameObject bossPouchHighlight; //보스 복주머니 선택하면 그 테두리

        [Header("Temporary SKill Text")] 
        [SerializeField] private TextMeshProUGUI currentSkillText; //현재 복주머니가 가진 스킬 이름 
        [SerializeField] private TextMeshProUGUI bossSkillText; //보스 복주머니 스킬 표시

        [Header("Skill Icons")]
        [SerializeField] private Image currentSkillIcon;
        [SerializeField] private Image bossSkillIcon;
        [SerializeField] private Sprite iconFrameSprite;
        private Image currentSkillFrame;
        private Image bossSkillFrame;
        [SerializeField] private Sprite defaultSkillIcon;
        [SerializeField] private Sprite redbeanSkillIcon;
        [SerializeField] private Sprite janghwaHongryeonSkillIcon;
        [SerializeField] private Sprite snailBrideSkillIcon;

        private Skill currentSkill; //현재 보유하고 있는 복주머니의 스킬
        
        private Skill bossSkill; //보스 복주머니 안에 있는 스킬
        
        private Skill? selectedSkill; //선택한 스킬 (비울수도 있으니 ?로 )
        
        public event Action<Skill> OnConfirmed;

        private void Awake()
        {
            currentSkillIcon = ResolveSkillIcon(
                currentSkillIcon,
                currentPouchButton,
                "CurrentSkillIcon");

            bossSkillIcon = ResolveSkillIcon(
                bossSkillIcon,
                bossPouchButton,
                "BossSkillIcon");

            currentPouchButton.onClick.AddListener(HandleCurrentPouchClicked);
            bossPouchButton.onClick.AddListener(HandleBossPouchClicked);
            confirmButton.onClick.AddListener(HandleConfirmClicked);
            ClearSelection();
        }

        private void OnDestroy()
        {
            currentPouchButton.onClick.RemoveListener(HandleCurrentPouchClicked);
            bossPouchButton.onClick.RemoveListener(HandleBossPouchClicked);
            confirmButton.onClick.RemoveListener(HandleConfirmClicked);
        }

        public void Open(Skill playerCurrentSkill, Skill bossRewardSkill)
        {
            
            currentSkill = playerCurrentSkill;
            bossSkill = bossRewardSkill;
            
            currentSkillText.SetText(currentSkill.ToString());
            
            bossSkillText.SetText(bossSkill.ToString());

            gameObject.SetActive(true);
            SetSkillIcon(currentSkillIcon, currentSkill, ref currentSkillFrame);
            SetSkillIcon(bossSkillIcon, bossSkill, ref bossSkillFrame);

            ClearSelection(); //이전에 선택한게 있다면 일단 클리어 초기화
        }

        private Image ResolveSkillIcon(
            Image icon,
            Button parentButton,
            string iconObjectName)
        {
            if (icon != null)
                return icon;

            Transform existingIcon = parentButton.transform.Find(iconObjectName);
            if (existingIcon != null &&
                existingIcon.TryGetComponent(out Image existingImage))
            {
                return existingImage;
            }

            GameObject iconObject = new(iconObjectName, typeof(RectTransform), typeof(Image));
            RectTransform rectTransform = iconObject.GetComponent<RectTransform>();
            rectTransform.SetParent(parentButton.transform, false);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = new Vector2(0f, 110f);
            rectTransform.sizeDelta = new Vector2(200f, 200f);
            rectTransform.SetAsFirstSibling();

            Image image = iconObject.GetComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private void SetSkillIcon(Image targetImage, Skill skill, ref Image frame)
        {
            if (targetImage == null)
                return;

            targetImage.sprite = GetSkillIcon(skill);
            targetImage.enabled = targetImage.sprite != null;
            IconFrame.Update(targetImage, iconFrameSprite, ref frame);
        }

        private Sprite GetSkillIcon(Skill skill)
        {
            return skill switch
            {
                Skill.A2 => redbeanSkillIcon,
                Skill.A3 => janghwaHongryeonSkillIcon,
                Skill.A4 => snailBrideSkillIcon,
                _ => defaultSkillIcon
            };
        }

        public void Close()
        {
            ClearSelection();
            gameObject.SetActive(false);
        }

        private void HandleCurrentPouchClicked()
        {
            ToggleSelection(currentSkill); //현재 복주머니를 선택 또는 해제
        }

        private void HandleBossPouchClicked()
        {
            ToggleSelection(bossSkill); //보스 복주머니를 선택 또는 해제
        }

        private void ToggleSelection(Skill skill)
        {
            if (selectedSkill != null && selectedSkill == skill)
            {
                selectedSkill = null;
            }
            else
            {
                selectedSkill = skill;
            }

            RefreshSelection(); //선택 테두리 변경 또는 해체
        }

        private void RefreshSelection()
        {
            bool isCurrentSelected = selectedSkill != null && selectedSkill == currentSkill;
            
            bool isBossSelected = selectedSkill != null && selectedSkill == bossSkill;
            
            currentPouchHighlight.SetActive(isCurrentSelected);
            bossPouchHighlight.SetActive(isBossSelected);
            
            confirmButton.interactable = selectedSkill != null;
        }
        
        private void HandleConfirmClicked()
        {
            if (selectedSkill == null)
                return;
            
            OnConfirmed?.Invoke(
                selectedSkill.Value);
        }
        
        private void ClearSelection()
        {
            // 선택한 스킬 제거
            selectedSkill = null;

            // 두 선택 테두리 모두 숨김
            currentPouchHighlight.SetActive(false);
            bossPouchHighlight.SetActive(false);

            // 선택된 복주머니가 없으므로 확인 버튼 비활성화
            confirmButton.interactable = false;
        }
        
    }
}
