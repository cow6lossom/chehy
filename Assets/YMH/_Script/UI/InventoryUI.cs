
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

    public bool IsOpen => _isOpen;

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

        _isOpen = !_isOpen;
        _inventoryPanel.SetActive(_isOpen);

        if (_isOpen)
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
    }
}
