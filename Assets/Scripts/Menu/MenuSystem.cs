using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    [SerializeField] private GameObject capitulosPanel;
    [SerializeField] private GameObject opcionesPanel;
    [SerializeField] private GameObject libroInsigniasPanel;

    private void Start()
    {
        // Cerrar todos los paneles al iniciar
        CerrarTodosLosPaneles();
    }

    public void Jugar()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        Debug.Log("🎮 Botón Jugar presionado");
        CerrarTodosLosPaneles();
        
        int escenaActual = SceneManager.GetActiveScene().buildIndex;
        int escenaSiguiente = escenaActual + 1;
        
        if (escenaSiguiente < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log($"✅ Cargando escena {escenaSiguiente}...");
            SceneManager.LoadScene(escenaSiguiente);
        }
        else
        {
            Debug.LogError("❌ No hay más escenas en Build Settings");
        }
    }

    public void AbrirCapitulos()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        if (capitulosPanel == null) return;
        CerrarTodosLosPaneles();
        capitulosPanel.SetActive(true);
        Debug.Log("📚 Panel de Capítulos abierto");
    }

    public void CerrarCapitulos()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        if (capitulosPanel != null)
        {
            capitulosPanel.SetActive(false);
            Debug.Log("📚 Panel de Capítulos cerrado");
        }
    }

    public void AbrirOpciones()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        if (opcionesPanel == null) return;
        CerrarTodosLosPaneles();
        opcionesPanel.SetActive(true);
        Debug.Log("⚙️ Panel de Opciones abierto");
    }

    public void CerrarOpciones()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        if (opcionesPanel != null)
        {
            opcionesPanel.SetActive(false);
            Debug.Log("⚙️ Panel de Opciones cerrado");
        }
    }

    public void AbrirLibroInsignias()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        if (libroInsigniasPanel == null) return;
        CerrarTodosLosPaneles();
        libroInsigniasPanel.SetActive(true);
        Debug.Log("🏆 Panel de Libro de Insignias abierto");
    }

    public void CerrarLibroInsignias()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        
        if (libroInsigniasPanel != null)
        {
            libroInsigniasPanel.SetActive(false);
            Debug.Log("🏆 Panel de Libro de Insignias cerrado");
        }
    }

    public void Salir()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        Debug.Log("👋 Saliendo del juego...");
        Application.Quit();
    }

    public void JugarCapitulo1()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        Debug.Log("▶️ Cargando Capítulo 1: Jardín de la Alegría...");
        CerrarTodosLosPaneles();
        SceneManager.LoadScene("GameScene");
    }

    public void JugarCapitulo2()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        int cap1Completado = PlayerPrefs.GetInt("CompletoCapitulo1", 0);
        
        if (cap1Completado == 1)
        {
            Debug.Log("▶️ Cargando Capítulo 2: Cumbre de la Esperanza...");
            CerrarTodosLosPaneles();
            SceneManager.LoadScene("IslaFaro");
        }
        else
        {
            Debug.LogWarning("🔒 Capítulo 2 bloqueado. Completa el Capítulo 1 primero.");
        }
    }

    public void JugarCapitulo3()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        int cap1Completado = PlayerPrefs.GetInt("CompletoCapitulo1", 0);
        
        if (cap1Completado == 1)
        {
            Debug.Log("▶️ Cargando Capítulo 3: Selva de la Sabiduría...");
            CerrarTodosLosPaneles();
            SceneManager.LoadScene("EntradaCiudadMascaras");
        }
        else
        {
            Debug.LogWarning("🔒 Capítulo 3 bloqueado. Completa el Capítulo 1 primero.");
        }
    }

    private void CerrarTodosLosPaneles()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        
        if (capitulosPanel != null) capitulosPanel.SetActive(false);
        if (opcionesPanel != null) opcionesPanel.SetActive(false);
        if (libroInsigniasPanel != null) libroInsigniasPanel.SetActive(false);
    }
    
    // ✅ IMPORTANTE: Limpiar referencias al destruir el objeto
    private void OnDestroy()
    {
        capitulosPanel = null;
        opcionesPanel = null;
        libroInsigniasPanel = null;
    }
}