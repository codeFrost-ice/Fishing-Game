using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundCycle : MonoBehaviour
{
    private float seaLength = 15;
    private float totalDepth;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = GameManager.Instance.MainCamera;
        totalDepth = seaLength * 2;
    }

    void Update()
    {
        ControlBackgroundCycle();
    }

    private void ControlBackgroundCycle()
    {
        var curPos = transform.position;
        var curCameraPos = mainCamera.transform.position;

        if (curCameraPos.y <= -seaLength)
        {
            if (curCameraPos.y > transform.position.y + totalDepth / 2)
            {
                curPos.y += totalDepth;
                transform.position = curPos;
            }
            else if (mainCamera.transform.position.y < transform.position.y - totalDepth / 2)
            {
                curPos.y -= totalDepth;
                transform.position = curPos;
            }
        }
    }
}
