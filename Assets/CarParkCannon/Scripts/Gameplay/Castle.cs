using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Castle : MonoBehaviour
{
    [SerializeField] private int m_MaxHealth = 100;
    private int m_CurrentHealth;
    [SerializeField] private UnityEngine.UI.Text m_HealthText;
    public GameObject m_KillParticle;

    void Start()
    {
        m_CurrentHealth = m_MaxHealth;
        if (m_HealthText != null) m_HealthText.text = m_CurrentHealth.ToString();
    }

    public void TakeDamage(int damage)
    {
        m_CurrentHealth -= damage;
        if (m_HealthText != null) m_HealthText.text = m_CurrentHealth.ToString();
        if (m_HealthText != null && m_CurrentHealth <= 30) m_HealthText.color = Color.red;
        if (m_CurrentHealth <= 0)
        {
            GameManager.Current.HandleLose();
            GameObject obj = Instantiate(m_KillParticle);
            obj.transform.position = transform.position;
            Destroy(obj, 4);
            Destroy(gameObject);
        }
    }
}