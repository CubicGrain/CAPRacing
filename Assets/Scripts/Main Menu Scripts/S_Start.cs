using UnityEngine;
using UnityEngine.SceneManagement;

public class S_Start : MonoBehaviour
{
    public void OpenScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
}
