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
    private List<GameObject> m_SlotObjects = new List<GameObject>();
    private const int MAX_SLOTS = 5;

    public int Width => m_Width;
    public int Height => m_Height;
    public List<Vector2Int> Slots => m_Slots;
    public int SlotCount => m_Slots.Count;
    public bool CanAddSlot => m_Slots.Count < MAX_SLOTS;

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
        m_InitialSlotCount = Mathf.Clamp(m_InitialSlotCount, 0, MAX_SLOTS);
        for (int i = 0; i < m_InitialSlotCount; i++)
        {
            int x = Mathf.FloorToInt(i * (m_Width - 1) / (float)(m_InitialSlotCount - 1));
            int y = m_Height + 1;

            Vector2Int slotPos = new Vector2Int(x, y);
            m_Slots.Add(slotPos);

            if (m_SlotPrefab != null)
            {
                Vector3 worldPos = GetWorldPosition(slotPos);
                GameObject slotObj = Instantiate(m_SlotPrefab, worldPos, Quaternion.identity, transform);
                slotObj.name = $"Slot_{x}_{y}";
                m_SlotObjects.Add(slotObj);
            }
        }
        RedistributeSlots();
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

    public void AddSlot()
    {
        if (m_Slots.Count >= MAX_SLOTS)
        {
            return;
        }

        int previousCount = m_Slots.Count;
        int newSlotIndex = m_Slots.Count;
        m_Slots.Add(new Vector2Int(0, m_Height + 1));

        RedistributeSlots();

        if (m_Slots.Count - previousCount > 1)
        {
            while (m_Slots.Count > previousCount + 1)
            {
                m_Slots.RemoveAt(m_Slots.Count - 1);
            }
            RedistributeSlots();
        }
        else if (m_SlotObjects.Count > m_Slots.Count)
        {
            while (m_SlotObjects.Count > m_Slots.Count)
            {
                GameObject extra = m_SlotObjects[m_SlotObjects.Count - 1];
                m_SlotObjects.RemoveAt(m_SlotObjects.Count - 1);
                Destroy(extra);
            }
        }
    }

    private void RedistributeSlots()
    {
        int currentSlots = m_Slots.Count;
        m_Slots.Clear();
        HashSet<int> usedX = new HashSet<int>();

        float totalWidth = 600f;
        float slotSpacing = totalWidth / Mathf.Max(1, currentSlots - 1);
        float slotSize = m_CellSize;

        for (int i = 0; i < currentSlots; i++)
        {
            float xPixel = i * slotSpacing - (totalWidth - m_CellSize * m_Width) / 2;
            int xGrid = Mathf.RoundToInt(xPixel / m_CellSize);
            xGrid = Mathf.Clamp(xGrid, 0, m_Width - 1);

            int originalX = xGrid;
            int attempts = 0;
            while (usedX.Contains(xGrid) && attempts < m_Width)
            {
                xGrid = (originalX + attempts + 1) % m_Width;
                attempts++;
            }

            if (attempts >= m_Width)
            {
                xGrid = (xGrid + 1) % m_Width;
            }

            usedX.Add(xGrid);
            int y = m_Height + 1;
            Vector2Int slotPos = new Vector2Int(xGrid, y);
            m_Slots.Add(slotPos);

            if (i < m_SlotObjects.Count)
            {
                Vector3 worldPos = GetWorldPosition(slotPos);
                m_SlotObjects[i].transform.position = worldPos;
                m_SlotObjects[i].name = $"Slot_{xGrid}_{y}";
            }
            else if (i == m_SlotObjects.Count && m_SlotPrefab != null)
            {
                Vector3 worldPos = GetWorldPosition(slotPos);
                GameObject slotObj = Instantiate(m_SlotPrefab, worldPos, Quaternion.identity, transform);
                slotObj.name = $"Slot_{xGrid}_{y}";
                m_SlotObjects.Add(slotObj);
            }
        }

        while (m_SlotObjects.Count > m_Slots.Count)
        {
            GameObject extra = m_SlotObjects[m_SlotObjects.Count - 1];
            m_SlotObjects.RemoveAt(m_SlotObjects.Count - 1);
            Destroy(extra);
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