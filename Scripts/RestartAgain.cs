using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartAgain : MonoBehaviour
{
    public void Restart()
    {
        SceneManager.LoadScene("Start&button");
    }
}
