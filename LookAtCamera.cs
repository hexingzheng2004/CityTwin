using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    //让UI朝向摄像机
    //定义摄像机
    public GameObject targetCamera;
    //鼠标点击后跳转的目标位置
    public Transform targetTransform;

    private void Awake()
    {
        //为摄像机赋值
        //targetCamera = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        //通过transform看向目标
        transform.LookAt(targetCamera.transform);
    }

    private void OnMouseDown()
    {
        //调用摄像机的移动到目标位置方法
        targetCamera.SendMessage("OnClickMove", targetTransform);
    }
}