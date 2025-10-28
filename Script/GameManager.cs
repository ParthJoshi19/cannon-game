using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private float surviveTime;
    private bool isAlive = true;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Update()
    {
        if (isAlive)
            surviveTime += Time.deltaTime;
    }

    public void GameOver()
    {
        isAlive = false;
        Debug.Log("?? Game Over! You survived: " + Mathf.RoundToInt(surviveTime) + " seconds");
        Invoke(nameof(Restart), 2f);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
