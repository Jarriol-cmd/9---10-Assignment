using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void ReturnToMenu()
    {
        SceneManager.LoadSceneAsync("Menu");

        AudioManager.instance.StopClip(AudioChannel.Music);

        PlayerScript.score = 0;
    }

    public void ToGameplay()
    {
        SceneManager.LoadSceneAsync("Gameplay");

        Manager.freeze = false;

        EnemyScript.baseDifficulty = 1;
        PlayerScript.score = 0;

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
