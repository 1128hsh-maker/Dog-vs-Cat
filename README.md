🐶🍖 Feed the Cats – Unity Mini Game

고양이들이 하늘에서 내려오며 먹이를 기다립니다!
플레이어는 강아지(Dog) 를 좌우로 움직여 Food 를 뿌리고,
배고픈 고양이들을 배부르게(Full) 만들어 점수를 올리는 캐주얼 게임입니다.

🎮 게임 설명

마우스로 Dog 를 좌우로 조작합니다.

Dog는 지속적으로 Food 를 위로 발사합니다.

다양한 종류의 Cats 가 랜덤 위치에서 등장하며 아래로 내려옵니다.

Food를 먹으면 Cat의 Energy Bar 가 차오릅니다.

Energy가 가득 차면 Cat은 Happy(Full) 상태가 되고, 점수를 획득합니다.

Cat이 땅까지 내려오면 Game Over!

점수에 따라 Level이 자동 증가하며 더 강한 Cats가 등장합니다.

🗂️ 스크립트 구성

아래는 이 프로젝트의 모든 스크립트와 간단한 설명 및 전체 소스 코드입니다.

StartButton.cs

메인 화면에서 게임 시작 버튼 처리

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("MainScene");
    }
}

GameManager.cs

게임 전체 시스템 제어 (레벨, 스코어, 고양이 생성, 게임오버)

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
        levelfront.localScale = new Vector3((score - level * 15) / 15.0f, 1f, 1f);
    }
}

Food.cs

Dog가 발사하는 먹이(위로 이동)

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    void Update()
    {
        transform.position += Vector3.up * 0.5f;

        if (transform.position.y > 27.0f)
        {
            Destroy(gameObject);
        }
    }
}

Dog.cs

플레이어 캐릭터 — 마우스로 좌우 움직이며 Food를 생성

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dog : MonoBehaviour
{
    public GameObject food;

    void Start()
    {
        InvokeRepeating("MakeFood",0f,0.1f);
    }

    private void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float x = mousePos.x;

        if(x > 8.5f) x = 8.5f;
        if(x < -8.5f) x = -8.5f;

        transform.position = new Vector2(x, transform.position.y);
    }

    void MakeFood()
    {
        float x = transform.position.x;
        float y = transform.position.y + 2.0f;
        Instantiate(food, new Vector2(x, y), Quaternion.identity);
    }
}

Cat.cs

고양이 종류에 따른 속도/필요 먹이량/크기 설정 + 먹이 처리 + 점수 증가

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    public GameObject hungryCat;
    public GameObject fullCat;
    public RectTransform front;

    public int type;

    float full = 5.0f;
    float energy = 0.0f;
    float speed = 0.05f;
    bool isFull = false;

    void Start()
    {
        float x = Random.Range(-9.0f, 9.0f);
        float y = 30.0f;
        transform.position = new Vector3(x, y, 0.0f);

        if (type == 1)
        {
            speed = 0.05f;
            full = 5f;
        }
        if (type == 2) 
        {
            speed = 0.02f;
            full = 10f;
        }
        if(type == 3)
        {
            speed = 0.1f;
            full = 3f;
            float size = 0.8f;
            transform.localScale = new Vector2(size, size);
        }
    }

    void Update()
    {
        if (energy < full)
        {
            transform.position += Vector3.down * speed;

            if (transform.position.y < -16.0f)
            {
                GameManager.instance.GameOver();
            }
        }
        else
        {
            if (transform.position.x >= 0)
                transform.position += Vector3.right * 0.05f;
            else
                transform.position += Vector3.left * 0.05f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Food")
        {
            if (energy < full)
            {
                energy += 1.0f;
                front.localScale = new Vector3(energy / full, 1.0f, 1.0f);
                Destroy(collision.gameObject);
            }

            if (energy == full)
            {
                if (!isFull)
                {
                    isFull = true;
                    hungryCat.SetActive(false);
                    fullCat.SetActive(true);
                    Destroy(gameObject, 3.0f);
                    GameManager.instance.AddScore();
                }
            }
        }
    }
}

🏆 게임 목표

가능한 한 많은 Cats를 배불리 먹여서 Level을 높이고 점수를 달성하세요!

Level이 증가할수록 더 많은 고양이와 더 어려운 조합이 등장합니다.

▶️ 실행 방법

Unity 프로젝트 열기

StartScene 실행

Start 버튼 클릭

마우스로 Dog 조작 → Food 발사

Cats를 배부르게 만들며 점수 획득
