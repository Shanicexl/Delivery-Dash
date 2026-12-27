using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Threading.Tasks;

public class Driver : MonoBehaviour
{
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float delaySeconds = 0.3f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] TMP_Text boostText;
    [SerializeField] AudioClip pickupSFX;
    [SerializeField] float pickupVol = 0.5f;
    [SerializeField] AudioClip devliverSFX;
    [SerializeField] float deliverVol = 0.5f;
    [SerializeField] int Health = 100;
    [SerializeField] TMP_Text healthText;
    [SerializeField] int score = 0;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] int pickupRemaining = 5;
    bool hasPackage = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
        
    }

    int steer, move;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1;
        }
        else
            steer = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1;
        }
        else
            move = 0;


        transform.Rotate(0, 0, steer * steerSpeed * Time.deltaTime);
        transform.Translate(0, move * currentSpeed * Time.deltaTime, 0);

        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Pickup Package") && !hasPackage) { 
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            AudioSource.PlayClipAtPoint(pickupSFX, collision.gameObject.transform.position, pickupVol);
            Destroy(collision.gameObject, delaySeconds);
            Debug.Log("Package collected!");
        } else if (collision.gameObject.tag.StartsWith("Customer") && hasPackage) {
            GetComponent<ParticleSystem>().Stop();
            hasPackage = false;
            AudioSource.PlayClipAtPoint(devliverSFX, collision.gameObject.transform.position, deliverVol);
            Debug.Log("Customer has been served.");
            score += 50;
            scoreText.text = "Score: " + score.ToString();
            pickupRemaining--;
            if (pickupRemaining <= 0)
            {
                StartCoroutine(WinGame());
            }
        } else if (collision.CompareTag("Boost")) {
            boostText.gameObject.SetActive(true);
            currentSpeed = boostSpeed;
            Destroy(collision.gameObject);
        } 
    }

    async void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed = regularSpeed;   
        boostText.gameObject.SetActive(false);
        Health -= 5;
        healthText.text = "Health: " + Health.ToString();
        if (Health <= 0)
        {
            StartCoroutine(GameOver());
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject.FindWithTag("Player").GetComponent<Renderer>().material.color = Color.red;
                if (this == null) return;
                await Task.Delay(200);
                GameObject.FindWithTag("Player").GetComponent<Renderer>().material.color = Color.white;
                await Task.Delay(200);
                if (this == null) return;
            }
        }
        
    }

    IEnumerator WinGame()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("WinScene");
    }

    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("GameOverScene");
    }

}
