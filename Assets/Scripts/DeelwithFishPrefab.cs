using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeelwithFishPrefab : MonoBehaviour
{
    public TextMeshProUGUI amountText;
    public TextMeshProUGUI scoreText;
    public string fish;

    public Image fishSprite;
    private int num;

    public void InitData(Fish fishData)
    {
        fishSprite.sprite = fishData.GetComponent<SpriteRenderer>().sprite;
        scoreText.text = fishData.Score.ToString();
        fish = fishData.fishType;
        num = 0;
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
        }
    }
}
