using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //how to define a variable
    //1. access modifier: public or private
    //2. data type: int, float, bool, string
    //3. variable name: camelCase
    //4. value: optional

    public int lives;
    public GameManager gameManager;
    public GameObject explosionPrefab;
    public bool isShielded = false;
    public AudioClip powerUpSound;
    public AudioClip powerDownSound;

    private AudioSource audioSource;
    private float playerSpeed;
    private float horizontalInput;
    private float verticalInput;

   // private float horizontalScreenLimit = 9.5f;
    //private float verticalScreenLimit = 2f;

    public GameObject bulletPrefab;

    void Start()
    {
        playerSpeed = 6f;
        lives = 3;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gameManager.ChangeLivesText(lives);
        audioSource = GetComponent<AudioSource>();
        //This function is called at the start of the game

    }

    void Update()
    {
        //This function is called every frame; 60 frames/second
        Movement();
        Shooting();

    }

    // lose life
    public void LoseALife()
    {
        if (!isShielded)
        {
            lives--;
            gameManager.ChangeLivesText(lives);
            if (lives == 0)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                Destroy(this.gameObject);
            }
        }
    }

    // shield method
    public void ActivateShield(float duration)
    {
        StartCoroutine(ShieldCoroutine(duration));
    }

    IEnumerator ShieldCoroutine(float duration)
    {
        isShielded = true;
        audioSource.PlayOneShot(powerUpSound);
        yield return new WaitForSeconds(duration);
        isShielded = false;
        audioSource.PlayOneShot(powerDownSound);
    }

    void Shooting()
    {
        //if the player presses the SPACE key, create a projectile
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }
    }

    void Movement()
    {
        //Read the input from the player
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        //Move the player
        transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * playerSpeed);

        float horizontalScreenSize = gameManager.horizontalScreenSize;
        float verticalScreenSize = gameManager.verticalScreenSize;
        //Player leaves the screen horizontally
        if (transform.position.x > horizontalScreenSize || transform.position.x <= -horizontalScreenSize)
        {
            transform.position = new Vector3(transform.position.x * -1, transform.position.y, 0);
        }
        //Player leaves the screen vertically
        /*if (transform.position.y > verticalScreenLimit || transform.position.y <= -verticalScreenLimit)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y * -1, 0);
        } */
        if (transform.position.y > verticalScreenSize - 5f)
        {
            Vector3 newPosition = new Vector3(transform.position.x, verticalScreenSize - 5f, transform.position.z);
            transform.position = newPosition;
        }
        else if (transform.position.y <= -3.5f)
        {
            transform.position = new Vector3(transform.position.x, -3.5f, transform.position.z);
        }
    }

}