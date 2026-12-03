using UnityEngine;

public class PlayerDeadCountManger : MonoBehaviour
{
    public static PlayerDeadCountManger instance;

    public int count;

    private void OnEnable()
    {
        count = PlayerPrefs.GetInt("Count");
    }

    private void Awake()
    {
        instance = this;   
    }

    public void Count()
    {
        count++;
        PlayerPrefs.SetInt("Count", count);
    }
}
