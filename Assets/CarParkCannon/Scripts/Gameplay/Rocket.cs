using UnityEngine;

public class Rocket : Projectile
{
    public override void Initialize(GameObject target)
    {
        base.Initialize(target);
    }

    public override void UpdateMovement()
    {
        if (m_Target != null)
        {
            Vector2 direction = (m_Target.transform.position - transform.position).normalized;
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0, 0, targetAngle), 200f * Time.deltaTime);
            transform.Translate(Vector2.up * m_Speed * Time.deltaTime);
        }
    }

    void Update()
    {
        if (m_Target == null)
        {
            Destroy(gameObject);
        }
        else
        {
            UpdateMovement();
        }
    }
}