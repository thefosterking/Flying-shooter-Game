using UnityEngine;

public class Shield : MonoBehaviour
{
    public float shieldDuration = 5f;
    private PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(this.gameObject, shieldDuration);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.ActivateShield(shieldDuration);
            Destroy(this.gameObject);
        }
    }
}
