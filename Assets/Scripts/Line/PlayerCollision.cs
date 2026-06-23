using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCollision : MonoBehaviour
{
    
    [HideInInspector] public bool isGameOver = false;
    private MoveForward moveForward;
    private NewLineBody newLineBody;

    private void Start()
    {
        moveForward = GetComponent<MoveForward>();
        newLineBody = GetComponent<NewLineBody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return;
        if (collision.gameObject.CompareTag("Wall"))
        {
            GameOver();
            FindObjectOfType<GameManager>().GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        if (moveForward != null && newLineBody != null)
        {
            moveForward.enabled = false;
            newLineBody.enabled = false;
        }
    }

    private void Update()
    {
        if ((isGameOver && Input.GetKeyDown(KeyCode.Escape)) || Input.GetKeyDown(KeyCode.Escape))
        {
            ResetGame();
        }
    }

    private void ResetGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }


}
