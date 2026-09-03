using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    private float rotateOffset = 180f;
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs; // assign prefab here for editor convenience
    [SerializeField] private float shotDelay = 0.15f;
    private float nextShot;
    [SerializeField] private int maxAmmo = 24;
    public int currentAmmo;
    private PhotonView pv;

    void Start()
    {
        currentAmmo = maxAmmo;
        pv = GetComponentInParent<PhotonView>();

        if (firePos == null)
        {
            firePos = transform.Find("FirePos");
            if (firePos == null)
            {
                Debug.LogError("[Gun] FirePos not found! Make sure there's a child object named 'FirePos'");
            }
        }
    }

    void Update()
    {
        if (pv != null && !pv.IsMine) return;
        RotateGun();
        Shot();
        Reload();
    }

    void RotateGun()
    {
        if (Camera.main == null) return;

        Vector3 mousePos;
        if (Mouse.current != null)
        {
            mousePos = Mouse.current.position.ReadValue();
        }
        else
        {
            mousePos = Input.mousePosition;
        }

        if (mousePos.x < 0 || mousePos.x > Screen.width || mousePos.y < 0 || mousePos.y > Screen.height)
        {
            return;
        }

        Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(mousePos);
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);

        if (angle < -90 || angle > 90)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }

    void Shot()
    {
        bool pressed = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                       (Mouse.current == null && Input.GetMouseButtonDown(0));
        if (!pressed) return;

        if (currentAmmo <= 0 || Time.time <= nextShot) return;

        if (firePos == null)
        {
            Debug.LogError("[Gun] FirePos is null, cannot shoot");
            return;
        }

        nextShot = Time.time + shotDelay;
        currentAmmo--;

        if (bulletPrefabs == null)
        {
            Debug.LogError("Gun.Shot: bulletPrefabs not assigned");
            return;
        }

        GameObject res = Resources.Load<GameObject>(bulletPrefabs.name);
        int shooterActor = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.ActorNumber : -1;

        if (res != null)
        {
            PhotonNetwork.Instantiate(bulletPrefabs.name, firePos.position, firePos.rotation, 0, new object[] { shooterActor });
        }
        else
        {
            Debug.LogWarning($"Gun.Shot: '{bulletPrefabs.name}' not found in Resources");
            GameObject b = Instantiate(bulletPrefabs, firePos.position, firePos.rotation);
            var pb = b.GetComponent<PlayerBullet>();
            if (pb != null) pb.SetShooterActor(shooterActor);
        }
    }

    void Reload()
    {
        if ((Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame) || Input.GetKeyDown(KeyCode.R))
        {
            if (currentAmmo < maxAmmo) currentAmmo = maxAmmo;
        }
    }
}