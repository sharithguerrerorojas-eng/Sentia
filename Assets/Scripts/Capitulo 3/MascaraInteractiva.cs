using UnityEngine;
using TMPro;

public class MascaraInteractiva : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private string idMascara;
    [SerializeField] private string fraseNegativa;
    [SerializeField] private KeyCode teclaRecolectar = KeyCode.E;

    [Header("UI")]
    [SerializeField] private GameObject panelUI;
    [SerializeField] private TMP_Text textoFrase;

    private bool estaCerca = false;
    private bool recolectada = false;

    private void Start()
    {
        if (panelUI != null) panelUI.SetActive(false);
    }

    private void Update()
    {
        // ✅ Solo reacciona a E si el jugador está cerca y no fue recolectada
        if (!estaCerca || recolectada) return;

        if (Input.GetKeyDown(teclaRecolectar))
        {
            Recolectar();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !recolectada)
        {
            estaCerca = true;
            if (panelUI != null)
            {
                panelUI.SetActive(true);
                if (textoFrase != null)
                    textoFrase.text = fraseNegativa;
            }
            Debug.Log($"👁️ Cerca de máscara: {idMascara}");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            estaCerca = false;
            if (panelUI != null) panelUI.SetActive(false);
        }
    }

    public void Recolectar()
    {
        if (recolectada) return;
        recolectada = true;

        int mascaras = PlayerPrefs.GetInt("MascarasRecolectadas", 0);
        mascaras++;
        PlayerPrefs.SetInt("MascarasRecolectadas", mascaras);
        PlayerPrefs.Save();

        Debug.Log($"🎭 Máscara recolectada: {idMascara}. Total: {mascaras}/9");

        if (ContadorMascaras.Instance != null)
            ContadorMascaras.Instance.ActualizarContador(mascaras);

        if (panelUI != null) panelUI.SetActive(false);

        StartCoroutine(RomperMascara());
    }

    private System.Collections.IEnumerator RomperMascara()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            float tiempo = 0f;
            Vector3 escalaInicial = transform.localScale;
            while (tiempo < 1f)
            {
                tiempo += Time.deltaTime;
                float t = tiempo / 1f;
                sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, t));
                transform.localScale = Vector3.Lerp(escalaInicial, escalaInicial * 1.5f, t);
                yield return null;
            }
        }
        gameObject.SetActive(false);
    }
}