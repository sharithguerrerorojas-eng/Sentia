using UnityEngine;
using System.Collections;

public class CambioFondo : MonoBehaviour
{
    [Header("Configuración")]
    public float duracionTransicion = 5f;
    
    [Header("Fondos")]
    public SpriteRenderer fondoOscuro;
    public SpriteRenderer fondoBrillante;
    
    private Color colorOscuro = new Color(0.3f, 0.25f, 0.4f, 1f);
    private Color colorBrillante = new Color(1f, 1f, 1f, 1f);
    
    private void Start()
    {
        // Verificar si Nova completó el interior
        bool completoInterior = PlayerPrefs.GetInt("CompletoInterior", 0) == 1;
        
        if (fondoOscuro != null)
        {
            fondoOscuro.color = colorOscuro;
            fondoOscuro.gameObject.SetActive(true);
        }
        
        if (fondoBrillante != null)
        {
            fondoBrillante.color = new Color(1f, 1f, 1f, 0f);
            fondoBrillante.gameObject.SetActive(false);
        }
        
        if (completoInterior)
        {
            Debug.Log("✨ Nova completó el interior. Iniciando transición...");
            StartCoroutine(TransicionFondos());
        }
        else
        {
            Debug.Log("🌑 Primera vez. Mantener fondo oscuro.");
        }
    }
    
    private IEnumerator TransicionFondos()
    {
        float tiempo = 0f;
        
        while (tiempo < duracionTransicion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionTransicion);
            
            if (fondoOscuro != null)
            {
                fondoOscuro.color = new Color(1f, 1f, 1f, 1f - t);
            }
            
            if (fondoBrillante != null)
            {
                fondoBrillante.color = new Color(1f, 1f, 1f, t);
                fondoBrillante.gameObject.SetActive(true);
            }
            
            yield return null;
        }
        
        if (fondoOscuro != null)
        {
            fondoOscuro.color = new Color(1f, 1f, 1f, 0f);
            fondoOscuro.gameObject.SetActive(false);
        }
        
        if (fondoBrillante != null)
        {
            fondoBrillante.color = new Color(1f, 1f, 1f, 1f);
        }
        
        Debug.Log("✅ Transición completada.");
    }
}