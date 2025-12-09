using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject NomalCat;
    public GameObject FatCat;
    public GameObject PirateCat;
    public GameObject Boss;
    public GameObject ReStart;
    

    public RectTransform levelfront;
    public Text LevelText;
    int level = 0;
    int score = 0;


    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (instance == null)
        {
            instance = this;
        }
        Time.timeScale = 1.0f;

    }
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("MakeCat", 0.0f, 1.0f);


    }

    private void MakeCat()
    {
        if (level == 0)
        {
            Instantiate(NomalCat);
        }
        
        if (level == 1)
        {
            Instantiate(NomalCat);
            int p = Random.Range(0, 10);
            if (p < 2) Instantiate(NomalCat);
        }
        else if (level == 2)
        {
            Instantiate(NomalCat);
            int p = Random.Range(0, 10);
            if (p < 5) Instantiate(NomalCat);
        }
        else if (level == 3)
        {
            Instantiate(NomalCat);
            Instantiate(FatCat);
            int p = Random.Range(0, 10);
            if (p < 2) Instantiate(NomalCat);
        }

        else if (level == 4)
        {
            Instantiate(NomalCat);
            Instantiate(PirateCat);
            Instantiate(FatCat);

        }
        else if (level >= 5)
        {
            Instantiate(NomalCat);
            Instantiate(PirateCat);
            Instantiate(FatCat);

        }
    }
    public void GameOver()
    {
        ReStart.SetActive(true);
        Time.timeScale = 0.0f;

    }
    public void AddScore()
    {
        score++;
        level = score / 15;
        LevelText.text = level.ToString();
        levelfront.localScale = new Vector3((score - level * 15) / 15.0f,1f,1f);
    }    
}
