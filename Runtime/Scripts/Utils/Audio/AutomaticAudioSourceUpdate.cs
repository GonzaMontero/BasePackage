using UnityEngine;


namespace Template.Utils.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AutomaticAudioSourceUpdate : MonoBehaviour
    {
        private AudioSource audioSource;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();

            CommandManager.Get().OnSettingsChanged.AddListener(
                () => Debug.Log("lmao")
            );
        }

        private void OnDestroy()
        {
            CommandManager.Get().OnSettingsChanged.RemoveListener(
                () =>  Debug.Log("lmao")
            );
        }
    }
}