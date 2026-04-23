using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject cloudPrefab;
    public GameObject ShieldPickup;
    public GameObject enemyOnePrefab;
    public GameObject enemyTwoPrefab;
    public GameObject CoinPrefab;
    public float horizontalScreenSize;
    public float verticalScreenSize;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI ScoreText;

    public int score = 0;

    // Start is called before the first frame update
    void Start()
    {
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;

        CreateSky();

        InvokeRepeating("CreateEnemyOne", 1, 2);
        InvokeRepeating("CreateEnemyTwo", 1, 1);
        InvokeRepeating("CreateShieldPickup", 10, 20);
        InvokeRepeating("CreateCoin", 5, 5);

        ScoreText.text = "Score: " + score;
    }

    void CreateSky()
    {
        for(int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize,verticalScreenSize), 0), Quaternion.identity);
        }
    }
    // Update is called once per frame
    void Update()
    {
       
    }

    void CreateCoin()
    {
        Instantiate(CoinPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * .9f, verticalScreenSize - 5f, 0), Quaternion.identity);
    }
    void CreateEnemyOne()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * .9f, verticalScreenSize, 0), Quaternion.identity);
    }
    void CreateEnemyTwo()
    {
        Instantiate(enemyTwoPrefab, new Vector3(Random.Range(-14f, 5f), 6.5f, 0), Quaternion.identity);
    }
    void CreateShieldPickup()
    {
        Instantiate(ShieldPickup, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * .9f, verticalScreenSize - 5f, 0), Quaternion.identity);
    }
    
    public void ChangeLivesText (int currentLives)
    {
        livesText.text = "lives: " + currentLives;
    }
    public void AddScore(int earnedScore)
    {
        score += earnedScore;
        ScoreText.text = "Score: " + score;
    }
}
