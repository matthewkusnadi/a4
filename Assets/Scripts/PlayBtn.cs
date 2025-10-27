using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayBTn : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1); // Loads scene at index 1 (Level1)
    }
}
