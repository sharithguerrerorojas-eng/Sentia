using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    [Header("Configuración del Diálogo")]
    [SerializeField] private GameObject dialogueMark;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, TextArea(3, 10)] private string[] dialogueLines;

    [Header("Control del camino")]
    [SerializeField] private GameObject objetoABloquear;

    [Header("Modo de Inicio")]
    [SerializeField] private bool inicioAutomatico = false;

    [Header("Control de Escena (Opcional)")]
    [SerializeField] private string nombreEscenaSiguiente = "";

    [Header("Insignia a Desbloquear (Opcional)")]
    [SerializeField] private string idInsignia = "";

    [Header("✅ Objeto que muestra la insignia al terminar")]
    [SerializeField] private GameObject objetoInsignia;  // ← ESTA LÍNEA ES LA QUE FALTABA

    [Header("⏩ Configuración de SKIP")]
    [SerializeField] private KeyCode teclaSaltarTodo = KeyCode.S;

    private float typingSpeed = 0.05f;
    private bool isPlayerInRange;
    private bool dialogueStarted;
    private bool yaFinalizado = false;
    private bool isTyping = false;
    private int lineIndex;
    private Jugador player;

    private void Start()
    {
        player = FindAnyObjectByType<Jugador>();
        gameObject.SetActive(true);

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (dialogueMark != null) dialogueMark.SetActive(false);

        if (dialogueText == null || dialogueLines == null || dialogueLines.Length == 0)
            Debug.LogError($"⚠️ FALTAN REFERENCIAS en: {gameObject.name}", gameObject);
    }

    void Update()
    {
        if (dialogueText == null || dialogueLines == null || dialogueLines.Length == 0)
            return;

        if (isPlayerInRange && !dialogueStarted && !yaFinalizado && !inicioAutomatico)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartDialogue();
                return;
            }
        }

        if (dialogueStarted)
        {
            if (Input.GetKeyDown(teclaSaltarTodo))
            {
                SkipAllDialogue();
                return;
            }

            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                if (isTyping)
                {
                    StopAllCoroutines();
                    dialogueText.text = dialogueLines[lineIndex];
                    isTyping = false;
                }
                else
                {
                    NextDialogueLine();
                }
            }
        }
    }

    public void IniciarDialogoManual()
    {
        if (!dialogueStarted && !yaFinalizado)
            StartDialogue();
    }

    private void StartDialogue()
    {
        if (dialogueText == null || dialogueLines == null || dialogueLines.Length == 0)
            return;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        dialogueStarted = true;
        yaFinalizado = false;
        lineIndex = 0;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (dialogueMark != null) dialogueMark.SetActive(false);
        if (player != null) player.canMove = false;

        StartCoroutine(ShowLine());
    }

    private void NextDialogueLine()
    {
        lineIndex++;
        if (lineIndex < dialogueLines.Length)
            StartCoroutine(ShowLine());
        else
            EndDialogue();
    }

    private void SkipAllDialogue()
    {
        StopAllCoroutines();
        isTyping = false;
        lineIndex = dialogueLines.Length;
        EndDialogue();
    }

    private void EndDialogue()
    {
        if (yaFinalizado) return;
        yaFinalizado = true;

        dialogueStarted = false;
        isPlayerInRange = false;

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (dialogueMark != null) dialogueMark.SetActive(false);
        if (player != null) player.canMove = true;

        if (!string.IsNullOrEmpty(idInsignia))
        {
            // Desbloquear en el libro
            if (LibroInsignias.Instance != null)
            {
                LibroInsignias.Instance.DesbloquearInsignia(idInsignia);
                Debug.Log($"✅ Insignia '{idInsignia}' desbloqueada.");
            }

            // Guardar progreso del capítulo
            if (idInsignia == "nostalgia")
            {
                PlayerPrefs.SetInt("CompletoCapitulo1", 1);
                PlayerPrefs.SetInt("CompletoInterior", 1);
                
                // ✅ DIAGNÓSTICO
                Debug.Log($"🔍 [nostalgia] objetoInsignia asignado: {objetoInsignia != null}");
                
                if (objetoInsignia != null)
                {
                    Debug.Log($"🔍 [nostalgia] Buscando script MostrarInsignia en: {objetoInsignia.name}");
                    MostrarInsignia scriptInsignia = objetoInsignia.GetComponent<MostrarInsignia>();
                    
                    if (scriptInsignia != null)
                    {
                        Debug.Log("🏆 [nostalgia] Llamando a ActivarYMostrar()...");
                        scriptInsignia.ActivarYMostrar();
                    }
                    else
                    {
                        Debug.LogError($"❌ [nostalgia] El objeto '{objetoInsignia.name}' NO tiene el script MostrarInsignia");
                    }
                }
                else
                {
                    Debug.LogError("❌ [nostalgia] objetoInsignia es NULL");
                }
            }
            else if (idInsignia == "frustracion")
            {
                PlayerPrefs.SetInt("CompletoCapitulo2", 1);
                
                // ✅ LLAMAR A SECUENCIACIMAFARO AUTOMÁTICAMENTE
                SecuenciaCimaFaro secuencia = FindAnyObjectByType<SecuenciaCimaFaro>();
                if (secuencia != null)
                {
                    Debug.Log("🗼 Llamando a SecuenciaCimaFaro automáticamente...");
                    secuencia.IniciarSecuenciaCimaFaro();
                }
                else
                {
                    Debug.LogError("❌ No se encontró SecuenciaCimaFaro en la escena");
                }
            }
            else if (idInsignia == "rechazo")
            {
                PlayerPrefs.SetInt("CompletoCapitulo3", 1);
                
                // ✅ LLAMAR AUTOMÁTICAMENTE AL OBJETO QUE MUESTRA LA INSIGNIA
                if (objetoInsignia != null)
                {
                    MostrarInsignia scriptInsignia = objetoInsignia.GetComponent<MostrarInsignia>();
                    if (scriptInsignia != null)
                    {
                        Debug.Log("🏆 Llamando a MostrarInsignia.ActivarYMostrar()...");
                        scriptInsignia.ActivarYMostrar();
                    }
                    else
                    {
                        Debug.LogError("❌ El objeto no tiene el script MostrarInsignia");
                    }
                }
                else
                {
                    Debug.LogError("❌ objetoInsignia es NULL - no hay objeto asignado");
                }
            }

            PlayerPrefs.Save();
        }

        if (!string.IsNullOrEmpty(nombreEscenaSiguiente))
        {
            StartCoroutine(CambiarEscenaConRetraso(nombreEscenaSiguiente, 1f));
            return;
        }

        if (objetoABloquear != null)
            objetoABloquear.SetActive(false);
    }

    private IEnumerator CambiarEscenaConRetraso(string nombreEscena, float segundos)
    {
        yield return new WaitForSeconds(segundos);
        SceneManager.LoadScene(nombreEscena);
    }

    private IEnumerator ShowLine()
    {
        isTyping = true;
        dialogueText.text = string.Empty;
        foreach (char ch in dialogueLines[lineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        isTyping = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (!dialogueStarted && !yaFinalizado && inicioAutomatico)
                StartDialogue();
            else if (dialogueMark != null && !dialogueStarted)
                dialogueMark.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (dialogueMark != null) dialogueMark.SetActive(false);
        }
    }
}