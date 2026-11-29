using UnityEngine;

/// <summary>Joue une musique ou un son sur l'AudioSource d'un objet (créée si elle manque).</summary>
public static class SoundPlayer
{
    public static void Play(GameObject owner, AudioClip clip, float volume, bool loop)
    {
        if (clip == null) return;

        AudioSource source = owner.GetComponent<AudioSource>();
        if (source == null)
            source = owner.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.loop = loop;
        source.playOnAwake = false;
        source.Play();
    }

    /// <summary>Arrête tous les sons de la scène (ex. la musique du niveau avant la victoire).</summary>
    public static void StopAll()
    {
        foreach (AudioSource source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            source.Stop();
    }
}
