using System;
using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class ItemHandler : MonoBehaviour
{
    [SerializeField] private Player player;
    private AbstractItem _currentAbstractItem;

    public AbstractItem CurrentItem => _currentAbstractItem;
    
    public event Action<AbstractItem> OnItemChanged;
    
    
    public void UseItem()
    {
        if (_currentAbstractItem == null)
            return;
        
        AbstractItem usedItem = _currentAbstractItem;
        if (!usedItem.UseItem()) return;
        
        _currentAbstractItem = null;
        OnItemChanged?.Invoke(_currentAbstractItem);
        
        Destroy(usedItem.gameObject);
    }

    public void DropItem()
    {
        if (_currentAbstractItem == null) return;

        AbstractItem droppedItem = _currentAbstractItem;
        _currentAbstractItem = null;
        OnItemChanged?.Invoke(_currentAbstractItem);
        
        Destroy(droppedItem.gameObject);
    }

    public bool GetItem(AbstractItem abstractItem)
    {
        if (abstractItem == null) return false;

        if (_currentAbstractItem != null) return false;

        _currentAbstractItem = abstractItem;
        _currentAbstractItem.GetItem(player);
        
        _currentAbstractItem.transform.SetParent(transform, false);
        
        OnItemChanged?.Invoke(_currentAbstractItem);
        return true;
    } 
    
    public void ResetItem()
    {
        if (_currentAbstractItem != null)
            Destroy(_currentAbstractItem.gameObject);

        _currentAbstractItem = null;
        OnItemChanged?.Invoke(null);
    }
}
