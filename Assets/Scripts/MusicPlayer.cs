using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Plays background music for a scene.
//One track = loops forever. More than one = plays them in random order, back to back.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private List<AudioClip> tracks = new List<AudioClip>();
    [Range(0f, 1f)] [SerializeField] private float volume = 0.5f;

    [Header("Death")]
    //Turn on in the Game scene so the music fades out when the player dies
    [SerializeField] private bool stopOnPlayerDeath = false;
    [SerializeField] private float fadeOutTime = 1.5f;

    private AudioSource source;
    private PlayerController player;
    private int lastIndex = -1;
    private bool stopped;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = volume;
    }

    private void Start()
    {
        if (stopOnPlayerDeath)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.GetComponent<PlayerController>();
            if (player != null) player.OnDeath += HandleDeath;
        }

        //Only one song, so just loop it
        source.loop = tracks.Count == 1;
        PlayNext();
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        //When a song ends, start another one
        if (!stopped && !source.loop && !source.isPlaying)
            PlayNext();
    }

    private void PlayNext()
    {
        if (tracks.Count == 0) return;

        //Pick a random song, but not the same one twice in a row
        int index = Random.Range(0, tracks.Count);
        if (tracks.Count > 1 && index == lastIndex)
            index = (index + 1) % tracks.Count;

        lastIndex = index;
        source.clip = tracks[index];
        source.Play();
    }

    private void HandleDeath()
    {
        stopped = true;
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startVolume = source.volume;
        float t = 0f;

        //Realtime so it still fades if the game gets paused
        while (t < fadeOutTime)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, t / fadeOutTime);
            yield return null;
        }

        source.Stop();
    }
}
