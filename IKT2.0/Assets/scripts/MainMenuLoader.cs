using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLoader : MonoBehaviour
{
    public void GoToMainMenu()
    {
        // Ide idézõjelek közé pontosan a fõmenü jeleneted nevét írd!
        SceneManager.LoadScene("SampleScene");
    }
}