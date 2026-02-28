using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int m_Width = 7;
    [SerializeField] private int m_Height = 7;
    [SerializeField] private GameObject m_StandardCarPrefab;
    [SerializeField] private GameObject m_RocketCarPrefab;
    [SerializeField] private GameObject m_SlotPrefab;
    [SerializeField] private float m_CellSize = 50f;
    [SerializeField] private float m_GridOffsetY = -350f;
    [SerializeField] private float m_GridOffsetX = -175f;
    [SerializeField] private int m_NumberOfRocketCars = 3;
    private int m_InitialSlotCount = 3;

    [SerializeField] private float m_RocketSpeed = 5f;
    [SerializeField] private float m_ProjectileSpeed = 5f;

    private Car[,] m_Grid;
    private List<Vector2Int> m_Slots = new List<Vector2Int>();

    public int Width => m_Width;
    public int Height => m_Height;
    public List<Vector2Int> Slots => m_Slots;
    public int SlotCount => m_Slots.Count;

    public float RocketSpeed => m_RocketSpeed;
    public float ProjectileSpeed => m_ProjectileSpeed;

    void Start()
    {
        GenerateGrid();
        GenerateSlots();
    }

    private void GenerateGrid()
    {
        m_Grid = new Car[m_Width, m_Height];
        int totalCars = m_Width * m_Height;
        m_NumberOfRocketCars = Mathf.Clamp(m_NumberOfRocketCars, 0, totalCars);

        List<Vector2Int> positions = new List<Vector2Int>();
        for (int x = 0; x < m_Width; x++)
        {
            for (int y = 0; y < m_Height; y++)
            {
                positions.Add(new Vector2Int(x, y));
            }
        }
        positions.Shuffle();

        List<Vector2Int> rocketPositions = positions.GetRange(0, m_NumberOfRocketCars);
        HashSet<Vector2Int> rocketSet = new HashSet<Vector2Int>(rocketPositions);

        for (int x = 0; x < m_Width; x++)
        {
            for (int y = 0; y < m_Height; y++)
            {
                Vector2Int currentPos = new Vector2Int(x, y);
                Vector2 spawnPos = new Vector2(x * m_CellSize + m_GridOffsetX, y * m_CellSize + m_GridOffsetY);
                GameObject carPrefab = rocketSet.Contains(currentPos) ? m_RocketCarPrefab : m_StandardCarPrefab;

                GameObject carObj = Instantiate(carPrefab, spawnPos, Quaternion.identity, transform);
                Car car = carObj.GetComponent<Car>();
                Car.Direction dir = (Car.Direction)Random.Range(0, 4);

                car.Init(this, new Vector2Int(x, y), dir);
                m_Grid[x, y] = car;
            }
        }
    }

    private void GenerateSlots()
    {
        int count = Mathf.Max(1, m_InitialSlotCount);
        int y = m_Height + 1;

        for (int i = 0; i < count; i++)
        {
            int x = count > 1
                ? Mathf.RoundToInt(i * (m_Width - 1) / (float)(count - 1))
                : m_Width / 2;
            x = Mathf.Clamp(x, 0, m_Width - 1);

            Vector2Int slotPos = new Vector2Int(x, y);
            m_Slots.Add(slotPos);

            if (m_SlotPrefab != null)
            {
                Vector3 worldPos = GetWorldPosition(slotPos);
                GameObject slotObj = Instantiate(m_SlotPrefab, worldPos, Quaternion.identity, transform);
                slotObj.name = $"Slot_{x}_{y}";
            }
        }
    }

    public Vector3 GetWorldPosition(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x * m_CellSize + m_GridOffsetX, gridPos.y * m_CellSize + m_GridOffsetY, 0);
    }

    public bool IsInsideGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < m_Width && pos.y >= 0 && pos.y < m_Height;
    }

    public bool IsCellEmpty(Vector2Int pos)
    {
        if (IsInsideGrid(pos))
            return m_Grid[pos.x, pos.y] == null;

        foreach (var slot in m_Slots)
        {
            if (pos == slot)
            {
                foreach (Transform child in transform)
                {
                    Car car = child.GetComponent<Car>();
                    if (car != null && Vector3.Distance(child.position, GetWorldPosition(pos)) < 0.1f)
                    {
                        return false;
                    }
                }
                return true;
            }
        }
        return true;
    }

    public void UpdateGrid(Vector2Int oldPos, Vector2Int newPos, Car car)
    {
        if (IsInsideGrid(oldPos))
            m_Grid[oldPos.x, oldPos.y] = null;

        if (IsInsideGrid(newPos))
            m_Grid[newPos.x, newPos.y] = car;

        if (AreAllCarsFinished())
        {
            GameManager.Current.HandleWin();
        }
    }

    private bool IsSlot(Vector2Int pos)
    {
        return m_Slots != null && m_Slots.Contains(pos);
    }

    public Vector2Int? GetAvailableSlot()
    {
        foreach (var slot in m_Slots)
        {
            if (IsCellEmpty(slot)) return slot;
        }
        return null;
    }

    public void ReshuffleCars()
    {
        List<Vector2Int> occupiedPositions = new List<Vector2Int>();
        List<Car> cars = new List<Car>();
        for (int x = 0; x < m_Width; x++)
        {
            for (int y = 0; y < m_Height; y++)
            {
                if (m_Grid[x, y] != null)
                {
                    occupiedPositions.Add(new Vector2Int(x, y));
                    cars.Add(m_Grid[x, y]);
                }
            }
        }

        if (occupiedPositions.Count == 0) return;

        List<Vector2Int> newPositions = new List<Vector2Int>(occupiedPositions);
        newPositions.Shuffle();

        for (int i = 0; i < occupiedPositions.Count; i++)
        {
            Vector2Int oldPos = occupiedPositions[i];
            m_Grid[oldPos.x, oldPos.y] = null;
        }

        for (int i = 0; i < occupiedPositions.Count; i++)
        {
            Vector2Int newPos = newPositions[i];
            Car car = cars[i];
            Vector3 newWorldPos = GetWorldPosition(newPos);
            car.UpdatePosition(newPos, newWorldPos);
            m_Grid[newPos.x, newPos.y] = car;
        }
    }

    private bool AreAllCarsFinished()
    {
        for (int x = 0; x < m_Width; x++)
        {
            for (int y = 0; y < m_Height; y++)
            {
                if (m_Grid[x, y] != null)
                {
                    return false;
                }
            }
        }
        return true;
    }
}

// Extension method for shuffling
public static class ListExtensions
{
    public static void Shuffle<T>(this IList<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}