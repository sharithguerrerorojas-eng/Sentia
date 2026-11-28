using UnityEngine;
using TMPro;

public class ControladorContador : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí el texto del contador (TextoContador en el Canvas)")]
    [SerializeField] private TextMeshProUGUI textoContador;
    
    [Header("Comportamiento")]
    [Tooltip("MÁRCALO en MinijuegoFaro (inicio). DESMÁRCALO en MitadFaro (continuación).")]
    [SerializeField] private bool reiniciarAlCargar = false;
    
    [SerializeField] private int totalCristales = 6;

    private void Start()
    {
        int cristales;
        
        if (reiniciarAlCargar)
        {
            // ✅ Forzar a 0 en la escena de inicio
            PlayerPrefs.SetInt("CristalesRecolectados", 0);
            PlayerPrefs.Save();
            cristales = 0;
            Debug.Log("🔄 ControladorContador: Minijuego reiniciado a 0/6");
        }
        else
        {
            // Leer el valor guardado
            cristales = PlayerPrefs.GetInt("CristalesRecolectados", 0);
            
            if (cristales >= totalCristales)
            {
                PlayerPrefs.SetInt("CristalesRecolectados", 0);
                PlayerPrefs.Save();
                cristales = 0;
                Debug.Log("🔄 ControladorContador: Contador estaba roto, reseteado");
            }
            else
            {
                Debug.Log($"📖 ControladorContador: Continuando con {cristales}/{totalCristales}");
            }
        }
        
        ActualizarTexto(cristales);
    }

    public void SumarCristal()
    {
        int cristales = PlayerPrefs.GetInt("CristalesRecolectados", 0);
        
        if (cristales < totalCristales)
        {
            cristales++;
            PlayerPrefs.SetInt("CristalesRecolectados", cristales);
            PlayerPrefs.Save();
            ActualizarTexto(cristales);
            Debug.Log($"💎 Cristal recogido. Total: {cristales}/{totalCristales}");
        }
        else
        {
            Debug.LogWarning("⚠️ Ya se alcanzó el máximo (6/6)");
        }
    }

    private void ActualizarTexto(int cantidad)
    {
        if (textoContador != null)
        {
            textoContador.text = "Cristales: " + cantidad + "/" + totalCristales;
        }
        else
        {
            Debug.LogError("❌ textoContador está vacío en el Inspector");
        }
    }
}