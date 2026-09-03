using UnityEngine;
using Photon.Pun;

public class PlayerBullet : MonoBehaviourPun
{
    [SerializeField] private float moveSpeed = 25f;
    [SerializeField] private float timeDestroy = 2f;
    [SerializeField] private int damage = 10;

    private PhotonView pv;
    private int shooterActorNumber = -1;
    private bool hasHit = false; // Prevent multiple hits

    void Start()
    {
        pv = GetComponent<PhotonView>();

        if (pv != null && pv.InstantiationData != null && pv.InstantiationData.Length > 0)
        {
            object obj = pv.InstantiationData[0];
            if (obj is int) shooterActorNumber = (int)obj;
            else
            {
                try { shooterActorNumber = (int)System.Convert.ChangeType(obj, typeof(int)); }
                catch { shooterActorNumber = -1; }
            }
        }

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Invoke(nameof(EnableCollider), 0.1f);
        Destroy(gameObject, timeDestroy);
    }

    void EnableCollider()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }

    public void SetShooterActor(int actorNumber)
    {
        shooterActorNumber = actorNumber;
    }

    void Update()
    {
        if (pv != null && !pv.IsMine) return;
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        if (pv != null && !pv.IsMine)
            return;

        if (collision.CompareTag("Player"))
        {
            var targetPv = collision.GetComponent<PhotonView>();
            int targetActor = -1;
            if (targetPv != null)
                targetActor = targetPv.OwnerActorNr;

            if (targetActor != -1 && targetActor == shooterActorNumber)
                return;

            hasHit = true;

            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            if (targetPv != null)
                targetPv.RPC("RPC_TakeDamage", RpcTarget.All, damage);
            else
            {
                var ph = collision.GetComponent<PlayerHealth>();
                if (ph != null) ph.ApplyDamage(damage);
            }

            if (pv != null && pv.IsMine)
                PhotonNetwork.Destroy(gameObject);
            else
                Destroy(gameObject);
        }
    }
}