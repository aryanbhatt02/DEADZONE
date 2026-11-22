using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSCamera : MonoBehaviour
{

    [SerializeField] Transform playerBody;
    [SerializeField] float yClamp;
    [SerializeField] float senstivity;

    float xRotation;
    
    void Start()
    {
        
    }

    
    void Update()
    {
        Vector2 mouse;

        // //>>>>>>>>>>--------- FOR Android ----------<<<<<<<<<<<<<<<
        if (Application.isMobilePlatform)
        {
            mouse = DragArea.swipeDelta;
        }
        else
        {
            //>>>>>>>>>>--------- FOR PC ----------<<<<<<<<<<<<<<<
            mouse = InputManager.Instance.playerInput.Player.Look.ReadValue<Vector2>();
        }

        float mouseX;
        float mouseY;

        if (Application.isMobilePlatform)
        {
            mouseX = mouse.x * senstivity * Time.deltaTime;
            mouseY = mouse.y * senstivity * Time.deltaTime;
        }
        else
        {
            mouseX = mouse.x * senstivity * Time.deltaTime;
            mouseY = mouse.y * senstivity * Time.deltaTime;
        }

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -yClamp, yClamp);

        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        playerBody.Rotate(Vector3.up * mouseX);

        DragArea.swipeDelta = Vector2.zero;
    }
}
