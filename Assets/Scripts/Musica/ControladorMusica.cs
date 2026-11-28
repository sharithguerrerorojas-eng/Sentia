using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ControladorMusica : MonoBehaviour
{
    public static ControladorMusica Instance;
    
    [Header("Música por escena")]
    [SerializeField] private AudioClip menuPrincipal;
    [SerializeField] private AudioClip jardinAlegría;
    [SerializeField] private AudioClip interiorChoza;
    [SerializeField] private AudioClip islaFaroInteriorFaro;
    [SerializeField] private AudioClip minijuegoFaro;
    [SerializeField] private AudioClip encuentroTavi;
    [SerializeField] private AudioClip ciudadOscura;         
    [SerializeField] private AudioClip minijuegoMascaras;    
    [SerializeField] private AudioClip ciudadIluminada;  

    [Header("Configuración")]
    [SerializeField] private float volumenMusica = 0.5f;
    [SerializeField] private float fadeDuration = 1.5f;
    
    private AudioSource audioSource;
    private AudioClip clipActual;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.playOnAwake = false;
            }
            
            audioSource.volume = volumenMusica;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        CambiarMusicaSegunEscena();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CambiarMusicaSegunEscena();
    }

    private void CambiarMusicaSegunEscena()
    {
        string nombreEscena = SceneManager.GetActiveScene().name;
        AudioClip nuevaMusica = ObtenerMusicaPorEscena(nombreEscena);
        
        if (nuevaMusica != null && nuevaMusica != clipActual)
        {
            StartCoroutine(FadeMusica(nuevaMusica));
        }
    }

    private AudioClip ObtenerMusicaPorEscena(string nombre)
    {
        switch (nombre)
        {
            // Menú principal
            case "MainMenu":
                return menuPrincipal;
            
            // Jardín de la Alegría (todas las escenas del capítulo 1)
            case "Inicio":
            case "GameScene":
            case "GameScene2":
            case "Capitulo1_Nostalgia":
                return jardinAlegría;
            
            // Interior de la choza de Korn
            case "InteriorChoza":
            case "InteriorChoza 2":
                return interiorChoza;
            
            // Isla del faro y sus interiores (capítulo 2)
            case "PuenteEntreIslas":
            case "IslaFaro":
            case "InteriorFaro":
            case "CimaFaro":
            case "MitadFaro":
                return islaFaroInteriorFaro;
            
            // Minijuego del faro (plataformas)
            case "MinijuegoFaro":
                return minijuegoFaro;
            
            // Encuentro final con Tavi
            case "EncuentroTavi":
                return encuentroTavi;

            case "EntradaCiudadMascaras":
            case "EncuentroSombraRechazo":
                return ciudadOscura;
                
            case "MinijuegoMascaras_1":
            case "MinijuegoMascaras_2":
                return minijuegoMascaras;
                
            case "LiberacionNuro":
            case "ReflexionFinal":
                return ciudadIluminada;
            
            default:
                Debug.LogWarning($"⚠️ No hay música asignada para: {nombre}");
                return null;
        }
    }

    private IEnumerator FadeMusica(AudioClip nuevaMusica)
    {
        // Fade out
        float tiempo = 0f;
        float volumenInicial = audioSource.volume;
        
        while (tiempo < fadeDuration)
        {
            tiempo += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(volumenInicial, 0f, tiempo / fadeDuration);
            yield return null;
        }
        
        // Cambiar clip y fade in
        audioSource.clip = nuevaMusica;
        audioSource.Play();
        clipActual = nuevaMusica;
        
        tiempo = 0f;
        while (tiempo < fadeDuration)
        {
            tiempo += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, volumenMusica, tiempo / fadeDuration);
            yield return null;
        }
        
        audioSource.volume = volumenMusica;
        Debug.Log($"🎵 Música cambiada a: {nuevaMusica.name}");
    }

    public void CambiarVolumen(float volumen)
    {
        volumenMusica = volumen;
        if (audioSource != null)
            audioSource.volume = volumen;
        PlayerPrefs.SetFloat("VolumenMusica", volumen);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}