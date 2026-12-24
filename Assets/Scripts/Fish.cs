using System;
using System.Collections;
using TMPro;
using UnityEngine;

public enum FishType
{
    Bone = 0,   // 骨架鱼：浅水常见，低分、游得快
    Blue = 1,   // 蓝鱼：全深度常见
    Green = 2,  // 绿鱼：中深水出现
    Big = 3     // 大鱼（河豚外观）：深水稀有，高分、游得慢
}

[Serializable]
public class FishTypeConfig
{
    public FishType type;
    public Sprite sprite;
    public float score = 10f;
    public float speed = 3f;
}

/// <summary>
/// 鱼：水平游动、碰壁掉头，被鱼钩钩住后挂在鱼钩上，收钩时被甩出并结算分数。
/// 朝向约定：direction = 1 向右，-1 向左，0 静止；精灵原图默认朝右。
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(HingeJoint2D))]
public class Fish : MonoBehaviour
{
    [Header("类型配置（按 type 切换外观 / 分数 / 速度）")]
    [SerializeField] private FishTypeConfig[] typeConfigs;

    public FishType type { get; private set; }

    public float Score => score;
    public bool IsCaught => isCaught;

    private float speed = 3f;
    private float score = 10f;
    private bool isCaught;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private HingeJoint2D caughtJoint;
    private TextMeshProUGUI numText;
    private GameManager gameManager;

    private Transform poolParent;      //对象池挂载的父节点
    private int direction = 1;         //当前朝向
    private bool isSettled;            //是否已经甩出结算，防止重复触发

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        caughtJoint = GetComponent<HingeJoint2D>();
        numText = GetComponentInChildren<TextMeshProUGUI>();

        gameManager = GameManager.Instance;
        poolParent = transform.parent;
    }

    private void OnEnable()
    {
        ResetState();
    }

    /// <summary>
    /// 从对象池取出时由关卡生成器调用：按类型刷新外观与属性，再设置位置和朝向。
    /// </summary>
    public void Init(FishType fishType, Vector2 pos, int moveDirection)
    {
        ApplyType(fishType);
        ResetState();
        SetPos(pos, moveDirection);
    }

    private void ApplyType(FishType fishType)
    {
        type = fishType;
        if (typeConfigs == null) return;

        for (int i = 0; i < typeConfigs.Length; i++)
        {
            FishTypeConfig config = typeConfigs[i];
            if (config == null || config.type != fishType) continue;

            if (config.sprite != null)
            {
                spriteRenderer.sprite = config.sprite;
            }
            score = config.score;
            speed = Mathf.Max(0f, config.speed);
            return;
        }
    }

    /// <summary>
    /// 对象池取出复用或一局开始时恢复到初始状态。
    /// </summary>
    private void ResetState()
    {
        isCaught = false;
        isSettled = false;
        direction = 1;

        //被钓走后会挂到鱼钩下，复用前必须归还到对象池父节点
        if (transform.parent != poolParent)
        {
            transform.SetParent(poolParent, false);
        }

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;

        caughtJoint.enabled = false;
        caughtJoint.connectedBody = null;

        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        spriteRenderer.flipX = false;
        SetSpriteAlpha(1f);

        if (numText != null)
        {
            numText.text = "+" + score;
            numText.alpha = 0f;
        }
    }

    private void FixedUpdate()
    {
        if (isCaught || !gameManager.isPlay)
        {
            return;
        }
        Move();
    }

    private void Move()
    {
        //水平匀速移动，保留竖直方向速度（被甩出后仍可受重力）
        rb.velocity = new Vector2(speed * direction, rb.velocity.y);

        if (direction == 0)
        {
            return;
        }

        //用鱼头（朝向前端）判断是否碰到边界，越过边界直接掉头，避免因单帧位移跳过容差
        float headX = direction > 0 ? spriteRenderer.bounds.max.x : spriteRenderer.bounds.min.x;
        if (direction > 0 && headX >= gameManager.RightBound)
        {
            Turn(-1);
        }
        else if (direction < 0 && headX <= gameManager.LeftBound)
        {
            Turn(1);
        }
    }

    private void Turn(int newDirection)
    {
        direction = newDirection;
        //只翻转精灵贴图，不用负缩放，避免把子节点 Canvas 和文字一起镜像
        spriteRenderer.flipX = direction < 0;
    }

    private void SetSpriteAlpha(float alpha)
    {
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }

    #region 外部调用

    /// <summary>
    /// 设置鱼的位置与初始朝向。
    /// </summary>
    /// <param name="pos">世界坐标</param>
    /// <param name="moveDirection">-1 向左，0 静止，1 向右</param>
    private void SetPos(Vector2 pos, int moveDirection)
    {
        direction = Mathf.Clamp(moveDirection, -1, 1);
        transform.position = pos;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        spriteRenderer.flipX = direction < 0;
    }

    /// <summary>
    /// 被鱼钩钩住：摆正朝向并挂到鱼钩刚体上。
    /// </summary>
    public Fish CaughtByFishhook(Rigidbody2D hookRb)
    {
        isCaught = true;
        isSettled = false;

        //收钩时鱼身摆正，恢复正向缩放，鱼嘴位于右侧
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        spriteRenderer.flipX = false;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 2f;

        //让鱼嘴（铰链锚点）对准鱼钩位置，再挂到鱼钩下
        Vector2 hookPos = hookRb.position;
        transform.SetParent(hookRb.transform, true);
        transform.position = hookPos - caughtJoint.anchor;

        caughtJoint.connectedBody = hookRb;
        caughtJoint.enabled = true;
        return this;
    }

    /// <summary>
    /// 收钩结束甩出鱼，并开始淡出结算分数。
    /// </summary>
    public void SettleFish(Vector2 force)
    {
        if (!isCaught || isSettled)
        {
            return;
        }
        isSettled = true;
        isCaught = false;

        caughtJoint.enabled = false;
        rb.AddForce(force, ForceMode2D.Impulse);
        StartCoroutine(FadeOutAndScore());
    }

    #endregion

    private IEnumerator FadeOutAndScore()
    {
        yield return new WaitForSeconds(1f);

        rb.gravityScale = 0.5f;

        const float transitionDuration = 0.5f;
        float elapsedTime = 0f;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / transitionDuration);

            //鱼身淡出、分数文字淡入
            SetSpriteAlpha(1f - progress);
            if (numText != null)
            {
                numText.alpha = progress;
            }
            yield return null;
        }

        SetSpriteAlpha(0f);
        if (numText != null)
        {
            numText.alpha = 1f;
        }

        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
        UIManager.Instance.EndGame();
    }
}
