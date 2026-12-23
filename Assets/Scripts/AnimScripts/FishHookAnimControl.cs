using UnityEngine;

public class FishHookAnimControl : MonoBehaviour
{
    private Fishhook player;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        player = GameManager.Instance.Player;
    }

    #region 动画帧事件
    public void OnAnimationFinished()
    {
        if (player == null) return;

        animator.enabled = false;
        player.isAnimPlay = false;
        player.SetControlState(true);
    }

    public void OnFishingEnd()
    {
        if (player == null) return;

        // 把钓到的鱼按扇形角度甩出：60° ~ 120°；只有一条鱼时取正上方 90°
        int count = player.caughtFish.Count;
        for (int i = 0; i < count; i++)
        {
            float t = count > 1 ? (float)i / (count - 1) : 0.5f;
            float angleDegrees = Mathf.Lerp(60f, 120f, t);
            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            Vector2 force = new Vector2(
                Mathf.Cos(angleRadians) * 2f,
                Mathf.Sin(angleRadians) * 16f
            );
            player.caughtFish[i].SettleFish(force);
        }
    }
    #endregion
}
