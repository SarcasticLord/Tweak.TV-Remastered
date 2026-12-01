using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{

    public Transform EnemyPoint;
    public GameObject Enemy1; 
    public GameObject Enemy2;
    public GameObject EnemyExists;
    

    public bool facingRight = true;

    //public int enemyCount = 0;
    //public int maxEnemies = 10;

    public int spawnGap = 5;

    private bool isSpawning = false;
    private int nextEnemy = 0; // alternates between spawning the bee and the rat

    private Coroutine EnemyCoroutine;

    void Start()
    {
        StartCoroutine(EnemySpawn());
    }

    void Update()
    {
        
    }

    IEnumerator EnemySpawn() // this spawns them once then will spawn more after x seconds
    {
        while (true)
        {
            for (int i = 0; i < TweakManager.instance.enemiesToSpawn; i++)
            {
                if (GameController.instance.increaseCurrEnemyCount())
                {
                    if(nextEnemy == 0)
                    {
                        EnemyExists = Instantiate(Enemy1, EnemyPoint.position, facingRight ? EnemyPoint.rotation : Quaternion.Euler(-90, 0, 0));
                        nextEnemy = 1;
                    }
                    else
                    {
                        EnemyExists = Instantiate(Enemy2, EnemyPoint.position, facingRight ? EnemyPoint.rotation : Quaternion.Euler(-90, 0, 0));
                        nextEnemy = 0;
                    }
                    
                }
            }
            
            yield return new WaitForSeconds(spawnGap);  
        } 
    }
}
