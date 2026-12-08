using Tyu.Scripts.Modules;
using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class ItemInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private AbstractItem item;
    private ItemHandler itemHandler;

    public void Initialize(ItemHandler itemHandler)
    {
        this.itemHandler = itemHandler;
    }
    
    public void InteractEffect()
    {
        if (itemHandler != null)
        {
            if (itemHandler.GetItem(item))
                gameObject.SetActive(false);
        }
    }
}
