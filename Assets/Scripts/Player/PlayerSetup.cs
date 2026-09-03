using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;

public class PlayerSetup : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject gunObject;
    [SerializeField] private PlayerHealth playerHealth;

    private PhotonView pv;

    void Awake()
    {
        pv = GetComponent<PhotonView>();

        if (movement != null) movement.enabled = false;
        if (playerCamera != null) playerCamera.SetActive(false);
        if (gunObject != null) gunObject.SetActive(false);
        if (playerHealth != null) playerHealth.enabled = false;
    }

    void Start()
    {
        bool isLocal = pv == null ? true : pv.IsMine;

        SetupPlayerHealth();

        if (isLocal)
        {
            if (movement != null) movement.enabled = true;
            if (playerCamera != null) playerCamera.SetActive(true);
            if (gunObject != null) gunObject.SetActive(true);
            if (playerHealth != null) playerHealth.enabled = true;

            var cam = Camera.main;
            if (cam != null)
            {
                var cf = cam.GetComponent<CameraFollow>();
                if (cf != null) cf.target = transform;
            }
        }
        else
        {
            if (gunObject != null) gunObject.SetActive(true);
            if (playerHealth != null) playerHealth.enabled = false;
        }
    }

    private void SetupPlayerHealth()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth == null) return;

        Image hpFill = null;

        Transform hpBarTransform = transform.Find("HPBar");
        if (hpBarTransform != null)
        {
            Transform hpTransform = hpBarTransform.Find("HP");
            if (hpTransform != null)
            {
                hpFill = hpTransform.GetComponent<Image>();
            }
        }

        if (hpFill == null)
        {
            Image[] allImages = GetComponentsInChildren<Image>();
            foreach (Image img in allImages)
            {
                if (img.name == "HP" && img.transform.parent != null && img.transform.parent.name == "HPBar")
                {
                    hpFill = img;
                    break;
                }
            }
        }

        if (hpFill == null)
        {
            Image[] allImages = GetComponentsInChildren<Image>();
            foreach (Image img in allImages)
            {
                if (!img.name.Contains("Border") && img.type == Image.Type.Filled)
                {
                    hpFill = img;
                    break;
                }
            }
        }

        if (hpFill == null)
        {
            Debug.LogError($"[PlayerSetup] {gameObject.name} - Could not find HP Image!");
        }
        else
        {
            playerHealth.SetHpFill(hpFill);
        }
    }
}