using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIAnimations : MonoBehaviour
{
    public GameObject startUI;

    //Start界面动画状态机
    public Animator startAnimator;
    public Animator UIAnimator;
    public Animator MidAnimator;

    //是否进入系统
    private bool isStart;
    //是否UI滑出
    private bool isSlideOut = false;
    private bool isMiddleOut = true;

    private void Awake()
    {
        isStart = false;
        //设置动画状态机中的参数IsEnter为假
        startAnimator.SetBool("IsEnter", false);
    }

    public void OnHomeButtonClick()
    {
        if (isSlideOut)
        {
            UIAnimator.SetBool("IsSliderOut", false);
            isSlideOut = false;
        }
        else
        {
            UIAnimator.SetBool("IsSliderOut", true);
            isSlideOut = true;
        }
    }

    public void OnMenuButtonClick()
    {
        if (isMiddleOut)
        {
            isMiddleOut = false;
            MidAnimator.SetBool("IsMiddleOut", false);
        }
        else
        {
            isMiddleOut = true;
            MidAnimator.SetBool("IsMiddleOut", true);
        }
    }

    public void OnEnterButtonClick()
    {
        isStart = true;
        //设置动画状态机中的参数IsEnter为真
        startAnimator.SetBool("IsEnter", isStart);
        //延迟调用方法
        Invoke("DisableGameObject", 1.0f);
    }

    public void OnExitButtonClick()
    {
        //按下退出按钮，激活开始界面
        startUI.SetActive(true);
        isStart = false;
        //设置动画状态机中的参数IsEnter
        startAnimator.SetBool("IsEnter", isStart);
        startUI.SetActive(true);
    }

    private void DisableGameObject()
    {
        startUI.SetActive(false);
    }
}