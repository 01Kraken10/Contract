using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
    public Animator Transition;
    public string LoadingSceneName;
    public bool IsLoading;
    public static SceneLoader Instance;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    public void GoToScene(string name)
    {
        if (IsLoading) return;
        IsLoading = true;
        Transition.SetTrigger("Start");
        LoadingSceneName = name;
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Transition.SetTrigger("Finish");
        IsLoading = false;
    }
    public void SceneLoad()
    {
        SceneManager.LoadScene(LoadingSceneName);
    }
}
