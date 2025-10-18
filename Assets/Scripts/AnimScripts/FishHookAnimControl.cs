using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishHookAnimControl : MonoBehaviour
{
    private Fishhook player;
    private Animator playeranim;

    private void Awake()
    {
        playeranim = GetComponent<Animator>();
    }

    private void Start()
    {
        player = GameManager.Instance.Player;
    }

    #region 动画帧事件
    public void OnAnimationFinished()
    {
        if (player != null)
        {
            playeranim.enabled = false;
            player.isAnimPlay = false;
            player.SetControlState(true);
        }
    }

    public void OnFishingEnd()
    {
        if (player != null)
        {
            //分配扇形力
            int num = player.caughtFish.Count;
            for (int i = 0; i < num; i++)
            {
                float angleDegrees = 90f - 30f + i * (60f / (num - 1));
                float angleRadians = angleDegrees * Mathf.Deg2Rad;                // 转换为弧度

                // 计算向量
                Vector2 direction = new Vector2(
                    Mathf.Cos(angleRadians) * 2f,
                    Mathf.Sin(angleRadians) * 16f
                );
                player.caughtFish[i].SettleementFish(direction);
            }
        }
    }
    #endregion
}
