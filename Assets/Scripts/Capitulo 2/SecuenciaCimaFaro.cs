using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SecuenciaCimaFaro : MonoBehaviour
{
    [Header("Diálogos")]
    [SerializeField, TextArea(3, 10)] private string[] dialogoDescubrimiento;
    [SerializeField, TextArea(3, 10)] private string[] dialogoDespedida;

    [Header("UI Diálogo")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("UI Flash")]
    [SerializeField] private Image flashBlanco;

    [Header("🏆 UI Insignia")]
    [SerializeField] private GameObject panelInsignia;
    [SerializeField] private Image imagenInsignia;
    [SerializeField] private TMP_Text textoNombreInsignia;
    [SerializeField] private TMP_Text textoMensajeInsignia;

    [Header("Configuración")]
    [SerializeField] private string idInsignia = "frustracion";
    [SerializeField] private string escenaDestino = "EntradaCiudadMascaras"; // Verifica que este nombre sea exacto
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private float duracionFlash = 2f;
    [SerializeField] private float tiempoEspera = 3f;

    private bool secuenciaIniciada = false;
    private Jugador player;

    private void Start()
    {
        player = FindAnyObjectByType<Jugador>();
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (flashBlanco != null) flashBlanco.gameObject.SetActive(false);
        if (panelInsignia != null) panelInsignia.SetActive(false);
    }

    public void IniciarSecuenciaCimaFaro()
    {
        if (secuenciaIniciada) return;
        secuenciaIniciada = true;
        if (player != null) player.canMove = false;
        
        Debug.Log("🚀 [INICIO] Se ha llamado a IniciarSecuenciaCimaFaro()");
        StartCoroutine(SecuenciaCompleta());
    }

    private IEnumerator SecuenciaCompleta()
    {
        Debug.Log("🔹 PASO 1: Iniciando secuencia del faro...");
        Time.timeScale = 1f; // Forzar que el tiempo NO esté pausado

        yield return StartCoroutine(ReproducirDialogo(dialogoDescubrimiento));
        Debug.Log("🔹 PASO 2: Primer diálogo terminado.");
        
        yield return StartCoroutine(ReproducirDialogo(dialogoDespedida));
        Debug.Log("🔹 PASO 3: Segundo diálogo terminado.");

        yield return StartCoroutine(MostrarInsignia());
        Debug.Log($"🔹 PASO 4: Insignia mostrada. Esperando {tiempoEspera} segundos...");
        
        yield return new WaitForSeconds(tiempoEspera);

        Debug.Log("🔹 PASO 5: Espera terminada. Iniciando flash...");
        if (panelInsignia != null) panelInsignia.SetActive(false);

        yield return StartCoroutine(HacerFlashBlanco());
        
        Debug.Log($"🔹 PASO 6: Cargando escena '{escenaDestino}'...");
        SceneManager.LoadScene(escenaDestino);
    }

    private IEnumerator MostrarInsignia()
    {
        if (LibroInsignias.Instance != null && !string.IsNullOrEmpty(idInsignia))
        {
            LibroInsignias.Instance.DesbloquearInsignia(idInsignia);
        }
        PlayerPrefs.SetInt("CompletoCapitulo2", 1);
        PlayerPrefs.Save();

        if (LibroInsignias.Instance != null)
        {
            foreach (Insignia ins in LibroInsignias.Instance.todasLasInsignias)
            {
                if (ins.id == idInsignia)
                {
                    if (imagenInsignia != null) imagenInsignia.sprite = ins.imagen;
                    if (textoNombreInsignia != null) textoNombreInsignia.text = ins.nombre;
                    if (textoMensajeInsignia != null)
                        textoMensajeInsignia.text = "Continuando...";
                    break;
                }
            }
        }

        if (panelInsignia != null)
        {
            panelInsignia.SetActive(true);
        }
        yield return null;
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
            if (hablante.ToUpper() == "TAVI") color = "#FFB74D";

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