using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class PlayerHealth : MonoBehaviourPun
{
    [SerializeField] private int maxHp = 100;
    [SerializeField] private Image hpFill;
    public int currentHp;

    void Awake()
    {
        currentHp = maxHp;
        UpdateHpUI(currentHp);
    }

    // Hàm công khai để PlayerSetup gắn hpFill riêng
    public void SetHpFill(Image fillImage)
    {
        hpFill = fillImage;
        UpdateHpUI(currentHp);
    }

    [PunRPC]
    public void RPC_TakeDamage(int dmg)
    {
        if (photonView != null && !photonView.IsMine)
            return;

        ApplyDamage(dmg);
        photonView.RPC(nameof(RPC_SyncHealth), RpcTarget.All, currentHp);
    }

    [PunRPC]
    public void RPC_SyncHealth(int hp)
    {
        currentHp = hp;
        UpdateHpUI(currentHp);
    }

    public void ApplyDamage(int dmg)
    {
        if (photonView != null && !photonView.IsMine)
            return;

        currentHp -= dmg;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
        if (currentHp <= 0)
            Die();
    }

    private void UpdateHpUI(int hp)
    {
        if (hpFill == null)
            return;

        float fillRatio = Mathf.Clamp01((float)hp / maxHp);
        hpFill.fillAmount = fillRatio;
    }

    private void Die()
    {
        if (photonView != null && photonView.IsMine)
            PhotonNetwork.Destroy(gameObject);
        else
            Destroy(gameObject);
    }
}