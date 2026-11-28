using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class NuroAtrapado : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject interactionPrompt;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public GameObject nuroLibre;

    [Header("Transición a ReflexionFinal (Fundido a Blanco)")]
    [SerializeField] private Image flashBlanco;              // Arrastra el FlashBlanco del Canvas
    [SerializeField] private string escenaDestino = "ReflexionFinal";
    [SerializeField] private string nombreSpawn = "EntradaReflexion";
    [SerializeField] private float duracionFlash = 2f;

    [Header("Diálogo de liberación")]
    [SerializeField, TextArea(3, 10)] private string[] dialogoLiberacion;

    private bool liberado = false;
    private bool jugadorCerca = false;
    private Jugador player;
    private float typingSpeed = 0.05f;
    private int lineIndex;
    private bool dialogoActivo = false;

    private void Start()
    {
        player = FindAnyObjectByType<Jugador>();
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        if (flashBlanco != null) flashBlanco.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (jugadorCerca && !liberado && !dialogoActivo)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                IniciarLiberacion();
                return;
            }
        }

        if (dialogoActivo)
        {
            if (dialogueText != null && dialogueText.text == dialogoLiberacion[lineIndex])
            {
                if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
                {
                    SiguienteLinea();
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
                {
                    StopAllCoroutines();
                    if (dialogueText != null)
                        dialogueText.text = dialogoLiberacion[lineIndex];
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !liberado && !dialogoActivo)
        {
            jugadorCerca = true;
            if (interactionPrompt != null) interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (interactionPrompt != null) interactionPrompt.SetActive(false);
        }
    }

    public void IniciarLiberacion()
    {
        if (liberado || dialogoActivo) return;

        dialogoActivo = true;
        lineIndex = 0;
        jugadorCerca = false;

        if (player != null) player.canMove = false;
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        StartCoroutine(MostrarLinea());
    }

    private void SiguienteLinea()
    {
        lineIndex++;
        if (lineIndex < dialogoLiberacion.Length)
        {
            StartCoroutine(MostrarLinea());
        }
        else
        {
            TerminarLiberacion();
        }
    }

    private IEnumerator MostrarLinea()
    {
        if (dialogueText == null) yield break;

        dialogueText.text = string.Empty;
        foreach (char ch in dialogoLiberacion[lineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
    }

    private void TerminarLiberacion()
    {
        dialogoActivo = false;
        liberado = true;

        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        StartCoroutine(RomperCelda());
    }

    private IEnumerator RomperCelda()
    {
        // ✅ Sonido de abrir celda (igual que Tavi)
        if (ControladorSFX.Instance != null)
        {
            ControladorSFX.Instance.ReproducirAbrirCelda();
        }

        Debug.Log("🔧 [RomperCelda] Iniciando coroutine...");

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 scaleInicial = transform.localScale;
        Vector3 scaleFinal = scaleInicial * 1.5f;

        if (sr != null)
        {
            Color original = sr.color;
            float tiempo = 0f;

            while (tiempo < 1.5f)
            {
                tiempo += Time.deltaTime;
                float t = tiempo / 1.5f;

                float alpha = Mathf.Lerp(1f, 0f, t);
                sr.color = new Color(original.r, original.g, original.b, alpha);
                transform.localScale = Vector3.Lerp(scaleInicial, scaleFinal, t);

                yield return null;
            }

            sr.enabled = false; // Oculta el sprite pero mantiene el objeto activo
        }

        Debug.Log("🔧 [RomperCelda] SpriteRenderer desactivado (celda oculta)");
        Debug.Log($"🔧 [RomperCelda] nuroLibre asignado? {nuroLibre != null}");

        if (nuroLibre != null)
        {
            nuroLibre.SetActive(true);
            Debug.Log("✨ ¡Nuro está libre!");
        }
        else
        {
            Debug.LogError("❌ nuroLibre es NULL");
        }

        Debug.Log("⏳ [RomperCelda] Esperando 1.5 segundos...");
        yield return new WaitForSeconds(1.5f);

        // ✅ DIFERENCIA CON TAVI: en vez de iniciar un diálogo en la misma escena,
        // hacemos el FUNDIDO A BLANCO y cargamos ReflexionFinal
        Debug.Log("✨ Iniciando fundido a blanco hacia ReflexionFinal...");
        yield return StartCoroutine(HacerFlashBlanco());

        PlayerPrefs.SetString("UltimoSpawn", nombreSpawn);
        PlayerPrefs.Save();
        SceneManager.LoadScene(escenaDestino);

        gameObject.SetActive(false);
        Debug.Log("🔒 NuroAtrapado desactivado completamente");
    }

    // ✅ CORUTINA DE FUNDIDO (igual que SecuenciaCimaFaro)
    private IEnumerator HacerFlashBlanco()
    {
        if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirTransicionLuz();

        if (flashBlanco == null)
        {
            Debug.LogError("❌ flashBlanco es NULL. Arrastra el FlashBlanco del Canvas.");
            yield break;
        }

        flashBlanco.gameObject.SetActive(true);
        flashBlanco.color = new Color(1f, 1f, 1f, 0f);

        float tiempo = 0f;
        while (tiempo < duracionFlash)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Clamp01(tiempo / duracionFlash);
            flashBlanco.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        flashBlanco.color = new Color(1f, 1f, 1f, 1f);
        yield return new WaitForSeconds(0.5f);
    }
}