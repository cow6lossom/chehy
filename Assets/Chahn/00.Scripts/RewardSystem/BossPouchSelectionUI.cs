using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.RewardSystem
{
    public class BossPouchSelectionUI : MonoBehaviour
    {
        [SerializeField] private Button currentPouchButton;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private Button confirmButton;

        private readonly List<Button> cards = new List<Button>();
        [SerializeField] private TextMeshProUGUI confirmText;
        private Button selectedCard;
        private Skill selectedSkill;
        public event Action<Skill> OnConfirmed;

        private void Awake()
        {
            confirmButton.onClick.AddListener(Confirm);
        }

        public void Open(PlayerSkill player, BossUIDataSO boss)
        {
            gameObject.SetActive(true);
            title.text = boss.BossName + " 처치  /  장착할 스킬 선택";
            currentPouchButton.gameObject.SetActive(false);
            confirmText.text = "장착";
            confirmButton.interactable = false;

            int count = player.OwnedSkills.Count;
            for (int i = 0; i < count; i++)
            {
                Skill type = player.OwnedSkills[i];
                SkillBase skill = player.GetSkill(type);
                Button card = Instantiate(currentPouchButton, transform);
                cards.Add(card);
                RectTransform rect = (RectTransform)card.transform;
                rect.anchoredPosition = new Vector2((i - (count - 1) * 0.5f) * 335f, 0f);

                string status = type == boss.RewardSkill ? "이번 보스 보상" : "보유 스킬";
                if (type == player.currentskill)
                    status += " (장착 중)";

                TextMeshProUGUI label = card.GetComponentInChildren<TextMeshProUGUI>(true);
                label.text = status + "\n\n<size=130%>" + skill.DisplayName
                    + "</size>\n\n" + skill.Description;
                card.onClick.AddListener(() => Select(card, skill));
                card.gameObject.SetActive(true);
            }
        }

        private void Select(Button card, SkillBase skill)
        {
            if (selectedCard != null)
                selectedCard.image.color = currentPouchButton.image.color;

            selectedCard = card;
            selectedSkill = skill.SkillType;
            confirmText.text = skill.DisplayName + " 장착";
            selectedCard.image.color = new Color(0.22f, 0.44f, 0.39f);
            confirmButton.interactable = true;
        }

        private void Confirm()
        {
            if (selectedCard != null)
                OnConfirmed?.Invoke(selectedSkill);
        }

        public void Close()
        {
            foreach (Button card in cards)
                Destroy(card.gameObject);
            cards.Clear();
            selectedCard = null;
            gameObject.SetActive(false);
        }
    }
}
