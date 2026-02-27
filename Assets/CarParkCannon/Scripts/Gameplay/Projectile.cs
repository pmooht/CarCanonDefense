using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] public float m_Speed = 5f;
    protected GameObject m_Target;
    protected Vector2 m_Direction;

    public virtual void Initialize(GameObject target)
    {
        m_Target = target;
        if (target != null)
        {
            m_Direction = (target.transform.position - transform.position).normalized;
        }
        else
        {
            m_Direction = Vector2.right;
        }
        Destroy(gameObject, 5f);
    }

    public virtual void UpdateMovement() { }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
}