using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string _level1 = "Level01";
    [SerializeField] private string _level2 = "Level02";
    [SerializeField] private string _go = "GameOver";
    public static SceneLoader Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        GameManager.Instance.ResetParams();
        SceneManager.LoadScene(_level1);
    }

    public void GoNextLevel()
    {
        SceneManager.LoadScene(_level2);
    }

    public void GameOver()
    {
        SceneManager.LoadScene(_go);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
