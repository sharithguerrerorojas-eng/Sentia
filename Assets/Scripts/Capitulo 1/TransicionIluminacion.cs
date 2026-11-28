using UnityEngine;
using System.Collections;

public class TransicionIluminacion : MonoBehaviour
{
    [Header("Configuración")]
    public float duracionTransicion = 5f;
    
    [Header("Objetos a iluminar")]
    public SpriteRenderer fondo;
    public Light luzAmbiental;
    
    [Header("Colores")]
    public Color colorOscuro = new Color(0.4f, 0.3f, 0.5f, 1f);
    public Color colorBrillante = new Color(1f, 1f, 1f, 1f);
    
    private bool transicionIniciada = false;
    
    private void Start()
    {
        // SIEMPRE iniciar con el fondo oscuro
        if (fondo != null)
        {
            fondo.color = colorOscuro;
        }
        
        if (luzAmbiental != null)
        {
            luzAmbiental.intensity = 0.3f;
        }
        
        Debug.Log("🌑 Escena cargada: fondo oscuro por defecto");
    }
    
    // Este método se llamará MANUALMENTE desde el TriggerSalida
    public void IniciarTransicion()
    {
        if (transicionIniciada) return;
        transicionIniciada = true;
        
        Debug.Log("✨ Iniciando transición de iluminación...");
        StartCoroutine(TransicionSuave());
    }
    
    private IEnumerator TransicionSuave()
    {
        float tiempo = 0f;
        
        while (tiempo < duracionTransicion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionTransicion);
            
            if (fondo != null)
            {
                fondo.color = Color.Lerp(colorOscuro, colorBrillante, t);
            }
            
            if (luzAmbiental != null)
            {
                luzAmbiental.intensity = Mathf.Lerp(0.3f, 1f, t);
            }
            
            yield return null;
        }
        
        if (fondo != null)
        {
            fondo.color = colorBrillante;
        }
        
        if (luzAmbiental != null)
        {
            luzAmbiental.intensity = 1f;
        }
        
        Debug.Log("✅ Transición completada: fondo brillante");
    }
}