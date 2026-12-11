using UnityEngine;

public class DynamicWakeQuad : MonoBehaviour
{
    [Header("Referências")]
    public Transform boat; 
    
    [Header("Configurações de Fade")]
    public float maxSpeed = 10f; // Velocidade para o rastro ficar 100% visível
    public float lerpSpeed = 3f; // Quão rápido ele some e aparece (transição)

    private Vector3 lastPosition;
    private Material wakeMaterial;
    private string colorProperty;

    void Start()
    {
        if (boat == null) boat = transform.parent;
        lastPosition = boat.position;
        
        // Pega o material do Quad (isso cria uma cópia única para ele)
        wakeMaterial = GetComponent<Renderer>().material; 
        
        // O Unity URP geralmente usa "_BaseColor", mas shaders customizados podem usar "_Color"
        if (wakeMaterial.HasProperty("_BaseColor"))
            colorProperty = "_BaseColor";
        else 
            colorProperty = "_Color";
    }

    void Update()
    {
        // 1. Calcula a velocidade atual
        float currentSpeed = Vector3.Distance(boat.position, lastPosition) / Time.deltaTime;
        lastPosition = boat.position;

        // 2. Transforma a velocidade numa porcentagem de 0 a 1 (0 = parado, 1 = maxSpeed)
        float targetAlpha = Mathf.Clamp01(currentSpeed / maxSpeed);

        // 3. Aplica o Fade na cor do material
        Color color = wakeMaterial.GetColor(colorProperty);
        
        // O Mathf.Lerp faz a transição suave do alpha atual para o targetAlpha
        color.a = Mathf.Lerp(color.a, targetAlpha, Time.deltaTime * lerpSpeed);
        
        wakeMaterial.SetColor(colorProperty, color);
    }
}