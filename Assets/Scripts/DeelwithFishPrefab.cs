using System.Collections;
using System.Collections.Generic;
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

    public void InitData(Fish fish)
    {
        fishSprite.sprite = fish.GetComponent<Sprite>();
        scoreText.text = fish.Score.ToString();
        this.fish = fish.fishType;
    }

    public void AddAmount()
    {
        num++;
    }
}
