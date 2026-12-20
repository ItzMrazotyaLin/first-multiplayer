using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private SFXSO audioClipsSO;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        DeliveryManager.Instance.OnDeliverySuccess += DeliveryManager_OnDeliverySuccess;
        DeliveryManager.Instance.OnDeliveryFailed += DeliveryManager_OnDeliveryFailed;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;
        Player.Instance.OnPickUpSomething += Player_OnPickUpSomething;
        BaseCounter.OnDroppedSomething += BaseCounter_OnDroppedSomething;
        MoneyManager.Instance.OnMoneyChanged += MoneyManager_OnMoneyChanged;
    }

    private void BaseCounter_OnDroppedSomething(object sender, EventArgs e)
    {
        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioClipsSO.objectDrop[UnityEngine.Random.Range(0, audioClipsSO.objectDrop.Length)], baseCounter.transform.position);
    }

    private void Player_OnPickUpSomething(object sender, EventArgs e)
    {
        Player player = Player.Instance;
        PlaySound(audioClipsSO.objectPickup[UnityEngine.Random.Range(0, audioClipsSO.objectPickup.Length)], player.transform.position);
    }

    private void PlaySound(AudioClip audioClip, Vector3 position, float vol = 1)
    {
        AudioSource.PlayClipAtPoint(audioClip, position, vol);
    }

    private void TrashCounter_OnAnyObjectTrashed(object sender, EventArgs e)
    {
        TrashCounter trashCounter = sender as TrashCounter;
        PlaySound(audioClipsSO.trash[UnityEngine.Random.Range(0, audioClipsSO.trash.Length)], trashCounter.transform.position);
    }

    private void CuttingCounter_OnAnyCut(object sender, EventArgs e)
    {
        CuttingCounter cuttingCounter = sender as CuttingCounter;
        PlaySound(audioClipsSO.chop[UnityEngine.Random.Range(0, audioClipsSO.chop.Length)], cuttingCounter.transform.position);
    }

    private void DeliveryManager_OnDeliverySuccess(object sender, EventArgs e)
    {
        DeliveryManager deliveryManager = DeliveryManager.Instance;
        PlaySound(audioClipsSO.deliverySuccess[UnityEngine.Random.Range(0, audioClipsSO.deliverySuccess.Length)], deliveryManager.transform.position);
    }

    private void DeliveryManager_OnDeliveryFailed(object sender, EventArgs e)
    {
        DeliveryManager deliveryManager = DeliveryManager.Instance;
        PlaySound(audioClipsSO.deliveryFailed[UnityEngine.Random.Range(0, audioClipsSO.deliveryFailed.Length)], deliveryManager.transform.position);
    }

    public void MoneyManager_OnMoneyChanged(object sender, EventArgs e)
    {
        MoneyManager moneyManager = MoneyManager.Instance;
        PlaySound(audioClipsSO.spendMoney[UnityEngine.Random.Range(0, audioClipsSO.spendMoney.Length)], moneyManager.transform.position);
    }

    public void PlayFootstepsSound(Vector3 player, float volume)
    {
        PlaySound(audioClipsSO.footsteps[UnityEngine.Random.Range(0, audioClipsSO.footsteps.Length)], player, volume);
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnDeliverySuccess -= DeliveryManager_OnDeliverySuccess;
            DeliveryManager.Instance.OnDeliveryFailed -= DeliveryManager_OnDeliveryFailed;
        }
        CuttingCounter.OnAnyCut -= CuttingCounter_OnAnyCut;
        TrashCounter.OnAnyObjectTrashed -= TrashCounter_OnAnyObjectTrashed;
        BaseCounter.OnDroppedSomething -= BaseCounter_OnDroppedSomething;
        if (Player.Instance != null)
        {
            Player.Instance.OnPickUpSomething -= Player_OnPickUpSomething;
        }
        if (MoneyManager.Instance != null)
        {
            MoneyManager.Instance.OnMoneyChanged -= MoneyManager_OnMoneyChanged;
        }
    }
}
