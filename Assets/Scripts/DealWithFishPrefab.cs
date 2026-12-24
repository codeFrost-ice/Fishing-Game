using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DealWithFishPrefab : MonoBehaviour
{
    public TextMeshProUGUI amountText;
    public TextMeshProUGUI scoreText;
    public FishType type;

    public Image fishSprite;
    private int num;
    private float score;

    public void InitData(Fish fishData)
    {
        fishSprite.sprite = fishData.GetComponent<SpriteRenderer>().sprite;
        scoreText.text = fishData.Score.ToString();
        type = fishData.type;
        num = 0;
        score = fishData.Score;
        if (amountText != null)
        {
            amountText.text = num.ToString();
        }
    }

    public void AddAmount()
    {
        num++;
        if (amountText != null)
        {
            amountText.text = num.ToString();
            scoreText.text = (num * score).ToString();
        }
    }
}
