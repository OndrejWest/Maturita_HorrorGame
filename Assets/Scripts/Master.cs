using UnityEngine;

public class Master : MonoBehaviour
{
    public int totalScore = 0;

    public void AddScore(int amount = 1)
    {
        totalScore += amount;
        Debug.Log("Skóre: " + totalScore);
        if (totalScore == 2)
        {
            Debug.Log("Portál otevřen");
        }
    }
}
