using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuUICtrl : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameplayData gameplayData;
    [SerializeField] private string gameplaySceneName ;

    [Header("UI Setting")]
    [SerializeField] private Transform showHide;
    [SerializeField] private bool isShow = false;
    
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button[] levelButtons;

    private void Start()
    {
        if(showHide != null) showHide.gameObject.SetActive(isShow);
        exitButton?.onClick.AddListener(OnExit);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            levelButtons[i]?.onClick.AddListener(() => LoadLevel(level));
        }

    }

    public virtual void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public virtual void OnClickPlay()
    {
       SceneManager.LoadScene("SelectLevel"); 
    }  

    public virtual void OnClickSettings()
    {
       if(isShow) Hide(); else Show();
    }  

    public virtual void Show(){
        isShow = true;
        if(showHide != null) showHide.gameObject.SetActive(isShow); 
    }
    public virtual void Hide(){
        isShow = false;
        if(showHide != null) showHide.gameObject.SetActive(isShow); 
    }
    public virtual void LoadLevel(int level)
    {
        if (gameplayData != null)
            gameplayData.LevelNumber = level;

        SceneManager.LoadScene(gameplaySceneName);
        Debug.Log("Load level: " + level);
    }
}
