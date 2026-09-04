using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;

public class PlayerSetup : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject gunObject;
    [SerializeField] private PlayerHealth playerHealth;

    // Thêm biến để kéo UI Text hiển thị tên vào (Gắn trên đầu player)
    [SerializeField] private Text nicknameText;

    public string nickname;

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

        // Lấy NickName từ Photon Network dựa vào người sở hữu (Owner) của PhotonView này
        if (pv != null && pv.Owner != null)
        {
            nickname = pv.Owner.NickName;
        }

        // Hiển thị tên lên UI
        if (nicknameText != null)
        {
            // Nếu tên trống, có thể gán tạm một tên mặc định
            nicknameText.text = string.IsNullOrEmpty(nickname) ? "Player " + pv.OwnerActorNr : nickname;
        }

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

            // (Tùy chọn) Có thể đổi màu tên của chính mình để dễ phân biệt
            if (nicknameText != null) nicknameText.color = Color.green;
        }
        else
        {
            if (gunObject != null) gunObject.SetActive(true);
            if (playerHealth != null) playerHealth.enabled = false;

            // (Tùy chọn) Màu tên của người chơi khác
            if (nicknameText != null) nicknameText.color = Color.red;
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

    public void SetNickName(string _name)
    {
        nickname = _name;
        if (nicknameText != null)
        {
            nicknameText.text = nickname;
        }
    }
}