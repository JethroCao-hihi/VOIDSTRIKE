using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public string playerPrefabName = "Player";
    public Transform spawnPoint;

    private string nickname = "";

    [SerializeField] private GameObject connectingUI;
    [SerializeField] private GameObject nameScreenUI;

    void Awake()
    {
        var existing = GameObject.FindGameObjectsWithTag("Player");
        foreach (var e in existing)
        {
            var pv = e.GetComponent<PhotonView>();
            if (pv == null || pv.ViewID == 0)
                Destroy(e);
        }
    }

    void Start()
    {
        // 1. Mới mở game: Bật UI nhập tên, tắt UI Connecting. Chưa kết nối vội.
        if (nameScreenUI != null) nameScreenUI.SetActive(true);
        if (connectingUI != null) connectingUI.SetActive(false);

        PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion = "1.0";
    }

    public void ChangeNickName(string _name)
    {
        nickname = _name;
        PhotonNetwork.NickName = nickname;
    }

    public void JoinRoomButtonPressed()
    {
        // Yêu cầu nhập tên mới cho đi tiếp
        if (string.IsNullOrEmpty(nickname))
        {
            Debug.LogWarning("Chưa nhập tên!");
            return;
        }

        // 2. Bấm nút xong: Tắt UI nhập tên, Bật UI Connecting
        if (nameScreenUI != null) nameScreenUI.SetActive(false);
        if (connectingUI != null) connectingUI.SetActive(true);

        // 3. Bắt đầu kết nối vào server Photon
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            // Nếu đã kết nối sẵn từ trước, vào thẳng phòng luôn
            PhotonNetwork.JoinOrCreateRoom("test", new RoomOptions() { MaxPlayers = 8 }, TypedLobby.Default);
        }
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        // 4. Kết nối Master thành công -> Chuyển vào sảnh (Lobby)
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();
        // 5. Vào sảnh thành công -> Tự động tạo/vào phòng "test"
        PhotonNetwork.JoinOrCreateRoom("test", new RoomOptions() { MaxPlayers = 8 }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();

        if (connectingUI != null) connectingUI.SetActive(false);
        if (nameScreenUI != null) nameScreenUI.SetActive(false);

        if (spawnPoint == null)
        {
            Debug.LogError("[RoomManager] spawnPoint not assigned");
            return;
        }

        var prefab = Resources.Load<GameObject>(playerPrefabName);
        if (prefab == null)
        {
            Debug.LogError($"[RoomManager] Prefab '{playerPrefabName}' not found in Assets/Resources/");
            return;
        }

        GameObject go = PhotonNetwork.Instantiate(playerPrefabName, spawnPoint.position, Quaternion.identity);
        if (go == null)
        {
            Debug.LogError("[RoomManager] Failed to instantiate player");
            return;
        }

        var cam = Camera.main;
        if (cam != null)
        {
            var cf = cam.GetComponent<CameraFollow>();
            if (cf != null)
                cf.target = go.transform;
        }

        // ---> THÊM ĐOẠN NÀY ĐỂ KÍCH HOẠT TÂM SÚNG KHI VÀO GAME <---
        var cursorManager = FindObjectOfType<CursorManager>();
        if (cursorManager != null)
        {
            cursorManager.enabled = true;
        }
    }
}