using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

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
        } else if (collision.CompareTag("Boost")) {
            boostText.gameObject.SetActive(true);
            currentSpeed = boostSpeed;
            Destroy(collision.gameObject);
        } 
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed = regularSpeed;   
        boostText.gameObject.SetActive(false);        
    }
}
