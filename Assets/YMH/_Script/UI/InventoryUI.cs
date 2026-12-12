
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject _inventoryPanel;
    [SerializeField] private bool _isCombat;
    [SerializeField] private PassiveEquipController _equipController;
    [Header("Pouch Background")]
    [SerializeField] private Image pouchBackground;
    [SerializeField] private Sprite defaultPouchBackground;
    [SerializeField] private Sprite redbeanPouchBackground;
    [SerializeField] private Sprite janghwaHongryeonPouchBackground;
    [SerializeField] private Sprite snailBridePouchBackground;

    private bool _isOpen;
    private Input lockedInput;

    public bool IsOpen => _isOpen;

    public void ReserveTutorialGuideSpace()
    {
        if (_inventoryPanel.transform is RectTransform panel)
            panel.anchorMax = new Vector2(panel.anchorMax.x, 0.84f);
    }

    public void SetPouchBackground(Skill skill)
    {
        if (pouchBackground == null)
            return;

        Sprite background = skill switch
        {
            Skill.A2 => redbeanPouchBackground,
            Skill.A3 => janghwaHongryeonPouchBackground,
            Skill.A4 => snailBridePouchBackground,
            _ => defaultPouchBackground
        };

        pouchBackground.sprite = background != null ? background : defaultPouchBackground;
    }

    public void Initialize(PassiveManager passiveManager)
    {
        _equipController.Initialize(passiveManager);
        CloseInventory();
    }

    public void ToggleInventory()
    {
        if (_isCombat && !_isOpen)
            return;

        if (_isOpen)
        {
            CloseInventory();
            return;
        }

        lockedInput = GameSession.Instance != null && GameSession.Instance.player != null
            ? GameSession.Instance.player.InputCompo : null;
        if (lockedInput != null && !lockedInput.isActiveAndEnabled)
            lockedInput = null;
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, true, allowInventoryToggle: true);

        _isOpen = true;
        _inventoryPanel.SetActive(true);
        _equipController.RefreshAll();
    }

    public void SetCombatState(bool isCombat)
    {
        _isCombat = isCombat;

        if (_isCombat && _isOpen)
            CloseInventory();
    }

    public void CloseInventory()
    {
        _isOpen = false;
        _inventoryPanel.SetActive(false);
        if (lockedInput != null)
            lockedInput.SetPanelOpen(this, false);
        lockedInput = null;
    }

    private void OnDisable() => CloseInventory();
}
