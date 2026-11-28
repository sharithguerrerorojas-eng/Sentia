using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TransicionEscena : MonoBehaviour
{
    public static TransicionEscena Instance;
    
    [Header("Panel de transición")]
    [SerializeField] private GameObject panelTransicion;
    [SerializeField] private float duracionFade = 1f;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator CargarEscenaConFade(string nombreEscena, string nombreSpawn)
    {
        // ✅ Solicitar el spawn ANTES de cargar la escena
        SpawnManager.SolicitarSpawn(nombreSpawn);
        
        // 1. Fade a negro
        yield return StartCoroutine(FadeIn());
        
        // 2. Cargar escena
        SceneManager.LoadScene(nombreEscena);
        
        // 3. Esperar a que cargue
        yield return new WaitForSeconds(0.3f);
        
        // 4. Fade desde negro
        yield return StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        if (panelTransicion == null) yield break;
        
        CanvasGroup cg = panelTransicion.GetComponent<CanvasGroup>();
        if (cg == null) yield break;
        
        float tiempo = 0f;
        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
            yield return null;
        }
        cg.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        if (panelTransicion == null) yield break;
        
        CanvasGroup cg = panelTransicion.GetComponent<CanvasGroup>();
        if (cg == null) yield break;
        
        float tiempo = 0f;
        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            yield return null;
        }
        cg.alpha = 0f;
    }
}