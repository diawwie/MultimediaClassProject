using UnityEngine;
using UnityEngine.UI;

public class HeartsHUD : MonoBehaviour
{
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    public void SetLives(int currentLives)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;
            hearts[i].sprite = i < currentLives ? fullHeart : emptyHeart;
        }
    }
}
