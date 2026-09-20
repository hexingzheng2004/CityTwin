using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartUI : MonoBehaviour
{
    public void DisableSelf()
    {
        //禁用当前对象
        gameObject.SetActive(false);
    }
}