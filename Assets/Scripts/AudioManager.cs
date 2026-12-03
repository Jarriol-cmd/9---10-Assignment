using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


//list of sound clips - this corresponds to the public array 'audioclips' in the editor
public enum Sounds
{
    MenuMusic,
    BattleMusic
}


//list of audio channels
public enum AudioChannel
{
    Music,
    Sfx,
    MaxChannels,
}

public class AudioManager : MonoBehaviour
{
    //reference to this script
    public static AudioManager instance;

    private AudioSource[] channels;
    public AudioClip[] audioClips;



    //play a clip - parameters are: Audio clip number, volume 0.0->1.0f, loop:true/false, channel number
    public void PlayClip(Sounds clipNum, float volume, bool loop, AudioChannel channelNum)
    {
        AudioSource audioSource = channels[(int)channelNum];
        audioSource.clip = audioClips[(int)clipNum];
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.Play();
    }

    //stop the clip playing on the specified audio channel
    public void StopClip(AudioChannel channel)
    {
        channels[(int)channel].Stop();
    }


    private void Awake()
    {
        // store a reference to this script in the static variable so it can be referenced elsewhere{
        instance = this;

        //create a list of audiosource components for the sound channels
        channels = new AudioSource[(int)AudioChannel.MaxChannels];
        for (int i = 0; i < (int)AudioChannel.MaxChannels; i++)
        {
            channels[i] = gameObject.AddComponent<AudioSource>();
        }
    }


    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "Menu")
        {
            AudioManager.instance.PlayClip(Sounds.MenuMusic, 1.0f, true, AudioChannel.Music);
        }

        if (SceneManager.GetActiveScene().name == "Gameplay")
        {
            AudioManager.instance.PlayClip(Sounds.BattleMusic, 1.0f, true, AudioChannel.Music);
        }

    }

}

