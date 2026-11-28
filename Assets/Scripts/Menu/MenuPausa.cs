using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    [Header("Configuración")]
    [SerializeField] private KeyCode teclaPausa = KeyCode.Escape;

    private bool pausado = false;

    private void Awake()
    {
        // ✅ Sin FindObjectsSortMode (obsoleto en Unity 6)
        MenuPausa[] existentes = FindObjectsByType<MenuPausa>(FindObjectsInactive.Include);
        
        foreach (MenuPausa otro in existentes)
        {
            if (otro != this && otro.gameObject.scene.name == "DontDestroyOnLoad")
            {
                Debug.Log($"🗑️ Duplicado destruido en escena: {gameObject.scene.name}");
                Destroy(gameObject);
                return;
            }
        }

        DontDestroyOnLoad(gameObject);
        Debug.Log($"✅ MenuPausaManager inicializado (escena: {gameObject.scene.name})");

        if (panelPausa == null)
            Debug.LogError("❌ panelPausa NO asignado en Inspector");
    }

    private void Start()
    {
        if (panelPausa != null) panelPausa.SetActive(false);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == nombreEscenaMenu)
        {
            if (pausado) Reanudar();
            return;
        }

        if (Input.GetKeyDown(teclaPausa))
        {
            if (pausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
        {
            panelPausa.SetActive(true);
            Debug.Log($"⏸ PAUSA activada en: {SceneManager.GetActiveScene().name}");
        }
        else
        {
            Debug.LogError("❌ panelPausa es NULL");
        }

        Jugador player = FindAnyObjectByType<Jugador>();
        if (player != null) player.canMove = false;
    }

    public void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null) panelPausa.SetActive(false);

        Jugador player = FindAnyObjectByType<Jugador>();
        if (player != null) player.canMove = true;

        Debug.Log($"▶ Reanudado en: {SceneManager.GetActiveScene().name}");
    }

    public void OnClickContinuar() => Reanudar();

    public void OnClickMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}