using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveIfFirstClick : MonoBehaviour
{
    MoveForward moveForward;
    NewLineBody newLineBody;
    PlayerCollision playerCollision;
    
    private bool started = false;

    void Start()
    {
        moveForward = GetComponent<MoveForward>();
        newLineBody = GetComponent<NewLineBody>();
        
        if (moveForward != null && newLineBody != null) 
        { 
            moveForward.enabled = false;
            newLineBody.enabled = false;
        }
    }

    void Update()
    {
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.58f);
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && isGrounded && !started)
        {
            started = true;
            moveForward = GetComponent<MoveForward>();
            newLineBody = GetComponent<NewLineBody>();
            playerCollision = GetComponent<PlayerCollision>();
            if (moveForward != null && newLineBody != null && !playerCollision.isGameOver)
            {
                moveForward.enabled=true;
                newLineBody.enabled=true;
            }

            GameManager.Instance.StartMusic();
        }
    }
}
