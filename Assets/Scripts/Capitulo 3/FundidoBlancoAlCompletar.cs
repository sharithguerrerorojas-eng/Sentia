using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class FundidoBlancoAlCompletar : MonoBehaviour
{
    [Header("UI (Flash)")]
    [SerializeField] private Image flashBlanco;

    [Header("Configuración")]
    [SerializeField] private string escenaDestino = "LiberacionNuro";
    [SerializeField] private string nombreSpawn = "EntradaLiberacion";
    [SerializeField] private float duracionFlash = 2f;
    [SerializeField] private int totalMascaras = 9;

    private bool yaDisparado = false;
    private int ultimoValor = 0; // ✅ Guarda el valor del frame anterior

    private void Start()
    {
        if (flashBlanco != null)
            flashBlanco.gameObject.SetActive(false);

        // ✅ Solo memorizamos el valor, NO disparamos nada aquí
        ultimoValor = PlayerPrefs.GetInt("MascarasRecolectadas", 0);
    }

    private void Update()
    {
        if (yaDisparado) return;

        int mascaras = PlayerPrefs.GetInt("MascarasRecolectadas", 0);

        // ✅ Solo dispara si el contador CRUZÓ el umbral 9 desde abajo
        // (así un valor viejo de 9 al entrar NO dispara el flash)
        if (mascaras >= totalMascaras && ultimoValor < totalMascaras)
        {
            yaDisparado = true;
            Debug.Log("✨ El contador llegó a 9/9. Iniciando fundido a blanco...");
            StartCoroutine(HacerFlashBlanco());
        }

        ultimoValor = mascaras;
    }

    private IEnumerator HacerFlashBlanco()
    {
        // ✅ Sonido de transición
        if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirTransicionLuz();

        if (flashBlanco == null) yield break;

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

        PlayerPrefs.SetString("UltimoSpawn", nombreSpawn);
        PlayerPrefs.Save();
        SceneManager.LoadScene(escenaDestino);
    }
}