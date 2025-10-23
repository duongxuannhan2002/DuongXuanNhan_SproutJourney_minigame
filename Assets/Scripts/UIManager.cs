using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject WinPanel;
    public TextMeshProUGUI textTarget;
    private void OnEnable()
    {
        GameManager.OnWinGame += WinGame;
    }

    private void OnDisable()
    {
        GameManager.OnWinGame -= WinGame;
    }

    private void Update()
    {
        textTarget.SetText("Target: " + GameManager.instance.target.ToString());
    }

    public void onClickNext()
    {
        WinPanel.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void onClickRestart()
    {
        WinPanel.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void WinGame()
    {
        WinPanel.SetActive(true);
    }
}
