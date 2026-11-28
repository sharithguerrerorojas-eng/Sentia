using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_LibroInsignias : MonoBehaviour
{
    [Header("Panel del Libro")]
    [SerializeField] private GameObject panelLibro;

    [Header("Las 3 insignias (arrastrar desde Hierarchy)")]
    [SerializeField] private GameObject insigniaNostalgia;
    [SerializeField] private GameObject insigniaFrustracion;
    [SerializeField] private GameObject insigniaRechazo;

    [Header("Debug")]
    [SerializeField] private bool forzarDesbloqueo = false;

    private void Start()
    {
        if (panelLibro != null)
            panelLibro.SetActive(false);
    }

    public void AbrirLibro()
    {
        Debug.Log("📖 ==========================================");
        Debug.Log("📖 ABRIENDO LIBRO DE INSIGNIAS");
        Debug.Log($"📖 1. panelLibro asignado: {panelLibro != null}");
        Debug.Log($"📖 2. insigniaNostalgia asignada: {insigniaNostalgia != null}");
        Debug.Log($"📖 3. insigniaFrustracion asignada: {insigniaFrustracion != null}");
        Debug.Log($"📖 4. insigniaRechazo asignada: {insigniaRechazo != null}");
        Debug.Log($"📖 5. LibroInsignias.Instance existe: {LibroInsignias.Instance != null}");

        if (panelLibro != null)
            panelLibro.SetActive(true);

        MostrarInsignias();
        Debug.Log("📖 ==========================================");
    }

    public void CerrarLibro()
    {
        if (panelLibro != null)
            panelLibro.SetActive(false);
    }

    private void MostrarInsignias()
    {
        if (LibroInsignias.Instance == null)
        {
            Debug.LogError("❌ ERROR CRÍTICO: LibroInsignias.Instance es NULL. No hay datos.");
            return;
        }

        Debug.Log($"📚 Catálogo total: {LibroInsignias.Instance.todasLasInsignias.Count}");
        Debug.Log($"📚 Insignias guardadas: [{string.Join(", ", LibroInsignias.Instance.ObtenerInsigniasObtenidas())}]");

        ConfigurarInsignia(insigniaNostalgia, "nostalgia", "Nostalgia Comprendida");
        ConfigurarInsignia(insigniaFrustracion, "frustracion", "Frustración Superada");
        ConfigurarInsignia(insigniaRechazo, "rechazo", "Rechazo Comprendido");
    }

    private void ConfigurarInsignia(GameObject obj, string id, string nombreReal)
    {
        if (obj == null)
        {
            Debug.LogWarning($"⚠️ El objeto '{id}' es NULL en el Inspector. ¡Arrástralo!");
            return;
        }

        bool desbloqueada = LibroInsignias.Instance.TieneInsignia(id) || forzarDesbloqueo;

        if (desbloqueada)
        {
            obj.SetActive(true);
            Image img = obj.GetComponent<Image>();
            TMP_Text txt = obj.GetComponentInChildren<TMP_Text>();
            if (img != null) img.color = Color.white;
            if (txt != null) { txt.text = nombreReal; txt.color = Color.white; }
            Debug.Log($"✅ {nombreReal} se muestra DESBLOQUEADA");
        }
        else
        {
            obj.SetActive(true);
            Image img = obj.GetComponent<Image>();
            TMP_Text txt = obj.GetComponentInChildren<TMP_Text>();
            if (img != null) img.color = new Color(0.3f, 0.3f, 0.3f, 0.6f);
            if (txt != null) { txt.text = "???"; txt.color = Color.gray; }
            Debug.Log($"🔒 {nombreReal} se muestra BLOQUEADA");
        }
    }
}