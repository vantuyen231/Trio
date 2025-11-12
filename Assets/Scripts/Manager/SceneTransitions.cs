using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    private Animator trasitionAnim;
    void Start()
    {
        trasitionAnim = GetComponent<Animator>();
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(Transition(sceneName));
    }
    IEnumerator Transition(string sceneName)
    {
        trasitionAnim.SetTrigger("end");
        yield return new WaitForSeconds(1);
        if (sceneName == "Game")
        {
            if (ManagerGame.Instance != null)
            {
                ManagerGame.Instance.ResetScore();
            }
        }
        // Them lenh goi SaveHighScore o day
        if (sceneName == "ScoreAndName")
        {
            if (ManagerGame.Instance != null)
            {
                ManagerGame.Instance.SaveHighScore();
                Debug.Log("Da goi SaveHighScore() truoc khi chuyen scene: " + sceneName);
            }
            else
            {
                Debug.LogError("ManagerGame Instance is null, khong the goi SaveHighScore()!");
            }
        }
        SceneManager.LoadScene(sceneName);
    }
}