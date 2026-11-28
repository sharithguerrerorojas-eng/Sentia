using UnityEngine;

public class ControladorSFX : MonoBehaviour
{
    public static ControladorSFX Instance;
    
    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip clickMenu;
    [SerializeField] private AudioClip abrirPuerta;
    [SerializeField] private AudioClip recolectarCristal;
    [SerializeField] private AudioClip recolectarOrbe;
    [SerializeField] private AudioClip pasoNova;
    [SerializeField] private AudioClip saltoNova;
    [SerializeField] private AudioClip insigniaDesbloqueada;
    [SerializeField] private AudioClip completarCapitulo;
    [SerializeField] private AudioClip transicionLuz;   
    [SerializeField] private AudioClip AbrirCelda;
    
    [SerializeField] private float volumenSFX = 0.7f;
    
    [SerializeField] private AudioSource audioSource;
    
    // ✅ NUEVO: AudioSource dedicado SOLO para pasos (evita superposición)
    private AudioSource pasoSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            audioSource = GetComponent<AudioSource>();
            
            if (audioSource == null)
            {
                Debug.LogError("❌ No se encontró AudioSource en AudioManager.");
                return;
            }
            
            // ✅ Configurar AudioSource principal (sin clip, sin loop, sin playOnAwake)
            audioSource.clip = null;
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.volume = volumenSFX;
            
            // ✅ Crear AudioSource DEDICADO para pasos
            pasoSource = gameObject.AddComponent<AudioSource>();
            pasoSource.clip = pasoNova;
            pasoSource.loop = false;
            pasoSource.playOnAwake = false;
            pasoSource.volume = volumenSFX;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReproducirClickMenu()
    {
        if (clickMenu != null && audioSource != null)
            audioSource.PlayOneShot(clickMenu);
    }

    public void ReproducirAbrirPuerta()
    {
        if (abrirPuerta != null && audioSource != null)
            audioSource.PlayOneShot(abrirPuerta);
    }

    public void ReproducirRecolectarCristal()
    {
        if (recolectarCristal != null && audioSource != null)
            audioSource.PlayOneShot(recolectarCristal);
    }

    public void ReproducirRecolectarOrbe()
    {
        if (recolectarOrbe != null && audioSource != null)
            audioSource.PlayOneShot(recolectarOrbe);
    }

    public void ReproducirPasoNova()
    {
        if (pasoNova != null && audioSource != null)
        {
            // PlayOneShot garantiza que no se cortará ni se hará loop infinito
            audioSource.PlayOneShot(pasoNova, 1f); 
        }
    }

    public void ReproducirSaltoNova()
    {
        if (saltoNova != null && audioSource != null)
            audioSource.PlayOneShot(saltoNova);
    }

    public void ReproducirInsigniaDesbloqueada()
    {
        if (insigniaDesbloqueada != null && audioSource != null)
            audioSource.PlayOneShot(insigniaDesbloqueada);
    }

    public void ReproducirCompletarCapitulo()
    {
        if (completarCapitulo != null && audioSource != null)
            audioSource.PlayOneShot(completarCapitulo);
    }

    public void CambiarVolumenSFX(float volumen)
    {
        volumenSFX = volumen;
        if (audioSource != null) audioSource.volume = volumen;
        if (pasoSource != null) pasoSource.volume = volumen;
        PlayerPrefs.SetFloat("VolumenSFX", volumen);
        PlayerPrefs.Save();
    }

    public void ReproducirTransicionLuz()
    {
        if (transicionLuz != null && audioSource != null)
            audioSource.PlayOneShot(transicionLuz);
    }

    public void ReproducirAbrirCelda()
    {
        if (AbrirCelda != null && audioSource != null)
            audioSource.PlayOneShot(AbrirCelda);
    }
}