using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void ReturnToMenu()
    {
        SceneManager.LoadSceneAsync("Menu");

        AudioManager.instance.StopClip(AudioChannel.Music);
    }

    public void ToGameplay()
    {
        SceneManager.LoadSceneAsync("Gameplay");

        AudioManager.instance.StopClip(AudioChannel.Music);
    }

    public void PauseGameplay()
    {
        Manager.freeze = true;
    }

    public void ResumeGameplay()
    {
        Manager.freeze=false;
    }
}
