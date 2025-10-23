using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int target;
    public static Action OnWinGame;

    void Awake()
    {
        // Dùng Awake để đảm bảo chạy sớm hơn các script khác trong scene
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            // Gọi thủ công cho scene đầu tiên
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void setWinGame()
    {
        Debug.Log("Win");
        OnWinGame?.Invoke();
        Time.timeScale = 0;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1;
        if (scene.name == "Level1") target = 1;
        if (scene.name == "Level2") target = 1;
        if (scene.name == "Level3") target = 5;
        if (scene.name == "Level4") target = 5;
        if (scene.name == "Level5") target = 4;
    }
}
