using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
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
    public float maxFishAmount;

    [Header("动画控制")]
    public bool isAnimPlay;
    public Animator animator;

    [Header("素材控制")]
    public GameObject myString;

    public float Life { get => curLife; }
    public bool IsMax { get => isMax; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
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

    void Update()
    {

    }

    private void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float targetVelocityX = 0f;
        float currentX = transform.position.x;

        if (moveX > 0 && currentX < GameManager.Instance.RightBound - 0.05f) // 向右移动且未到右边界
        {
            targetVelocityX = moveX * playerSpeed;
        }
        else if (moveX < 0 && currentX > GameManager.Instance.LeftBound + 0.05f) // 向左移动且未到左边界
        {
            targetVelocityX = moveX * playerSpeed;
        }

        rb.velocity = new Vector2(targetVelocityX, rb.velocity.y);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var fish = collision.gameObject.GetComponent<Fish>();
        if (fish != null)
        {
            //播放音效
            if (curLife >= 0 && !isReeling || isReeling && curLife == 0)
            {
                curLife--;
            }

            if (isReeling)
            {
                //TODO: 收钩
                if (!caughtFish.Contains(fish) && !isMax)
                {
                    caughtFish.Add(fish.CaughtedByFishhook(rb));
                }
                if (caughtFish.Count == maxFishAmount)
                {
                    isMax = true;
                }
            }

            if (curLife == 0)
            {
                isReeling = true;
            }
        }
    }

    public void Init()
    {
        curLife = maxLife;
        caughtFish.Clear();
        canControl = false;
        isReeling = false;
        isAnimPlay = true;
        isMax = false;
        //animator.enabled = true;
        //animator.Play("idle");

        //复位
        rb.position = new Vector3(0f, -1.49f, 0f);
        myString.transform.localScale = new Vector3(0f, 1f, 0f);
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
        if(isChange)
        {
            myString.transform.localScale = new Vector2(myString.transform.localScale.x, 4.3f);
            myString.transform.localPosition = new Vector2(myString.transform.localPosition.x, 2.3f);
        }
        myString.SetActive(isActive);
    }

}
