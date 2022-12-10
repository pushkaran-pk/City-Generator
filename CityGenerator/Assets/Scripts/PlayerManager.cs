using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public GameObject fuelObj;
    public float Duration;
    public float playerRadius;
    public float fuelValue;
    public GameObject GameOverUI;
    public Slider slider;
    public GameObject PauseUI;
    public float currentScore;
    public Text currentScoreText;
    public Text ScoreText;
    public Text HighScoreText;

    float interval;
    bool EscPressed = false;
    Vector3 StartPos;

    private void Start()
    {
        StartPos = transform.position;
    }
    void Update()
    {
        if (fuelValue <= 0)
        {
            GameOverUI.SetActive(true);
            SetHighScore();
            int b = (int)currentScore;
            ScoreText.text = "YOUR SCORE: " + b.ToString(); 
            HighScoreText.text = "YOUR HIGHSCORE: " + PlayerPrefs.GetFloat("HighScore", 0).ToString();

            return;
        }

        currentScore += Time.deltaTime;
        int a = (int)currentScore;
        currentScoreText.text = "YOUR SCORE: " + a.ToString();
        interval += Time.deltaTime;
        fuelValue -= Time.deltaTime;
        fuelValue = Mathf.Clamp(fuelValue, 0, 100);
        slider.value = fuelValue/100;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EscPressed = !EscPressed;
        }

        if (EscPressed)
        {
            PauseUI.SetActive(true);
        }

        else
        {
            PauseUI.SetActive(false);
        }

        if(interval >= Duration)
        {
            Instantiate(fuelObj, SelectSpawnPoint(transform.position), Quaternion.identity);
            interval = 0;
        }
    }

    public Vector3 SelectSpawnPoint(Vector3 center)
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, playerRadius);
        List<Collider> roads = new List<Collider>();
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("road"))
            {
                roads.Add(hitCollider);
 //               hitCollider.tag = "Untagged";
//                return hitCollider.transform.position + new Vector3(0f, 0.5f, 0f);
            }
        }

        if (roads.Count > 0)
        {
            int r = Random.Range(0, roads.Count);
            return roads[r].transform.position + new Vector3(0f, 0.5f, 0f);
        }

        return StartPos;
    }

    public void PlayAgain()
    {
        SetHighScore();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        SetHighScore();
        Application.Quit();
    }

    private void SetHighScore()
    {
        if (PlayerPrefs.GetFloat("HighScore", 0) < currentScore)
        {
            PlayerPrefs.SetFloat("HighScore", (int)currentScore);
        }
    }
}
