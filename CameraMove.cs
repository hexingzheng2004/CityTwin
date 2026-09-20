using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public float rotateSpeed = 60f;//旋转速度
    public float accSpeed = 20f;//加速度
    public float normalSpeed = 10f;//正常速度
    public float clikMoveSpeed = 2f;//点击移动插值速度

    private float moveSpeed;//摄像机移动速度
    private bool isMouseDown = false;//鼠标是否按下
    private float y = 0;

    private void Update()
    {
        if (Input.GetMouseButton(1))
        {
            //鼠标右键持续按下
            isMouseDown = true;
            //鼠标图标隐藏并锁定
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            isMouseDown = false;
            //鼠标图标显示解除锁定
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        //如果持续按下 键盘左shift
        if (Input.GetKey(KeyCode.LeftShift))
        {
            moveSpeed = accSpeed;
        }
        else
        {
            moveSpeed = normalSpeed;
        }

        //按下QE 抬起 降低视角位置
        if (Input.GetKey(KeyCode.Q))
        {
            y = 1.0f;
        }
        else if (Input.GetKey(KeyCode.E))
        {
            y = -1.0f;
        }
        else
        {
            y = 0;
        }
    }

    private void FixedUpdate()
    {
        if (isMouseDown)
        {
            Move();
        }
    }

    private void Move()
    {
        //获取水平和垂直方向输入，wasd 上下左右
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        //获取鼠标左右上下移动位移
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        //前后左右移动 上下
        Vector3 moveDirection = new Vector3(h, y, v).normalized;
        if (moveDirection.magnitude >= 0.1f)
        {
            transform.Translate(moveDirection * moveSpeed * Time.fixedDeltaTime, Space.Self);
        }
        //旋转
        if (mouseX != 0 || mouseY != 0)
        {
            //水平方向 绕Y轴旋转 以自身为坐标系
            transform.Rotate(Vector3.up, mouseX * rotateSpeed * Time.fixedDeltaTime, Space.Self);
            //上下方向 绕轴旋转 以世界空间为坐标系
            transform.Rotate(Vector3.left, mouseY * rotateSpeed * Time.fixedDeltaTime, Space.Self);
            //z轴不变
            transform.rotation=new Quaternion(transform.rotation.x,transform.rotation.y,0,transform.rotation.w);
        }
    }

    public void OnClickMove(Transform targetTransform)
    {
        //Debug.Log("鼠标点击了"+gameObject.name);
        //移动到目标位置 协程方法
        StartCoroutine(OnClickMoveCoroutine(targetTransform));
    }

    private IEnumerator OnClickMoveCoroutine(Transform target)
    {
        //没有摄像机到达目标位置之前，保持移动
        while (Vector3.Distance(transform.position, target.position) > 0.1f
        && Quaternion.Angle(transform.rotation, target.rotation) > 3.0f)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, clikMoveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, clikMoveSpeed * Time.deltaTime);
            yield return null;
        }
        //到达目标位置后, 将摄像机的位置和旋转设置为目标的位置和旋转
        transform.position = target.position;
        transform.rotation = target.rotation;
    }
}