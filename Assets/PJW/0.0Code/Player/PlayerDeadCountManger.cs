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

    public void ResetCount()
    {
        count = 0;
        PlayerPrefs.SetInt("Count", 0);
        PlayerPrefs.Save();
    }
}
