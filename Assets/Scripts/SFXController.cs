using System.Collections.Generic;
using UnityEngine;

public enum SFX
{
    baseExplosion,
    boringExplosion,
    deathExplosion,
    fatExplosion,
    quickExplosion,
    rapidExplosion,
    powerUp,
    hurt,
    placeBomb,
    throwBomb,
    victory,
    failure
}

public class SFXController : MonoBehaviour
{
    [SerializeField] private Dictionary<SFX, List<AudioClip>> sounds = new();

    public AudioClip GetAudioClip(SFX id)
    {
        List<AudioClip> sfxList = sounds[id];

        return sfxList[Random.Range(0, sfxList.Count)];
    }
}
