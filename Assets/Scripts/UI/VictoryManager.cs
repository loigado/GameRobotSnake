using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public void ShowVictoryScreen()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowVictory();
        }
    }
}