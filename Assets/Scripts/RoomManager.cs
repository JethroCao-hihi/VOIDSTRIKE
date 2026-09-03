using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public string playerPrefabName = "Player";
    public Transform spawnPoint;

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
        PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion = "1.0";
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();
        PhotonNetwork.JoinOrCreateRoom("test", new RoomOptions() { MaxPlayers = 8 }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();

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
    }
}