using System.Xml.Serialization;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] public int m_Health = 1;
    [SerializeField] public int m_HitPower = 1;

    public GameObject m_KillParticle;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            m_Health--;
            if (m_Health <= 0)
            {
                CreateKillParticle();
                Destroy(gameObject);
            }
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Castle"))
        {
            Castle castle = collision.gameObject.GetComponent<Castle>();
            if (castle != null)
            {
                castle.TakeDamage(m_HitPower);
            }
            CreateKillParticle();
            Destroy(gameObject);
        }
    }

    private void CreateKillParticle()
    {
        GameObject obj = Instantiate(m_KillParticle);
        obj.transform.position = transform.position;
        Destroy(obj, 4);
    }
}