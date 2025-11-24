using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetScene : MonoBehaviour
{
    public void Resetear()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
