using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class InGameUI : MonoBehaviour
{
    [SerializeField, Space]
    private GameplayData m_GameplayData;
    [SerializeField, Space]
    private Contents m_Contents;

    public Button m_BtnAddSlot;
    private GridManager m_GridManager;

    [SerializeField]
    private Text Text_LevelNum;

    [SerializeField]
    public Image m_EmptySlotsMessage;

    [SerializeField, Space]
    public RectTransform MainCanvas;

    public static InGameUI Current;

    [HideInInspector]
    public int m_SelectedItem = -1;

    void Awake()
    {
        Current = this;
    }

    void Start()
    {
        m_GridManager = FindObjectOfType<GridManager>();
        UpdateAddSlotButton();
        m_EmptySlotsMessage.gameObject.SetActive(false);
    }

    void Update()
    {
        Text_LevelNum.text = "Level " + (m_GameplayData.LevelNumber + 1).ToString();
    }

    public void BtnExit()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void BtnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BtnShuffle()
    {
        GridManager gridManager = FindObjectOfType<GridManager>();
        if (gridManager != null)
        {
            gridManager.ReshuffleCars();
        }
        else
        {
            Debug.LogError("GridManager not found!");
        }
    }

    public void BtnAddSlot()
    {
        if (m_GridManager.CanAddSlot)
        {
            m_GridManager.AddSlot();
            UpdateAddSlotButton();
        }
    }

    private void UpdateAddSlotButton()
    {
        m_BtnAddSlot.gameObject.SetActive(m_GridManager.CanAddSlot);
    }

    public IEnumerator ShowEmptySlotsMessage()
    {
        m_EmptySlotsMessage.gameObject.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        m_EmptySlotsMessage.gameObject.SetActive(false);
    }
}
