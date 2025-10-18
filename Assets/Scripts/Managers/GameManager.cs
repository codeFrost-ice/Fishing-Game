using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    private Camera mainCamera;
    [SerializeField] private Fishhook player;

    [Header("游戏状态")]
    public bool isPlay;
    private bool isDown;
    private bool isUp;
    private bool isEnd;

    [Header("基础数据")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float followSpeed;
    [SerializeField] private float fastUpSpeed;

    [Header("深度数据")]
    [SerializeField] private float startDeepPos;
    [SerializeField] private float unitDepth;
    [SerializeField] private float endDeepPos;
    public float maxDepth;
    public float curDepth;
    [HideInInspector] public float canToMaxDepth;
    //[SerializeField] private float endPos;

    [Header("素材")]
    public Transform land;
    public GameObject endString;

    [Header("边界")]
    [SerializeField] private float headBound;
    private float leftBound;
    private float rightBound;

    public Camera MainCamera { get => mainCamera; }
    public Fishhook Player { get => player; }
    public float LeftBound { get => leftBound; }
    public float RightBound { get => rightBound; }
    public float UnitDepth { get => unitDepth; }

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("GameManager");
                    _instance = obj.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        mainCamera = Camera.main;
    }

    void Start()
    {
        //Screen.SetResolution(675, 1080, FullScreenMode.Windowed);
        isDown = true;
        isUp = false;
        var cameraBound = Mathf.Abs(mainCamera.ViewportToWorldPoint(new Vector3(0, 0.5f, mainCamera.nearClipPlane)).x);
        leftBound = -cameraBound;
        rightBound = cameraBound;

        //unitDepth = Mathf.Abs((endDeepPos - startDeepPos) / maxDepth);
        endDeepPos = -maxDepth * unitDepth + startDeepPos;
    }

    void Update()
    {
        curDepth = -(player.transform.position.y - startDeepPos) / unitDepth;
        MoveFishhook();
    }

    private void LateUpdate()
    {
        MoveCamera();
    }

    #region 移动逻辑
    private void MoveCamera()
    {
        ControlLandBackground();

        if (!isPlay)
            return;

        float curCameraY = mainCamera.transform.position.y;
        float curPlayerY = player.transform.position.y;

        //向下移动
        if (isDown)
        {
            if (curDepth < 10)
            {
                //开始游戏准备状态
                if (GetCameraPercentageToWorldPos(0.5f) > curPlayerY)
                {
                    mainCamera.transform.Translate(Vector3.down * followSpeed * Time.deltaTime);
                    //Debug.Log("鱼钩在相机中心点下,追赶");
                }
                mainCamera.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
            }
            else if (player.Life < 0)
            {
                Debug.Log("退出<0");
                isDown = false;
                player.SetReelingState(true);       //更换玩家状态
            }
            else if (curDepth >= 10)
            {
                //具体运作逻辑
                if (curCameraY <= endDeepPos)
                {
                    Debug.Log("退出>Max");
                }
                else
                {
                    if (GetCameraPercentageToWorldPos(0.8f) > curPlayerY)
                    {
                        mainCamera.transform.Translate(Vector3.down * followSpeed * Time.deltaTime);
                        //Debug.Log("鱼钩在相机0.2点下,回归");
                    }
                    mainCamera.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
                }
            }
            //Debug.Log("目标位置： " + GetCameraPercentageToWorldPos(0.8f) + "鱼钩位置： " + curPlayerY);
        }

        //向上移动
        if (isUp)
        {
            if (curDepth > 10)
            {
                //收钩
                if (GetCameraPercentageToWorldPos(0.2f) < curPlayerY && !player.IsMax)       //底部0.2
                {
                    mainCamera.transform.Translate(Vector3.up * followSpeed * Time.deltaTime);
                    return;
                }

                if (GetCameraPercentageToWorldPos(0.5f) > curPlayerY && player.IsMax)
                {
                    mainCamera.transform.Translate(Vector3.up * followSpeed * Time.deltaTime);
                    return;
                }

                if (player.IsMax)
                {
                    mainCamera.transform.Translate(Vector3.up * fastUpSpeed * Time.deltaTime);
                }
                else
                {
                    mainCamera.transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
                }
            }
            else if(isEnd)
            {
                //endString.SetActive(true);

                float smoothTime = 8f;
                mainCamera.transform.position = Vector3.Lerp
                    (
                        mainCamera.transform.position,
                        new Vector3(mainCamera.transform.position.x, 0f, mainCamera.transform.position.z),
                        smoothTime * Time.deltaTime
                    );
                if (Mathf.Abs(curCameraY - 0) < 0.01f)
                {
                    mainCamera.transform.position = new Vector3(mainCamera.transform.position.x, 0f, mainCamera.transform.position.z);
                }
            }
            else
            {
                mainCamera.transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
            }
        }
    }

    private void MoveFishhook()
    {
        float curCameraY = mainCamera.transform.position.y;
        float curPlayerY = player.transform.position.y;

        Vector2 direction = Vector2.zero;
        if (isDown)
        {
            direction = Vector2.down;
        }
        if (isUp)
        {
            direction = Vector2.up;
        }

        if (isPlay && !player.isAnimPlay)
        {
            //下钩
            if (!isUp && curDepth < maxDepth - 10f && player.Life >= 0)
            {
                player.transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);
            }
            else if (!isUp && curDepth >= maxDepth - 10f && player.Life >= 0)
            {
                float distanceToCenter = maxDepth - curDepth;
                float currentSpeed = ToTargetSpeed(distanceToCenter);

                if (currentSpeed > 0.1f)
                {
                    player.transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);
                }
                else
                {
                    player.SetReelingState(true);       //更换玩家状态
                    canToMaxDepth = maxDepth;
                    isDown = false;
                    isUp = true;
                    return;
                }
            }
            else if (!isUp && player.Life < 0)
            {
                canToMaxDepth = curDepth;
                if (GetCameraPercentageToWorldPos(0.5f) < curPlayerY)
                {
                    float distanceToCenter = curPlayerY - GetCameraPercentageToWorldPos(0.5f);
                    float currentSpeed = ToTargetSpeed(distanceToCenter);

                    if (currentSpeed > 0.1f)
                    {
                        player.transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);
                    }
                    else
                    {
                        isUp = true;
                    }
                }
            }

            //收钩
            if (isUp)
            {
                if (player.IsMax)
                {
                    player.transform.Translate(Vector2.up * fastUpSpeed * Time.deltaTime);
                }
                else
                {
                    player.transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);
                }

                if (curDepth <= 10 || player.IsMax)
                {
                    player.SetControlState(false);

                    float curPlayerX = player.transform.position.x;
                    if (curPlayerX != 0)
                    {
                        float smoothTime = 10f;
                        player.transform.position = Vector3.Lerp
                            (
                                player.transform.position,
                                new Vector3(0f, player.transform.position.y, player.transform.position.z),
                                smoothTime * Time.deltaTime
                            );

                        if (Mathf.Abs(curPlayerX - 0f) < 0.01f)
                        {
                            isEnd = true;
                            Debug.Log("到站了");
                        }
                    }
                }
                if(curDepth <= 7.5f)
                {
                    endString.SetActive(true);
                    player.SetString(true, true);
                }
                if (curDepth <= 0)
                {
                    endString.SetActive(false);
                    player.animator.enabled = true;
                    player.animator.SetTrigger("isEndFishing");
                    Debug.Log("游戏结束，结算分数");
                    isUp = false;
                    isPlay = false;
                }
            }
        }
    }

    #endregion

    private float GetCameraPercentageToWorldPos(float percentage)
    {
        return mainCamera.ViewportToWorldPoint(new Vector3(0.5f, percentage, mainCamera.nearClipPlane)).y; ;
    }
    
    private float ToTargetSpeed(float distance)    //下落减速
    {
        float slowdownFactor = Mathf.Clamp01(distance / 1.5f);
        return moveSpeed * slowdownFactor;
    }

    private void ControlLandBackground()
    {
        land.gameObject.SetActive(mainCamera.transform.position.y > -15f);
    }


    #region 外部接口

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ReStartGame(bool reallyPlay)
    { 
        if(Time.timeScale == 0)
        {   
            //如果是暂停返回，先取消暂停状态
            UIManager.Instance.PauseGame();
        }

        isPlay = false;
        isDown = true;
        isUp = false;

        //复位
        mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        land.gameObject.SetActive(true);
        player.Init();

        //3s后isPlay为true
        if (reallyPlay)
        {
            UIManager.Instance.StartGame();
        }
        else
        {
            UIManager.Instance.PanelOnGame.gameObject.SetActive(false);
            UIManager.Instance.PanelPrepare.gameObject.SetActive(true);
        }
    }

    #endregion

    private IEnumerator ToTargetFastSpeed()
    {
        float distence = 6f;
        yield return null;
        while(distence > 0)
        {
            distence -= Time.deltaTime;
        }

    }
}
