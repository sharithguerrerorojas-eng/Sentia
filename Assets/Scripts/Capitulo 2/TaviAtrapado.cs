using UnityEngine;
using System.Collections;
using TMPro;
using System.Linq; // Necesario para el .Select de los métodos

public class TaviAtrapado : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject interactionPrompt;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public GameObject taviLibre; 
    public GameObject dialogoFinalTavi;
    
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
        
        StartCoroutine(RomperCristales());
    }

    private IEnumerator RomperCristales()
    {
        // ✅ AGREGAR en cada script de liberación:
        if (ControladorSFX.Instance != null)
        {
            ControladorSFX.Instance.ReproducirAbrirCelda();
        }
        
        Debug.Log("🔧 [RomperCristales] Iniciando coroutine...");
        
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
        }
        
        // ✅ CAMBIO IMPORTANTE: No desactivar el GameObject, solo el SpriteRenderer
        // Así la coroutine puede continuar ejecutándose
        if (sr != null)
        {
            sr.enabled = false; // Oculta el sprite pero mantiene el objeto activo
        }
        
        Debug.Log("🔧 [RomperCristales] SpriteRenderer desactivado (celda oculta)");
        Debug.Log($"🔧 [RomperCristales] taviLibre asignado? {taviLibre != null}");
        
        if (taviLibre != null)
        {
            taviLibre.SetActive(true);
            Debug.Log("✨ ¡Tavi está libre!");
        }
        else
        {
            Debug.LogError("❌ taviLibre es NULL");
        }
        
        Debug.Log("⏳ [RomperCristales] Esperando 1.5 segundos...");
        yield return new WaitForSeconds(1.5f);
        
        Debug.Log("⏰ [RomperCristales] Tiempo completado. Verificando diálogo...");
        Debug.Log($"🔍 dialogoFinalTavi asignado? {dialogoFinalTavi != null}");
        
        if (dialogoFinalTavi != null)
        {
            Debug.Log($"🔍 Buscando componente Dialogue en {dialogoFinalTavi.name}...");
            Dialogue dialogo = dialogoFinalTavi.GetComponent<Dialogue>();
            
            Debug.Log($"🔍 Componente Dialogue encontrado? {dialogo != null}");
            
            if (dialogo != null)
            {
                Debug.Log("🎭 Iniciando diálogo principal sobre la Frustración...");
                dialogo.IniciarDialogoManual();
                Debug.Log("✅ Diálogo iniciado correctamente");
            }
            else
            {
                Debug.LogError($"❌ ERROR: El objeto '{dialogoFinalTavi.name}' NO tiene el script Dialogue");
            }
        }
        else
        {
            Debug.LogError("❌ ERROR: dialogueFinalTavi es NULL");
        }
        
        // ✅ Ahora sí podemos desactivar el objeto completo al final
        gameObject.SetActive(false);
        Debug.Log("🔒 TaviAtrapado desactivado completamente");
    }
}