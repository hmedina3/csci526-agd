using UnityEngine;

// This script has been added to the main camera and allows the player to toggle off the camera with the keyboard press, 'C' to let the player roam freely. - H.
public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    [SerializeField] private bool followPlayer = true;
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Controls")]
    [SerializeField] private KeyCode toggleKey = KeyCode.C;

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            followPlayer = !followPlayer;
            Debug.Log("Camera follow: " + followPlayer);
        }
    }

    private void LateUpdate()
    {
        if (!followPlayer || player == null)
            return;

        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    public void SetFollowPlayer(bool shouldFollow)
    {
        followPlayer = shouldFollow;
    }
}