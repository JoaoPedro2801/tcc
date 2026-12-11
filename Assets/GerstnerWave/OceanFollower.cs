using UnityEngine;

public class OceanFollower : MonoBehaviour
{
    [Tooltip("Arraste o barco/jogador aqui")]
    [SerializeField] private Transform player;

    [Tooltip("Deve ser exatamente igual ao planeSize do OceanGrid para o encaixe perfeito dos vértices")]
    [SerializeField] private float snapDistance = 50f;

    // Usamos LateUpdate para garantir que o barco e a câmera já terminaram 
    // de se mover neste frame antes de calcularmos a posição da água.
    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 playerPos = player.position;

        // Arredonda a posição do jogador para o múltiplo mais próximo do snapDistance
        float snappedX = Mathf.Round(playerPos.x / snapDistance) * snapDistance;
        float snappedZ = Mathf.Round(playerPos.z / snapDistance) * snapDistance;

        // Move o grid mantendo a altura (Y) original
        transform.position = new Vector3(snappedX, transform.position.y, snappedZ);
    }
}