using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ===== GameOver UI =====
    public GameObject gameOverPanel;
    public MoveForward moveForward;
    public NewLineBody newLineBody;
    private bool isGameOver = false;

    // ===== Crowns & Diamond Collection =====
    public int totalCrown = 3;
    public int totalDiamond = 10;
    private int collectedCrown = 0;
    public int collectedDiamond = 0;
    public TextMeshProUGUI crowntext;
    public TextMeshProUGUI diamondtext;

    // ===== BGM Play =====
    private AudioSource bgm;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        bgm = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (bgm != null && bgm.clip != null)
        {
            bgm.clip.LoadAudioData();
        }

        gameOverPanel.SetActive(false);
        updateCrownUI();
        updateDiamondUI();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        StopMusic();
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CollectCrown()
    {
        if (collectedCrown >= totalCrown) return;
        collectedCrown++;
        updateCrownUI();
    }

    public void CollectDiamond()
    {
        if (collectedDiamond >= totalDiamond) return;
        collectedDiamond++;
        updateDiamondUI();
    }

    public void updateCrownUI()
    {
        if (crowntext != null)
        {
            crowntext.text = $"Crowns: {collectedCrown}/{totalCrown}";
        }
    }

    public void updateDiamondUI()
    {
        if (diamondtext != null)
        {
            diamondtext.text = $"Diamond: {collectedDiamond}/{totalDiamond}";
        }
    }

    public void StartMusic()
    {
        if (bgm != null && !bgm.isPlaying)
        {
            bgm.Play();
        }
    }

    public void StopMusic()
    {
        if (bgm != null && bgm.isPlaying)
        {
            bgm.Stop();
        }
    }
}