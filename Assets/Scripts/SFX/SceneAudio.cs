using UnityEngine;

public class SceneAudio : MonoBehaviour
{
    [SerializeField] private MusicTrack musicTrack;
    [SerializeField] private bool playDungeonAmbience;

    private void Start()
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.PlayMusic(musicTrack);
        AudioManager.Instance.SetDungeonAmbience(playDungeonAmbience);
    }
}