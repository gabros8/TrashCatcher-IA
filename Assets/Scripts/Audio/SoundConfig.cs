using UnityEngine;

[CreateAssetMenu(fileName = "SoundConfig", menuName = "Game/Sound Config")]
public class SoundConfig : ScriptableObject
{
    public AudioClip boatEngine;
    public AudioClip splash;
    public AudioClip collect;
    public AudioClip deposit;
    public AudioClip victory;
    public AudioClip defeat;
}