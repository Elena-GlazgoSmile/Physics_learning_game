using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    private float TimeBtwAttack;
    public float startTineBtwAttack;
    public int enemyhealth;
    public float speed;
    public int damage;
    private float stopTime;
    public float startStopTime;
    public float normalSpeed;
    private Moving1 player;
    private ScoreManager sm;

    private void Start()
    {
        normalSpeed = speed;
        player = FindObjectOfType<Moving1>();
        sm = FindObjectOfType<ScoreManager>();
    }
    private void Update()
    {
        
        if (stopTime <= 0)
        {
            speed = normalSpeed;
        }
        else
        {
            speed = 0;
            stopTime -= Time.deltaTime;
        }
        if (enemyhealth <= 0)
        {
            sm.Kill();
            Destroy(gameObject);
        }
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
    public void TakeDamage(int damage)
    {
        stopTime = startStopTime;
        enemyhealth -= damage;
    }
    public void OnEnemyAttack()
    {
        player.health -= damage;
        TimeBtwAttack = startTineBtwAttack;
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player.health -= damage;
            TimeBtwAttack = startTineBtwAttack;
        }
    }
}
