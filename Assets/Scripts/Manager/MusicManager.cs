using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MusicManager : BaseManager<MusicManager>
{
    private const string BkVolumeKey = "BkMusicVolume";
    private const string SoundVolumeKey = "SoundVolume";

    public const string BgmMenu = "strange";
    public const string BgmGame = "bgm";
    public const string SfxPlayerAttack = "PlayerAttack";
    public const string SfxBeingHurt = "beinghurt";
    public const string SfxJump = "jump";

    private AudioSource bkMusic;
    private float bkMusicVolume = 1f;
    private float soundVolume = 1f;
    private string currentBkMusicName;
    private readonly List<AudioSource> soundList = new List<AudioSource>();
    private GameObject soundObj;

    public MusicManager()
    {
        LoadSettings();
        MonoMgr.GetInstance().AddUpdateListener(Update);
    }

    private void LoadSettings()
    {
        bkMusicVolume = PlayerPrefs.GetFloat(BkVolumeKey, 0.5f);
        soundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, 1f);
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(BkVolumeKey, bkMusicVolume);
        PlayerPrefs.SetFloat(SoundVolumeKey, soundVolume);
        PlayerPrefs.Save();
    }

    public float GetBkMusicVolume() => bkMusicVolume;
    public float GetSoundVolume() => soundVolume;

    private void Update()
    {
        for (int i = soundList.Count - 1; i >= 0; i--)
        {
            if (soundList[i] == null || !soundList[i].isPlaying)
            {
                if (soundList[i] != null)
                {
                    Object.Destroy(soundList[i]);
                }
                soundList.RemoveAt(i);
            }
        }
    }

    public void PlayMenuBgm()
    {
        PlayBkMusic(BgmMenu);
    }

    public void PlayGameBgm()
    {
        PlayBkMusic(BgmGame);
    }

    public void PlayBkMusic(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        if (currentBkMusicName == name && bkMusic != null && bkMusic.isPlaying)
        {
            bkMusic.volume = bkMusicVolume;
            return;
        }

        currentBkMusicName = name;

        if (bkMusic == null)
        {
            bkMusic = new GameObject("BkMusic").AddComponent<AudioSource>();
            bkMusic.loop = true;
            Object.DontDestroyOnLoad(bkMusic.gameObject);
        }

        ResManager.GetInstance().LoadAsync<AudioClip>("Music/Bk/" + name, clip =>
        {
            if (clip == null || bkMusic == null) return;

            bkMusic.clip = clip;
            bkMusic.volume = bkMusicVolume;
            bkMusic.Play();
        });
    }

    public void StopBkMusic()
    {
        currentBkMusicName = null;
        if (bkMusic != null)
        {
            bkMusic.Stop();
        }
    }

    public void PauseBkMusic()
    {
        if (bkMusic != null)
        {
            bkMusic.Pause();
        }
    }

    public void ChangeBkMusicVolume(float volume)
    {
        bkMusicVolume = Mathf.Clamp01(volume);
        if (bkMusic != null)
        {
            bkMusic.volume = bkMusicVolume;
        }
        SaveSettings();
    }

    public void PlaySound(string name, bool isLoop = false, UnityAction<AudioSource> callback = null)
    {
        if (string.IsNullOrEmpty(name)) return;

        if (soundObj == null)
        {
            soundObj = new GameObject("Sound");
            Object.DontDestroyOnLoad(soundObj);
        }

        ResManager.GetInstance().LoadAsync<AudioClip>("Music/Sound/" + name, clip =>
        {
            if (clip == null || soundObj == null) return;

            AudioSource audioSource = soundObj.AddComponent<AudioSource>();
            audioSource.loop = isLoop;
            audioSource.clip = clip;
            audioSource.volume = soundVolume;
            audioSource.Play();
            soundList.Add(audioSource);
            callback?.Invoke(audioSource);
        });
    }

    public void ChangeSoundVolume(float volume)
    {
        soundVolume = Mathf.Clamp01(volume);
        for (int i = 0; i < soundList.Count; i++)
        {
            if (soundList[i] != null)
            {
                soundList[i].volume = soundVolume;
            }
        }
        SaveSettings();
    }

    public void StopSound(AudioSource audioSource)
    {
        if (audioSource == null || !soundList.Contains(audioSource)) return;

        soundList.Remove(audioSource);
        audioSource.Stop();
        Object.Destroy(audioSource);
    }
}
