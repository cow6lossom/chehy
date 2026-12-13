using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameAudio : MonoBehaviour
{
    private const string Folder = "GameAudio/";
    private static GameAudio instance;
    private readonly Dictionary<string, AudioClip> effects = new();
    private AudioSource music;
    private AudioSource sounds;
    private AudioClip hit;
    private AudioClip parry;
    private float nextHitTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (instance != null)
            return;

        var root = new GameObject("Game Audio");
        DontDestroyOnLoad(root);
        instance = root.AddComponent<GameAudio>();
        instance.music = root.AddComponent<AudioSource>();
        instance.music.playOnAwake = false;
        instance.music.loop = true;
        instance.music.volume = 0.32f;
        instance.sounds = root.AddComponent<AudioSource>();
        instance.sounds.playOnAwake = false;
        SceneManager.sceneLoaded += instance.OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
            return;

        string track = scene.name switch
        {
            "TitleScene(0)" or "TutorialScene(1)" or "EndingScene(6)" => "MainThemeBGM",
            "RedbeanScene(2)" => "RedBeanBGM",
            "SnailBrideScene(3)" => "SnailBrideBGM",
            "BootsBossScene(4)" => "JangHongBGM",
            _ => null
        };

        nextHitTime = 0f;
        if (music.clip != null && music.clip.name == track)
            return;

        sounds.Stop();
        music.Stop();
        music.clip = track == null ? null : Resources.Load<AudioClip>(Folder + track);
        if (music.clip != null)
            music.Play();
    }

    public static void Play(string name, float volume = 0.55f)
    {
        if (instance == null)
            return;

        if (!instance.effects.TryGetValue(name, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>(Folder + name);
            instance.effects[name] = clip;
            if (clip == null)
                Debug.LogWarning($"게임 효과음 누락: {name}");
        }

        if (clip != null)
            instance.sounds.PlayOneShot(clip, volume);
    }

    public static void Impact(bool isParry = false)
    {
        if (instance == null)
            return;

        if (!isParry)
        {
            if (Time.unscaledTime < instance.nextHitTime)
                return;
            instance.nextHitTime = Time.unscaledTime + 0.07f;
        }

        string name = isParry ? "ParryingSuccess" : "EnemyHit";
        Play(name, isParry ? 0.7f : 0.42f);
        if (instance.effects[name] != null)
            return;

        // 원본 음원이 없을 때 chehy의 합성 타격음으로 대체한다.
        if (isParry)
            instance.parry ??= CreateImpactClip(true);
        else
            instance.hit ??= CreateImpactClip(false);
        instance.sounds.PlayOneShot(isParry ? instance.parry : instance.hit, isParry ? 0.42f : 0.35f);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (hit != null) Destroy(hit);
        if (parry != null) Destroy(parry);
        if (instance == this) instance = null;
    }

    private static AudioClip CreateImpactClip(bool parry)
    {
        const int rate = 22050;
        float duration = parry ? 0.22f : 0.11f;
        float[] samples = new float[Mathf.RoundToInt(rate * duration)];
        var noise = new System.Random(17);
        for (int i = 0; i < samples.Length; i++)
        {
            float time = (float)i / rate;
            float envelope = Mathf.Exp(-time * (parry ? 25f : 45f)) * Mathf.Clamp01(time * 750f);
            float transient = ((float)noise.NextDouble() * 2f - 1f) * (parry ? 0.11f : 0.38f);
            float tone = parry
                ? 0.46f * Mathf.Sin(2f * Mathf.PI * 950f * time) + 0.25f * Mathf.Sin(2f * Mathf.PI * 1570f * time)
                : 0.53f * Mathf.Sin(2f * Mathf.PI * (160f * time - 500f * time * time));
            samples[i] = (tone + transient) * envelope;
        }
        AudioClip clip = AudioClip.Create(parry ? "Parry Impact" : "Combat Hit", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
