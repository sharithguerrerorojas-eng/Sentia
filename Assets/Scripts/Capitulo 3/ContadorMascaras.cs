using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ContadorMascaras : MonoBehaviour
{
    public static ContadorMascaras Instance;
    
    [SerializeField] private TMP_Text textoContador;
    [SerializeField] private int totalMascaras = 9;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    private void Start()
    {
        int mascaras;
        string escena = SceneManager.GetActiveScene().name;
        
        // ✅ En la escena 1 del minijuego, SIEMPRE empezamos en 0
        if (escena == "MinijuegoMascaras_1")
        {
            mascaras = 0;
            PlayerPrefs.SetInt("MascarasRecolectadas", 0);
            PlayerPrefs.Save();
            Debug.Log("🔄 Escena 1: contador reseteado a 0/9");
        }
        // ✅ En la escena 2, leemos el progreso guardado (5/9)
        else
        {
            mascaras = PlayerPrefs.GetInt("MascarasRecolectadas", 0);
            Debug.Log($"📊 Escena 2: leyendo PlayerPrefs: {mascaras}/9");
        }
        
        ActualizarTexto(mascaras);
    }
    
    public void ActualizarContador(int cantidad)
    {
        PlayerPrefs.SetInt("MascarasRecolectadas", cantidad);
        PlayerPrefs.Save();
        ActualizarTexto(cantidad);
        
        if (cantidad >= totalMascaras)
            Debug.Log("✅ ¡9/9 alcanzadas! El fundido se activará solo.");
    }
    
    private void ActualizarTexto(int cantidad)
    {
        if (textoContador != null)
            textoContador.text = $"Máscaras: {cantidad}/{totalMascaras}";
        else
            Debug.LogWarning("⚠️ textoContador es NULL. Arrastra el TextoContadorMascaras al Inspector.");
    }
}