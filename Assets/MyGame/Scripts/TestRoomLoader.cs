using UnityEngine;

public class TestRoomLoader : MonoBehaviour
{
    public string LoadedSceneName;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SceneLoader.Instance.GoToScene(LoadedSceneName);
        }
    }
}
