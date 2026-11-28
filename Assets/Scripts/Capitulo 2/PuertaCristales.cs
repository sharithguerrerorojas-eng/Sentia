using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class PuertaCristales : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject interactionPrompt;
    public SpriteRenderer spritePuerta;
    public Sprite puertaAbierta;
    
    [Header("Configuración")]
    public int cristalesNecesarios = 6;
    
    private bool jugadorCerca = false;
    private bool puertaAbiertaEstado = false;
    
    private void Update()
    {
        // Obtener cristales desde PlayerPrefs
        int cristalesActuales = PlayerPrefs.GetInt("CristalesRecolectados", 0);
        
        if (jugadorCerca && !puertaAbiertaEstado)
        {
            if (cristalesActuales >= cristalesNecesarios)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    StartCoroutine(AbrirPuerta());
                }
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirAbrirPuerta();
            
            jugadorCerca = true;
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
                
                TextMeshProUGUI textoPrompt = interactionPrompt.GetComponentInChildren<TextMeshProUGUI>();
                if (textoPrompt != null)
                {
                    int cristalesActuales = PlayerPrefs.GetInt("CristalesRecolectados", 0);
                    
                    if (cristalesActuales >= cristalesNecesarios)
                    {
                        textoPrompt.text = "E - Colocar cristales";
                    }
                    else
                    {
                        int faltantes = cristalesNecesarios - cristalesActuales;
                        textoPrompt.text = $"Faltan {faltantes} cristales";
                    }
                }
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }
    
    private IEnumerator AbrirPuerta()
    {
        Debug.Log("✨ Colocando cristales en la puerta...");
        
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
        
        if (spritePuerta != null)
        {
            Color colorOriginal = spritePuerta.color;
            Color colorDorado = new Color(1f, 0.84f, 0f, 1f);
            
            float tiempo = 0f;
            while (tiempo < 1f)
            {
                tiempo += Time.deltaTime;
                spritePuerta.color = Color.Lerp(colorOriginal, colorDorado, tiempo);
                yield return null;
            }
            
            if (puertaAbierta != null)
            {
                spritePuerta.sprite = puertaAbierta;
            }
        }
        
        yield return new WaitForSeconds(1.5f);
        
        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
        foreach (BoxCollider2D col in colliders)
        {
            if (!col.isTrigger)
            {
                col.enabled = false;
            }
        }
        
        Debug.Log("🚪 ¡Puerta abierta!");
        
        // Reiniciar contador para el próximo minijuego
        PlayerPrefs.SetInt("CristalesRecolectados", 0);
        PlayerPrefs.Save();
        Debug.Log("🔄 Contador reiniciado");
        
        yield return new WaitForSeconds(1f);
        
        SceneManager.LoadScene("EncuentroTavi");
    }
}