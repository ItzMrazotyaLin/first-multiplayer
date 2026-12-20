using UnityEngine;

[CreateAssetMenu(fileName = "Sfx SO")]
public class SFXSO : ScriptableObject
{
    public AudioClip[] chop;
    public AudioClip[] deliverySuccess;
    public AudioClip[] deliveryFailed;
    public AudioClip[] footsteps;
    public AudioClip[] objectDrop;
    public AudioClip sizzle;
    public AudioClip[] objectPickup;
    public AudioClip[] trash;
    public AudioClip[] warning;
    public AudioClip[] spendMoney;
}
