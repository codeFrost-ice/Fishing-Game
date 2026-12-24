using System.Collections.Generic;
using UnityEngine;

public class Fishhook : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private bool isReeling;
    [SerializeField] private float playerSpeed;
    [SerializeField] private float curLife;
    private bool canControl;
    private bool isMax;

    public List<Fish> caughtFish = new List<Fish>();     //记录然后转换分数用
    public float maxLife;
    public int maxFishAmount;

    [Header("动画控制")]
    public bool isAnimPlay;
    public Animator animator;

    [Header("素材控制")]
    public GameObject myString;

    [Header("特效")]
    [SerializeField] private GameObject hurtFxPrefab;     //下钩碰到鱼扣生命
    [SerializeField] private GameObject getFxPrefab;      //收钩钓到鱼

    public float Life { get => curLife; }
    public bool IsMax { get => isMax; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        Init();
    }

    private void FixedUpdate()
    {
        if (canControl)
        {
            Move();
        }
    }

    private void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float targetVelocityX = 0f;
        float currentX = transform.position.x;

        if (moveX > 0 && currentX < GameManager.Instance.RightBound - 0.05f)       // 向右移动且未到右边界
        {
            targetVelocityX = moveX * playerSpeed;
        }
        else if (moveX < 0 && currentX > GameManager.Instance.LeftBound + 0.05f)   // 向左移动且未到左边界
        {
            targetVelocityX = moveX * playerSpeed;
        }

        rb.velocity = new Vector2(targetVelocityX, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent(out Fish fish)) return;
        if (fish.IsCaught) return;

        // 下潜途中碰到鱼消耗生命；生命耗尽时自动进入收钩状态
        if (!isReeling)
        {
            curLife--;
            SpawnFx(hurtFxPrefab);
        }
        else if (curLife == 0)
        {
            // 收钩途中再次碰到鱼，生命值变负，用于通知 GameManager 立即返航
            curLife--;
        }

        if (curLife == 0)
        {
            isReeling = true;
        }

        // 收钩状态下把鱼钩上来，达到上限后不再收鱼
        if (!isReeling || isMax) return;
        if (caughtFish.Contains(fish)) return;

        caughtFish.Add(fish.CaughtByFishhook(rb));
        SpawnFx(getFxPrefab);
        if (caughtFish.Count >= maxFishAmount)
        {
            isMax = true;
        }
    }

    /// <summary>
    /// 在鱼钩当前位置生成一次性特效，动画播放完后自动销毁。
    /// </summary>
    private void SpawnFx(GameObject fxPrefab)
    {
        if (fxPrefab == null) return;

        GameObject fx = Instantiate(fxPrefab, transform.position, Quaternion.identity);

        float duration = 0.5f;
        if (fx.TryGetComponent(out Animator fxAnimator) && fxAnimator.runtimeAnimatorController != null)
        {
            AnimationClip[] clips = fxAnimator.runtimeAnimatorController.animationClips;
            float maxLength = 0f;
            foreach (AnimationClip clip in clips)
            {
                if (clip != null && clip.length > maxLength)
                {
                    maxLength = clip.length;
                }
            }
            if (maxLength > 0f)
            {
                duration = maxLength;
            }
        }

        //留一点余量，确保动画最后一帧播完
        Destroy(fx, duration + 0.05f);
    }

    public void Init()
    {
        curLife = maxLife;
        caughtFish.Clear();
        canControl = false;
        isReeling = false;
        isAnimPlay = true;
        isMax = false;

        //复位
        rb.position = new Vector2(0f, -1.49f);
        rb.velocity = Vector2.zero;
        myString.transform.localScale = new Vector3(0f, 1f, 1f);
        myString.transform.localPosition = new Vector3(0f, 0.44f, 0f);
    }

    public void SetReelingState(bool isReeling)
    {
        this.isReeling = isReeling;
    }

    public void SetControlState(bool canControl)
    {
        this.canControl = canControl;
        rb.velocity = Vector2.zero;
    }

    public void SetString(bool isActive, bool isChange = false)
    {
        if (isChange)
        {
            Vector3 scale = myString.transform.localScale;
            scale.y = 4.3f;
            myString.transform.localScale = scale;

            Vector3 pos = myString.transform.localPosition;
            pos.y = 2.3f;
            myString.transform.localPosition = pos;
        }
        myString.SetActive(isActive);
    }
}
