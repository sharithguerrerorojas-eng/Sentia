using UnityEngine;
using System.Collections.Generic;

public class LibroInsignias : MonoBehaviour
{
    public static LibroInsignias Instance;

    [Header("Lista de Insignias (Configurar en Inspector)")]
    public List<Insignia> todasLasInsignias = new List<Insignia>();

    private List<string> insigniasObtenidas = new List<string>();

    private void Awake()
    {
        // ✅ PROTECCIÓN CONTRA DUPLICADOS
        if (Instance != null && Instance != this)
        {
            Debug.Log("🗑️ Destruyendo LibroInsignias duplicado");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // ✅ CARGAR insignias guardadas ANTES de hacer cualquier cosa
        CargarInsignias();
        
        Debug.Log($"📚 LibroInsignias inicializado");
        Debug.Log($"📚 Catálogo: {todasLasInsignias.Count} insignias");
        Debug.Log($"📚 Obtenidas: {insigniasObtenidas.Count} - [{string.Join(", ", insigniasObtenidas)}]");
    }

    public void DesbloquearInsignia(string idInsignia)
    {
        if (!insigniasObtenidas.Contains(idInsignia))
        {
            insigniasObtenidas.Add(idInsignia);
            GuardarInsignias();
            Debug.Log($"🏆 ¡Insignia desbloqueada: {idInsignia}!");
            Debug.Log($"📊 Total obtenidas: {insigniasObtenidas.Count}");
        }
        else
        {
            Debug.Log($"ℹ️ La insignia '{idInsignia}' ya estaba desbloqueada");
        }
    }

    public bool TieneInsignia(string idInsignia)
    {
        return insigniasObtenidas.Contains(idInsignia);
    }

    public List<string> ObtenerInsigniasObtenidas()
    {
        return insigniasObtenidas;
    }

    private void GuardarInsignias()
    {
        string datos = string.Join(",", insigniasObtenidas);
        PlayerPrefs.SetString("InsigniasObtenidas", datos);
        PlayerPrefs.Save();
        Debug.Log($"💾 Guardado en PlayerPrefs: '{datos}'");
    }

    private void CargarInsignias()
    {
        if (PlayerPrefs.HasKey("InsigniasObtenidas"))
        {
            string datos = PlayerPrefs.GetString("InsigniasObtenidas");
            if (!string.IsNullOrEmpty(datos))
            {
                insigniasObtenidas = new List<string>(datos.Split(','));
                Debug.Log($"📥 Cargadas {insigniasObtenidas.Count} insignias: [{datos}]");
            }
        }
        else
        {
            Debug.Log("📥 No hay insignias guardadas aún");
        }
    }

    public void ResetearInsignias()
    {
        insigniasObtenidas.Clear();
        PlayerPrefs.DeleteKey("InsigniasObtenidas");
        PlayerPrefs.DeleteKey("CompletoCapitulo1");
        PlayerPrefs.DeleteKey("CompletoCapitulo2");
        PlayerPrefs.DeleteKey("CompletoCapitulo3");
        PlayerPrefs.Save();
        Debug.Log("🗑️ Progreso reseteado");
    }
}

[System.Serializable]
public class Insignia
{
    public string id;
    public string nombre;
    public string descripcion;
    public Sprite imagen;
}