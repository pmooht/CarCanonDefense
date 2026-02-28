using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Car : MonoBehaviour
{
    public enum Direction { Up, Down, Left, Right }
    [SerializeField] private Direction m_MoveDirection;

    private GridManager m_GridManager;
    private Vector2Int m_CurrentPos;

    public enum ProjectileType { Standard, Rocket }
    [SerializeField] private ProjectileType m_ProjectileType = ProjectileType.Standard;
    [SerializeField] private GameObject m_StandardProjectilePrefab;
    [SerializeField] private GameObject m_RocketPrefab;
    [SerializeField] private float m_FireRate = 1f;
    [SerializeField] private int m_MaxProjectilesPerShot = 1;

    private bool m_IsInSlot = false;
    private float m_NextFireTime;

    [SerializeField] private int m_MaxBullets = 5;
    private int m_CurrentBullets;
    [SerializeField] private float m_FadeSpeed = 0.1f;
    private float m_CurrentAlpha = 1f;

    public int m_ColorNum = 0;
    public Sprite[] m_CarSprites;
    public Sprite[] m_CanonSprites;

    public SpriteRenderer m_MainSprite;
    public GameObject m_Arrow;

    [SerializeField] private float m_ColliderCheckRadius = 0.5f;

    private static bool isCarMoving = false;

    public void Init(GridManager grid, Vector2Int pos, Direction dir)
    {
        m_GridManager = grid;
        m_CurrentPos = pos;
        m_MoveDirection = dir;
        m_CurrentBullets = m_MaxBullets;

        Transform spriteBase = transform.Find("base");
        if (spriteBase != null)
        {
            switch (m_MoveDirection)
            {
                case Direction.Up:
                    spriteBase.rotation = Quaternion.Euler(0, 0, 0);
                    break;
                case Direction.Down:
                    spriteBase.rotation = Quaternion.Euler(0, 0, 180);
                    break;
                case Direction.Left:
                    spriteBase.rotation = Quaternion.Euler(0, 0, 90);
                    break;
                case Direction.Right:
                    spriteBase.rotation = Quaternion.Euler(0, 0, -90);
                    break;
            }
        }

        if (m_ProjectileType == ProjectileType.Standard)
        {
            int randomCar = Random.Range(0, 3);
            m_ColorNum = randomCar;
            m_MainSprite.sprite = m_CarSprites[m_ColorNum];
        }
        else
        {
            m_ColorNum = 3;
        }
    }

    public void SetProjectileType(ProjectileType type)
    {
        m_ProjectileType = type;
    }

    private void Update()
    {
        if (GameManager.Current != null && GameManager.Current.IsGamePaused())
        {
            return;
        }

        if (m_IsInSlot && Time.time >= m_NextFireTime)
        {
            GameObject nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                ShootAtEnemy(nearestEnemy);
                m_NextFireTime = Time.time + 1f / m_FireRate;
            }
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(touch.position);
            Vector2 touchPos = new Vector2(worldPoint.x, worldPoint.y);

            Collider2D hit = Physics2D.OverlapPoint(touchPos);
            if (hit != null && hit.gameObject == gameObject)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    if (!isCarMoving)
                    {
                        Slide();
                    }
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    if (touch.tapCount == 2)
                    {
                        // you can add for android
                        //RotateDirection();
                    }
                }
            }
        }
    }

    private void ShootAtEnemy(GameObject target)
    {
        if (target == null) return;
        if (m_CurrentBullets <= 0) return;

        GameObject prefab = m_ProjectileType == ProjectileType.Standard ? m_StandardProjectilePrefab : m_RocketPrefab;
        if (prefab != null)
        {
            float angleStep = m_MaxProjectilesPerShot > 1 ? 15f / (m_MaxProjectilesPerShot - 1) : 0f;
            for (int i = 0; i < m_MaxProjectilesPerShot; i++)
            {
                Vector3 shootDirection3D = (target.transform.position - transform.position).normalized;
                float angleOffset = (m_MaxProjectilesPerShot - 1) * -angleStep / 2 + i * angleStep;
                Vector3 rotatedDirection = Quaternion.Euler(0, 0, angleOffset) * shootDirection3D;
                Vector2 shootDirection = new Vector2(rotatedDirection.x, rotatedDirection.y);

                GameObject projectile = Instantiate(prefab, transform.position + new Vector3(0, 0, -2), Quaternion.identity);
                Projectile projectileScript = projectile.GetComponent<Projectile>();
                if (projectileScript != null)
                {
                    projectileScript.Initialize(target);

                    if (m_ProjectileType == ProjectileType.Standard)
                    {
                        projectileScript.m_Speed = m_GridManager.ProjectileSpeed;
                    }
                    else
                    {
                        Rocket rocketScript = projectile.GetComponent<Rocket>();
                        if (rocketScript != null)
                        {
                            rocketScript.m_Speed = m_GridManager.RocketSpeed;
                        }
                    }
                }
            }
            m_CurrentBullets--;
            FadeCanon();
            if (m_CurrentBullets <= 0) DestroyCar();
        }
    }

    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(currentPos, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy;
            }
        }
        return nearest;
    }

    public void SetInSlot(bool inSlot)
    {
        m_IsInSlot = inSlot;
        if (inSlot)
        {
            m_Arrow.SetActive(false);
            m_MainSprite.sprite = m_CanonSprites[m_ColorNum];
            m_NextFireTime = Time.time;
            isCarMoving = false;
        }
    }

    private void OnMouseDown()
    {
        if (isCarMoving)
        {
            return;
        }
        Slide();
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1))
        {
            RotateDirection();
        }
    }

    private void RotateDirection()
    {
        int dirIndex = (int)m_MoveDirection;
        dirIndex = (dirIndex + 1) % 4;
        m_MoveDirection = (Direction)dirIndex;

        Transform arrow = transform.Find("base");
        if (arrow != null)
        {
            switch (m_MoveDirection)
            {
                case Direction.Up: arrow.rotation = Quaternion.Euler(0, 0, 0); break;
                case Direction.Down: arrow.rotation = Quaternion.Euler(0, 0, 180); break;
                case Direction.Left: arrow.rotation = Quaternion.Euler(0, 0, 90); break;
                case Direction.Right: arrow.rotation = Quaternion.Euler(0, 0, -90); break;
            }
        }
    }

    private void Slide()
    {
        if (m_GridManager == null)
        {
            return;
        }

        Vector2Int currentPos = m_CurrentPos;
        Vector3 startPos = m_GridManager.GetWorldPosition(m_CurrentPos);
        Vector2Int nextPos = currentPos + GetDirectionOffset(m_MoveDirection);
        List<Vector2Int> path = new List<Vector2Int> { currentPos };

        while (m_GridManager.IsInsideGrid(nextPos))
        {
            path.Add(nextPos);
            if (!m_GridManager.IsCellEmpty(nextPos))
            {
                Vector3 hitPos = m_GridManager.GetWorldPosition(nextPos);
                StartCoroutine(MoveToHitAndReturn(startPos, hitPos));
                return;
            }
            nextPos += GetDirectionOffset(m_MoveDirection);
        }

        Vector2Int edgePos = path[path.Count - 1];
        Vector3 edgePosWorld = m_GridManager.GetWorldPosition(edgePos);

        Vector2Int? slotPos = FindNearestAvailableSlot();
        if (slotPos.HasValue)
        {
            isCarMoving = true;

            Vector3 upPos = new Vector3(edgePosWorld.x, m_GridManager.GetWorldPosition(slotPos.Value).y, edgePosWorld.z);
            StartCoroutine(MoveToEdgeUpAndSlot(edgePosWorld, upPos, m_GridManager.GetWorldPosition(slotPos.Value), slotPos.Value));
            m_GridManager.UpdateGrid(m_CurrentPos, slotPos.Value, this);
            m_CurrentPos = slotPos.Value;
            return;
        }
        else
        {
            GameManager.Current?.ShowMessage("No available slot!", 1f);
            return;
        }
    }

    private Vector2Int GetDirectionOffset(Direction dir)
    {
        switch (dir)
        {
            case Direction.Up: return Vector2Int.up;
            case Direction.Down: return Vector2Int.down;
            case Direction.Left: return Vector2Int.left;
            case Direction.Right: return Vector2Int.right;
            default: return Vector2Int.zero;
        }
    }

    private System.Collections.IEnumerator MoveToEdgeUpAndSlot(Vector3 edgePos, Vector3 upPos, Vector3 slotPos, Vector2Int slotGridPos)
    {
        float durationPerPhase = 0.25f;
        float elapsed = 0f;

        Vector3 startPos = transform.position;
        while (elapsed < durationPerPhase)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationPerPhase;
            transform.position = Vector3.Lerp(startPos, edgePos, t);
            yield return null;
        }
        transform.position = edgePos;

        elapsed = 0f;
        while (elapsed < durationPerPhase)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationPerPhase;
            transform.position = Vector3.Lerp(edgePos, upPos, t);
            yield return null;
        }
        transform.position = upPos;

        elapsed = 0f;
        while (elapsed < durationPerPhase)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationPerPhase;
            transform.position = Vector3.Lerp(upPos, slotPos, t);
            yield return null;
        }
        transform.position = slotPos;

        SetInSlot(true);
    }

    private System.Collections.IEnumerator MoveToHitAndReturn(Vector3 startPos, Vector3 hitPos)
    {
        float durationPerPhase = 0.25f;
        float elapsed = 0f;

        isCarMoving = true;

        Vector3 currentPos = transform.position;
        bool collisionDetected = false;
        while (elapsed < durationPerPhase)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationPerPhase;
            Vector3 newPos = Vector3.Lerp(currentPos, hitPos, t);

            Collider2D[] hits = Physics2D.OverlapCircleAll(newPos, m_ColliderCheckRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.gameObject != gameObject && hit.CompareTag("Car"))
                {
                    collisionDetected = true;
                    transform.position = newPos;
                    break;
                }
            }

            if (collisionDetected)
            {
                break;
            }

            transform.position = newPos;
            yield return null;
        }

        if (!collisionDetected)
        {
            transform.position = hitPos;
        }

        elapsed = 0f;
        while (elapsed < durationPerPhase)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationPerPhase;
            transform.position = Vector3.Lerp(hitPos, startPos, t);
            yield return null;
        }
        transform.position = startPos;
        isCarMoving = false;
    }

    private Vector2Int? FindNearestAvailableSlot()
    {
        if (m_GridManager == null)
        {
            return null;
        }

        List<Vector2Int> slots = m_GridManager.Slots;
        if (slots == null || slots.Count == 0)
        {
            return null;
        }

        float minDistance = float.MaxValue;
        Vector2Int? nearestSlot = null;

        foreach (var slot in slots)
        {
            if (m_GridManager.IsCellEmpty(slot))
            {
                float distance = Vector2Int.Distance(m_CurrentPos, slot);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestSlot = slot;
                }
            }
        }

        return nearestSlot;
    }

    private void FadeCanon()
    {
        if (m_MainSprite != null && m_CurrentAlpha > 0)
        {
            m_CurrentAlpha -= m_FadeSpeed;
            m_MainSprite.color = new Color(1f, 1f, 1f, m_CurrentAlpha);
        }
    }

    private void DestroyCar()
    {
        if (m_GridManager != null) m_GridManager.UpdateGrid(m_CurrentPos, m_CurrentPos, null);
        Destroy(gameObject);
    }

    public void UpdatePosition(Vector2Int newPos, Vector3 newWorldPos)
    {
        m_CurrentPos = newPos;
        transform.position = newWorldPos;
    }
}