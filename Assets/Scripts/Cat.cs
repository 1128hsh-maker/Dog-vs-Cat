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

    // Start is called before the first frame update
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

    // Update is called once per frame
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
            {
                transform.position += Vector3.right * 0.05f;
            }
            else
            {
                transform.position += Vector3.left * 0.05f;
            }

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


            


                
   

