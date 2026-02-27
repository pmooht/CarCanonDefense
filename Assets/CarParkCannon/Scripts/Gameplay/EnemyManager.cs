using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private GameObject m_EnemyType1Prefab;
    [SerializeField] private GameObject m_EnemyType2Prefab;
    [SerializeField] private int m_NumRows = 5;
    [SerializeField] private int m_EnemiesPerRow = 5;
    [SerializeField] private int m_NumEnemyType1 = 2;
    [SerializeField] private int m_NumEnemyType2 = 3;
    [SerializeField] private float m_RowSpacing = 50f;
    [SerializeField] private float m_EnemySpacing = 50f;
    [SerializeField] private float m_StartY = 300f;
    [SerializeField] private float m_StartX = 350f;
    [SerializeField] private float m_EnemySpeed = 2f;
    [SerializeField] private float m_SpawnInterval = 0.5f;

    [SerializeField] private int m_EnemyType1Health = 1;
    [SerializeField] private int m_EnemyType1HitPower = 1;
    [SerializeField] private int m_EnemyType2Health = 1;
    [SerializeField] private int m_EnemyType2HitPower = 1;

    private List<GameObject> m_Enemies = new List<GameObject>();
    private int m_TotalEnemies;
    private int m_EnemiesDestroyed = 0;
    private bool m_SpawnComplete = false;

    void Start()
    {
        if (m_NumEnemyType1 + m_NumEnemyType2 != m_EnemiesPerRow)
        {
            m_NumEnemyType2 = m_EnemiesPerRow - m_NumEnemyType1;
        }
        m_TotalEnemies = m_NumRows * m_EnemiesPerRow;
        StartCoroutine(SpawnEnemiesOverTime());
    }

    private System.Collections.IEnumerator SpawnEnemiesOverTime()
    {
        for (int row = 0; row < m_NumRows; row++)
        {
            List<int> positions = new List<int>();
            for (int col = 0; col < m_EnemiesPerRow; col++)
            {
                positions.Add(col);
            }
            positions.Shuffle();

            List<int> type1Positions = positions.GetRange(0, m_NumEnemyType1);
            List<int> type2Positions = positions.GetRange(m_NumEnemyType1, m_NumEnemyType2);

            for (int col = 0; col < m_EnemiesPerRow; col++)
            {
                Vector3 spawnPos = new Vector3(m_StartX + col * m_EnemySpacing, m_StartY + row * m_RowSpacing, 0);
                GameObject enemyPrefab = type1Positions.Contains(col) ? m_EnemyType1Prefab : m_EnemyType2Prefab;
                GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, transform);
                m_Enemies.Add(enemyObj);
                enemyObj.name = $"Enemy_{row}_{col}";

                Enemy enemyScript = enemyObj.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    if (type1Positions.Contains(col))
                    {
                        enemyScript.m_Health = m_EnemyType1Health;
                        enemyScript.m_HitPower = m_EnemyType1HitPower;
                    }
                    else
                    {
                        enemyScript.m_Health = m_EnemyType2Health;
                        enemyScript.m_HitPower = m_EnemyType2HitPower;
                    }
                }

                yield return new WaitForSeconds(m_SpawnInterval);
            }
        }
        m_SpawnComplete = true;
    }

    void Update()
    {
        // if (GameControl.m_Current.IsGamePaused())
        // {
        //     return;
        // }

        int initialCount = m_Enemies.Count;
        m_Enemies.RemoveAll(enemy => enemy == null);
        int destroyedCount = initialCount - m_Enemies.Count;
        m_EnemiesDestroyed += destroyedCount;

        foreach (GameObject enemy in m_Enemies)
        {
            if (enemy != null)
            {
                enemy.transform.Translate(Vector3.left * Time.deltaTime * m_EnemySpeed);
            }
        }

        if (m_SpawnComplete && m_EnemiesDestroyed >= m_TotalEnemies)
        {
            GameManager.Current.HandleWin();
        }
    }
}