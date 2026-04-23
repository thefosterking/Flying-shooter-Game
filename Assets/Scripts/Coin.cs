using UnityEngine;
using UnityEngine.Audio;

public class Coin : MonoBehaviour
{
    private GameManager gameManager;
    public AudioSource audioSource;
    public AudioClip coin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        Destroy(this.gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            AudioSource.PlayClipAtPoint(coin, transform.position);
            gameManager.AddScore(1);
            Destroy(this.gameObject);
        }
    }
}
