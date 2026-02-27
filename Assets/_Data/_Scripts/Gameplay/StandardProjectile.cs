using UnityEngine;

public class StandardProjectile : Projectile
{
    public override void Initialize(GameObject target)
    {
        base.Initialize(target);
    }

    public override void UpdateMovement()
    {
        transform.Translate(m_Direction * m_Speed * Time.deltaTime);
    }

    void Update()
    {
        UpdateMovement();
    }
}