using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomCatMeow : MonoBehaviour
{
    [Header("Clips")]
    public List<AudioClip> meowClips = new List<AudioClip>();

    [Header("Random volume / pitch")]
    [Range(0f, 1f)] public float volumeMin = 0.8f;
    [Range(0f, 1f)] public float volumeMax = 1.0f;
    public float pitchMin = 0.95f;
    public float pitchMax = 1.05f;

    [Header("Auto meow (optional)")]
    public bool autoMeow = false;
    public float intervalMin = 2f;
    public float intervalMax = 6f;

    private AudioSource _audioSource;
    private int _lastIndex = -1;
    private Coroutine _autoRoutine;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        //if (autoMeow) StartAuto();
    }

    void OnDisable()
    {
        StopAuto();
    }

    public void Meo()
    {
        PlayRandomMeow();
    }
    public void PlayRandomMeow()
    {
        if (meowClips == null || meowClips.Count == 0) return;

        int idx = Random.Range(0, meowClips.Count);

        // Tránh lặp lại clip y hệt lần trước (nếu có hơn 1 clip)
        if (meowClips.Count > 1 && idx == _lastIndex)
            idx = (idx + 1) % meowClips.Count;

        _lastIndex = idx;

        _audioSource.volume = Random.Range(volumeMin, volumeMax);
        _audioSource.pitch = Random.Range(pitchMin, pitchMax);

        _audioSource.PlayOneShot(meowClips[idx]);
    }

    public void StartAuto()
    {
        autoMeow = true;
        if (_autoRoutine != null) StopCoroutine(_autoRoutine);
        _autoRoutine = StartCoroutine(AutoMeowLoop());
    }

    public void StopAuto()
    {
        autoMeow = false;
        if (_autoRoutine != null)
        {
            StopCoroutine(_autoRoutine);
            _autoRoutine = null;
        }
    }

    private IEnumerator AutoMeowLoop()
    {
        while (autoMeow)
        {
            float wait = Random.Range(intervalMin, intervalMax);
            yield return new WaitForSeconds(wait);
            PlayRandomMeow();
        }
    }
}
