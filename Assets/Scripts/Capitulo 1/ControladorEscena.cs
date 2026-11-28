using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControladorEscena : MonoBehaviour
{
    [Header("Fondos")]
    public GameObject fondoOscuro;
    public GameObject fondoBrillante;

    [Header("🔦 Flash de transición")]
    [SerializeField] private Image flashBlanco;
    [SerializeField] private float duracionFlash = 1.5f;

    [Header("🧹 Limpieza (deja true UNA vez, luego false)")]
    [SerializeField] private bool limpiarFlags = false;

    private void Awake()
    {
        // Limpiar una sola vez si está activado
        if (limpiarFlags)
        {
            PlayerPrefs.DeleteKey("JardinIluminado");
            PlayerPrefs.DeleteKey("AcaboDeSalirChoza");
            PlayerPrefs.Save();
            limpiarFlags = false;
            Debug.Log("🧹 Flags limpiados");
        }

        // Estado inicial: SIEMPRE oscuro al cargar
        if (fondoOscuro != null) fondoOscuro.SetActive(true);
        if (fondoBrillante != null) fondoBrillante.SetActive(false);

        if (flashBlanco != null)
        {
            flashBlanco.gameObject.SetActive(false);
            flashBlanco.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    private void Start()
    {
        int salio = PlayerPrefs.GetInt("AcaboDeSalirChoza", 0);
        int iluminado = PlayerPrefs.GetInt("JardinIluminado", 0);

        Debug.Log($"🔍 [GameScene2] AcaboDeSalirChoza={salio}, JardinIluminado={iluminado}");

        if (salio == 1)
        {
            // 🚪 Nova acaba de salir de la choza → FLASH
            Debug.Log("✨ Salió de la choza. Disparando FLASH...");
            StartCoroutine(FlashYCambiarFondo());
        }
        else if (iluminado == 1)
        {
            // Ya pasó antes → brillante directo, sin flash
            Debug.Log("🌳 Ya iluminado. Brillante directo.");
            if (fondoOscuro != null) fondoOscuro.SetActive(false);
            if (fondoBrillante != null)
            {
                fondoBrillante.SetActive(true);
                SpriteRenderer sr = fondoBrillante.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = Color.white;
            }
        }
        else
        {
            // Inicio del juego → oscuro, esperando
            Debug.Log("🌑 Inicio. Jardín oscuro.");
        }
    }

    private IEnumerator FlashYCambiarFondo()
    {
        // Consumir el flag y marcar que ya se iluminó
        PlayerPrefs.SetInt("AcaboDeSalirChoza", 0);
        PlayerPrefs.SetInt("JardinIluminado", 1);
        PlayerPrefs.Save();

        if (flashBlanco != null)
        {
            flashBlanco.gameObject.SetActive(true);
            flashBlanco.color = new Color(1f, 1f, 1f, 0f);
        }

        float tiempo = 0f;
        while (tiempo < duracionFlash / 2f)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Clamp01(tiempo / (duracionFlash / 2f));
            if (flashBlanco != null) flashBlanco.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        if (fondoOscuro != null) fondoOscuro.SetActive(false);
        if (fondoBrillante != null)
        {
            fondoBrillante.SetActive(true);
            SpriteRenderer sr = fondoBrillante.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.white;
        }
        Debug.Log("✅ Fondo cambiado detrás del flash");

        tiempo = 0f;
        while (tiempo < duracionFlash / 2f)
        {
            tiempo += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(tiempo / (duracionFlash / 2f));
            if (flashBlanco != null) flashBlanco.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        if (flashBlanco != null) flashBlanco.gameObject.SetActive(false);
        Debug.Log("✨ Transición completada");
    }
}