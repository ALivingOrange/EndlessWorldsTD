/***************************************************************
*file: MusicPlayer.cs
*author: Ethan Buff
*class: CS 4700 – Game Development
*assignment: Final Program
*date last modified: 12/04/2026
*
*purpose: Plays music. calm <-> intense crossfades, boss music
*         plays after an alarm sound effect.
*
****************************************************************/
using System.Collections;
using UnityEngine;

public enum MusicMood { None, Calm, Intense, Boss }

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private float volume = 1f;
    [SerializeField] private float fadeTime = 1.25f;
    [SerializeField] private float alarmFadeTime = 0.3f; // music fade-out before boss alarm

    private AudioClip calm, intense, boss, alarm;

    // two sources so one fades in while the other fades out
    private readonly AudioSource[] music = new AudioSource[2];
    private readonly float[] target = new float[2];
    private float rate; // volume per second
    private int cur;

    private AudioSource sfx;
    private Coroutine alarmRoutine;

    public MusicMood Mood { get; private set; } = MusicMood.None;

    // function: Awake
    // purpose: Creates audio sources and loads clips from Resources
    void Awake()
    {
        for (int i = 0; i < music.Length; i++)
        {
            music[i] = gameObject.AddComponent<AudioSource>();
            music[i].loop = true;
            music[i].playOnAwake = false;
            music[i].volume = 0f;
        }
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        calm = Resources.Load<AudioClip>("Music/heartfollowed");
        intense = Resources.Load<AudioClip>("Music/heartpursued");
        boss = Resources.Load<AudioClip>("Music/heartattacked");
        alarm = Resources.Load<AudioClip>("SFX/BossAlarm"); // TODO: put in boss alarm spimd
    }

    // function: Update
    // purpose: Moves volumes toward targets
    void Update()
    {
        float step = rate * Time.unscaledDeltaTime; // unscaled so music unaffected by pause
        for (int i = 0; i < music.Length; i++)
        {
            AudioSource s = music[i];
            s.volume = Mathf.MoveTowards(s.volume, target[i], step);
            if (target[i] == 0f && s.volume == 0f && s.isPlaying) s.Stop();
        }
    }

    // function: SetMood
    // purpose: Crossfades to the mood's track (if mood is different)
    public void SetMood(MusicMood mood)
    {
        if (mood == Mood) return;
        if (mood == MusicMood.None) { Stop(); return; }

        CancelAlarm();
        Mood = mood;
        Crossfade(ClipFor(mood), fadeTime);
    }

    // function: PlayBossAlarm
    // purpose: Quick fade out, alarm, then boss music at full volume
    public void PlayBossAlarm()
    {
        CancelAlarm();
        Mood = MusicMood.Boss;

        if (alarm == null) { Crossfade(boss, fadeTime); return; }

        target[0] = target[1] = 0f;
        rate = volume / alarmFadeTime;
        sfx.clip = alarm;
        sfx.Play();
        alarmRoutine = StartCoroutine(BossAfterAlarm());
    }

    // function: Stop
    // purpose: Hard cut of all music and the alarm
    public void Stop()
    {
        CancelAlarm();
        Mood = MusicMood.None;
        for (int i = 0; i < music.Length; i++)
        {
            music[i].Stop();
            music[i].volume = 0f;
            target[i] = 0f;
        }
    }

    // function: BossAfterAlarm
    // purpose: Starts boss music after the alarm is done
    private IEnumerator BossAfterAlarm()
    {
        yield return new WaitForSecondsRealtime(alarm.length);
        alarmRoutine = null;
        Crossfade(boss, 0f);
    }

    // function: CancelAlarm
    // purpose: Stops a pending alarm sequence and its sound
    private void CancelAlarm()
    {
        if (alarmRoutine != null) StopCoroutine(alarmRoutine);
        alarmRoutine = null;
        sfx.Stop();
    }

    // function: Crossfade
    // purpose: Starts clip on the idle source and fades it in over time (0 = instant)
    private void Crossfade(AudioClip clip, float time)
    {
        cur = 1 - cur;
        int old = 1 - cur;
        AudioSource s = music[cur];
        s.clip = clip;
        s.volume = 0f;
        if (clip != null) s.Play();

        target[cur] = volume;
        target[old] = 0f;
        rate = volume / Mathf.Max(time, 0.0001f);
    }

    // function: ClipFor
    // purpose: Maps a mood to its track
    private AudioClip ClipFor(MusicMood mood)
    {
        switch (mood)
        {
            case MusicMood.Calm: return calm;
            case MusicMood.Intense: return intense;
            case MusicMood.Boss: return boss;
            default: return null;
        }
    }
}
