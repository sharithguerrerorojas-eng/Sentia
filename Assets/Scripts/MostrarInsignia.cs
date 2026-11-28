using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MostrarInsignia : MonoBehaviour
{
    [Header("Insignia a desbloquear")]
    [SerializeField] private string idInsignia = "";

    [Header("🔓 Liberación (OPCIONAL)")]
    [SerializeField] private GameObject jaula;
    [SerializeField] private GameObject personajeLibre;
    [SerializeField] private float duracionRomperJaula = 1.5f;

    [Header("UI")]
    [SerializeField] private GameObject panelInsignia;
    [SerializeField] private Image imagenInsignia;
    [SerializeField] private TMP_Text textoNombre;
    [SerializeField] private TMP_Text textoMensaje;

    [Header("⏱️ Configuración")]
    [SerializeField] private float tiempoEspera = 3f;

    private bool yaActivo = false;

    private void Start()
    {
        if (panelInsignia != null) panelInsignia.SetActive(false);
        if (jaula != null) jaula.SetActive(true);
        if (personajeLibre != null) personajeLibre.SetActive(false);
    }

    public void ActivarYMostrar()
    {
        if (yaActivo) return;
        yaActivo = true;
        StartCoroutine(ProcesoAutomatico());
    }

    private IEnumerator ProcesoAutomatico()
    {
        Debug.Log($"🏆 Iniciando proceso para insignia: {idInsignia}");

        // 1. Romper jaula (si hay una asignada)
        if (jaula != null)
        {
            yield return StartCoroutine(RomperJaulaYLiberar());
        }

        // 2. Desbloquear y guardar
        if (LibroInsignias.Instance != null && !string.IsNullOrEmpty(idInsignia))
        {
            LibroInsignias.Instance.DesbloquearInsignia(idInsignia);
        }

        // ✅ 2.1 GUARDAR PROGRESO (con flag de salida de choza)
        if (idInsignia == "nostalgia")
        {
            PlayerPrefs.SetInt("CompletoCapitulo1", 1);
            PlayerPrefs.SetInt("CompletoInterior", 1);
            PlayerPrefs.SetInt("AcaboDeSalirChoza", 1);  // ← NUEVA: dispara el flash al volver a GameScene2
        }
        else if (idInsignia == "frustracion") PlayerPrefs.SetInt("CompletoCapitulo2", 1);
        else if (idInsignia == "rechazo") PlayerPrefs.SetInt("CompletoCapitulo3", 1);
        PlayerPrefs.Save();

        // 3. Mostrar la insignia
        if (LibroInsignias.Instance != null)
        {
            foreach (Insignia ins in LibroInsignias.Instance.todasLasInsignias)
            {
                if (ins.id == idInsignia)
                {
                    if (imagenInsignia != null) imagenInsignia.sprite = ins.imagen;
                    if (textoNombre != null) textoNombre.text = ins.nombre;
                    if (textoMensaje != null) textoMensaje.text = "Continuando...";
                    break;
                }
            }
        }

        if (panelInsignia != null)
        {
            panelInsignia.SetActive(true);
            Debug.Log("🏆 Panel de insignia visible");
        }

        // 4. Esperar 3 segundos
        yield return new WaitForSeconds(tiempoEspera);

        // 5. ✅ DECIDIR QUÉ HACER SEGÚN EL CAPÍTULO
        if (idInsignia == "rechazo")
        {
            // Capítulo 3: Ir al menú
            Debug.Log("🔙 Capítulo 3 terminado. Volviendo al Menú Principal...");
            SceneManager.LoadScene("MainMenu");
        }
        else if (idInsignia == "nostalgia")
        {
            // Capítulo 1: SOLO ocultar el panel, NO recargar escena
            // Así Korn queda libre y Nova puede salir de la choza
            Debug.Log("✅ Capítulo 1: Insignia mostrada. Korn libre. Nova puede salir.");
            if (panelInsignia != null)
            {
                panelInsignia.SetActive(false);
            }
            // NO recargamos la escena. El jugador sigue aquí con Korn libre.
        }
        else
        {
            // Capítulo 2: Ir a la siguiente escena (si aplica)
            Debug.Log("🔄 Capítulo 2 terminado.");
        }
    }

    private IEnumerator RomperJaulaYLiberar()
    {
        if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirAbrirCelda();

        SpriteRenderer sr = jaula.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Vector3 scaleInicial = jaula.transform.localScale;
            Vector3 scaleFinal = scaleInicial * 1.5f;
            Color original = sr.color;
            float tiempo = 0f;

            while (tiempo < duracionRomperJaula)
            {
                tiempo += Time.deltaTime;
                float t = tiempo / duracionRomperJaula;
                sr.color = new Color(original.r, original.g, original.b, Mathf.Lerp(1f, 0f, t));
                jaula.transform.localScale = Vector3.Lerp(scaleInicial, scaleFinal, t);
                yield return null;
            }
            sr.enabled = false;
        }

        jaula.SetActive(false);
        if (personajeLibre != null) personajeLibre.SetActive(true);
        yield return new WaitForSeconds(0.5f);
    }
}