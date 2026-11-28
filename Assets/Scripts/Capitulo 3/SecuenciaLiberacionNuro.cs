using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SecuenciaLiberacionNuro : MonoBehaviour
{
    [Header("Fondos (iluminación de la ciudad)")]
    [SerializeField] private GameObject fondoOscuro;
    [SerializeField] private GameObject fondoBrillante;

    [Header("Nuro")]
    [SerializeField] private GameObject jaulaMascaras;   // la celda que se rompe
    [SerializeField] private GameObject nuroLibre;       // Nuro ya libre

    [Header("Diálogos")]
    [SerializeField, TextArea(3, 10)] private string[] dialogoLiberacion;

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image flashBlanco;          // para pasar a ReflexionFinal

    [Header("Configuración")]
    [SerializeField] private string escenaDestino = "ReflexionFinal";
    [SerializeField] private string nombreSpawn = "EntradaReflexion";
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private float duracionIluminacion = 3f;
    [SerializeField] private float duracionFlash = 2f;

    private bool secuenciaIniciada = false;
    private Jugador player;

    private void Start()
    {
        player = FindAnyObjectByType<Jugador>();

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (flashBlanco != null) flashBlanco.gameObject.SetActive(false);

        // Estado inicial: oscuro, jaula visible, Nuro libre oculto
        if (fondoOscuro != null) fondoOscuro.SetActive(true);
        if (fondoBrillante != null)
        {
            fondoBrillante.SetActive(true);
            SpriteRenderer sr = fondoBrillante.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(1, 1, 1, 0);
        }
        if (jaulaMascaras != null) jaulaMascaras.SetActive(true);
        if (nuroLibre != null) nuroLibre.SetActive(false);

        // ✅ La secuencia inicia sola al cargar la escena
        IniciarSecuencia();
    }

    public void IniciarSecuencia()
    {
        if (secuenciaIniciada) return;
        secuenciaIniciada = true;
        if (player != null) player.canMove = false;
        StartCoroutine(SecuenciaCompleta());
    }

    private IEnumerator SecuenciaCompleta()
    {
        Debug.Log("✨ Iniciando liberación de Nuro...");

        // 1. La ciudad se ilumina
        yield return StartCoroutine(IluminarCiudad());

        // 2. Sonido + la jaula se rompe y Nuro queda libre
        if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirAbrirCelda();
        if (jaulaMascaras != null) jaulaMascaras.SetActive(false);
        if (nuroLibre != null) nuroLibre.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        // 3. Diálogo de liberación
        yield return StartCoroutine(ReproducirDialogo(dialogoLiberacion));

        // 4. Fundido a blanco → ReflexionFinal
        yield return StartCoroutine(HacerFlashBlanco());
        PlayerPrefs.SetString("UltimoSpawn", nombreSpawn);
        PlayerPrefs.Save();
        SceneManager.LoadScene(escenaDestino);
    }

    private IEnumerator IluminarCiudad()
    {
        if (fondoOscuro == null || fondoBrillante == null) yield break;

        SpriteRenderer srOscuro = fondoOscuro.GetComponent<SpriteRenderer>();
        SpriteRenderer srBrillante = fondoBrillante.GetComponent<SpriteRenderer>();
        if (srOscuro == null || srBrillante == null) yield break;

        float tiempo = 0f;
        while (tiempo < duracionIluminacion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionIluminacion);
            srOscuro.color = new Color(1, 1, 1, Mathf.Lerp(1f, 0f, t));
            srBrillante.color = new Color(1, 1, 1, Mathf.Lerp(0f, 1f, t));
            yield return null;
        }
        fondoOscuro.SetActive(false);
        srBrillante.color = new Color(1, 1, 1, 1);
    }

    private IEnumerator HacerFlashBlanco()
    {
        if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirTransicionLuz();
        if (flashBlanco == null) yield break;

        flashBlanco.gameObject.SetActive(true);
        flashBlanco.color = new Color(1f, 1f, 1f, 0f);
        float tiempo = 0f;
        while (tiempo < duracionFlash)
        {
            tiempo += Time.deltaTime;
            flashBlanco.color = new Color(1f, 1f, 1f, Mathf.Clamp01(tiempo / duracionFlash));
            yield return null;
        }
        flashBlanco.color = new Color(1f, 1f, 1f, 1f);
        yield return new WaitForSeconds(0.5f);
    }

    // ✅ MISMO método de Tavi (color de golpe + animación + skip)
    private IEnumerator ReproducirDialogo(string[] lineas)
    {
        if (dialoguePanel == null || dialogueText == null) yield break;
        dialoguePanel.SetActive(true);

        foreach (string linea in lineas)
        {
            string hablante = "";
            string texto = linea;
            if (linea.Contains(":"))
            {
                int i = linea.IndexOf(":");
                hablante = linea.Substring(0, i).Trim();
                texto = linea.Substring(i + 1).Trim();
            }

            string color = "#FFFFFF";
            if (hablante.ToUpper() == "NOVA") color = "#B388FF";
            if (hablante.ToUpper() == "NURO") color = "#4FC3F7"; // azul claro para Nuro

            string prefijo = "";
            if (!string.IsNullOrEmpty(hablante))
                prefijo = $"<color={color}><b>{hablante}:</b></color> ";
            dialogueText.text = prefijo;

            foreach (char letra in texto)
            {
                dialogueText.text += letra;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }

            bool avanzo = false;
            while (!avanzo)
            {
                if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)) avanzo = true;
                if (Input.GetKeyDown(KeyCode.S)) { dialoguePanel.SetActive(false); yield break; }
                yield return null;
            }
        }
        dialoguePanel.SetActive(false);
    }
}