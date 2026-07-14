using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMove : MonoBehaviour
{

    private void FixedUpdate()
    {
        if(GameManager.isGameOver || GameManager.isGamePaused || GameManager.isBoomerClicked || GameManager.isLevelUpFruit) return;
        if (EventSystem.current != null)
        {
            if (Input.GetMouseButton(0) && EventSystem.current.IsPointerOverGameObject())
                return;

            if (Input.touchCount > 0 &&
                EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                return;
        }
        Move();
    }
    private float speed = 30f;
    private void Move()
    {
        Vector3? screenPos = null;
        if(Input.GetMouseButton(0))
        {
            screenPos = Input.mousePosition;
        }
        if(Input.touchCount > 0)
        {
            screenPos = Input.GetTouch(0).position;
        }
        if(screenPos != null)
        {
            Vector3 mousePos = screenPos.Value;
            mousePos.z = Mathf.Abs(Camera.main.transform.position.z);
            Vector3 woldPos = Camera.main.ScreenToWorldPoint(mousePos);
            Vector3 target = new Vector3(woldPos.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            if(transform.position.x < -2.7f)
            {
                transform.position = new Vector3(-2.8f, transform.position.y, transform.position.z);
            }
            else if(transform.position.x > 2.32f)
            {
                transform.position = new Vector3(2.32f, transform.position.y, transform.position.z);
            }
        }
    }
    private void OnEnable()
    {
        GameManager.OnGameOver += StopLogic;
    }
    private void OnDisable()
    {
        GameManager.OnGameOver -= StopLogic;
    }
    private void StopLogic()
    {
        enabled = false;
    }
}
