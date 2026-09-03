using UnityEngine;
using Photon.Pun;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Tooltip("Higher = faster follow")]
    public float followSpeed = 8f;

    [Range(0.01f, 1f)]
    public float smoothTime = 0.12f; // giảm thời gian để mượt hơn
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        if (target == null) StartCoroutine(FindLocalPlayerRoutine());
    }

    System.Collections.IEnumerator FindLocalPlayerRoutine()
    {
        while (target == null)
        {
            foreach (var pv in FindObjectsOfType<PhotonView>())
                if (pv.IsMine) { target = pv.transform; break; }

            if (target == null)
            {
                var go = GameObject.FindWithTag("Player");
                if (go != null) target = go.transform;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, 1 - Mathf.Exp(-followSpeed * Time.deltaTime));
    }
}