using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInEscena : MonoBehaviour
{
    [Header("Configuración")]
    public float duracion = 4f;
    public Image panelOscuro; // Panel que cubre toda la pantalla
    
    [Header("Colores")]
    public Color colorOscuro = new Color(0f, 0f, 0f, 0.8f); // Negro semi-transparente
    public Color colorClaro = new Color(0f, 0f, 0f, 0f); // Transparente
    
    private void Start()
    {
        StartCoroutine(FadeIn());
    }
    
    private IEnumerator FadeIn()
    {
        float tiempo = 0f;
        
        // Iniciar oscuro
        if (panelOscuro != null)
        {
            panelOscuro.color = colorOscuro;
        }
        
        // Fade suave
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;
            
            if (panelOscuro != null)
            {
                panelOscuro.color = Color.Lerp(colorOscuro, colorClaro, t);
            }
            
            yield return null;
        }
        
        // Asegurar que termine transparente
        if (panelOscuro != null)
        {
            panelOscuro.color = colorClaro;
            panelOscuro.gameObject.SetActive(false);
        }
    }
}