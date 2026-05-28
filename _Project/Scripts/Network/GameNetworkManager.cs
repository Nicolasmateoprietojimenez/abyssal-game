using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameNetworkManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    private void Update()
    {
        if (Keyboard.current.f1Key.wasPressedThisFrame)
            StartHost();

        if (Keyboard.current.f2Key.wasPressedThisFrame)
            StartClient();

        if (Keyboard.current.f3Key.wasPressedThisFrame)
            StopConnection();
    }

    public void StartHost()
    {
        NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
        NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        NetworkManager.Singleton.StartHost();
        Debug.Log("Host iniciado");
    }

    private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request,
        NetworkManager.ConnectionApprovalResponse response)
    {
        response.Approved = true;
        response.CreatePlayerObject = true;
        response.Position = spawnPoint != null ? spawnPoint.position : new Vector3(0, 2, 0);
        response.Rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
    }

    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        Debug.Log("Cliente conectado");
    }

    public void StopConnection()
    {
        NetworkManager.Singleton.Shutdown();
        Debug.Log("Conexion cerrada");
    }
}