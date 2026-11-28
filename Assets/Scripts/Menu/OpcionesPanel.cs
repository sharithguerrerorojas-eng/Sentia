using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpcionesPanel : MonoBehaviour
{
    [Header("Sub-paneles")]
    [SerializeField] private GameObject subPanelComoJugar;
    [SerializeField] private GameObject subPanelControles;
    [SerializeField] private GameObject subPanelAudio;
    [SerializeField] private GameObject subPanelAcercaDe;
    
    [Header("Sliders de Audio")]
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderEfectos;
    [SerializeField] private Button btnSilenciar;
    
    private bool audioActivado = true;
    private float volumenMusica = 0.7f;
    private float volumenEfectos = 0.7f;

    private void Start()
    {
        // Cargar valores guardados
        volumenMusica = PlayerPrefs.GetFloat("VolumenMusica", 0.7f);
        volumenEfectos = PlayerPrefs.GetFloat("VolumenEfectos", 0.7f);
        
        if (sliderMusica != null) sliderMusica.value = volumenMusica;
        if (sliderEfectos != null) sliderEfectos.value = volumenEfectos;
        
        // Configurar listeners
        if (sliderMusica != null)
            sliderMusica.onValueChanged.AddListener(CambiarVolumenMusica);
        if (sliderEfectos != null)
            sliderEfectos.onValueChanged.AddListener(CambiarVolumenEfectos);
        if (btnSilenciar != null)
            btnSilenciar.onClick.AddListener(ToggleSilenciar);
        if (sliderMusica != null)
        {
            sliderMusica.value = PlayerPrefs.GetFloat("VolumenMusica", 0.5f);
            sliderMusica.onValueChanged.AddListener(v => 
            {
                if (ControladorMusica.Instance != null)
                    ControladorMusica.Instance.CambiarVolumen(v);
            });
        }
        
        if (sliderEfectos != null)
        {
            sliderEfectos.value = PlayerPrefs.GetFloat("VolumenSFX", 0.7f);
            sliderEfectos.onValueChanged.AddListener(v => 
            {
                if (ControladorSFX.Instance != null)
                    ControladorSFX.Instance.CambiarVolumenSFX(v);
            });
        }
        
        // Cerrar todos los sub-paneles al iniciar
        CerrarTodosLosSubPaneles();
    }

    // ✅ ABRIR SUB-PANELES
    public void AbrirComoJugar()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        CerrarTodosLosSubPaneles();
        if (subPanelComoJugar != null) subPanelComoJugar.SetActive(true);
    }

    public void AbrirControles()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        CerrarTodosLosSubPaneles();
        if (subPanelControles != null) subPanelControles.SetActive(true);
    }

    public void AbrirAudio()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR

        CerrarTodosLosSubPaneles();
        if (subPanelAudio != null) subPanelAudio.SetActive(true);
    }

    public void AbrirAcercaDe()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        
        CerrarTodosLosSubPaneles();
        if (subPanelAcercaDe != null) subPanelAcercaDe.SetActive(true);
    }

    // ✅ CERRAR SUB-PANELES
    public void CerrarComoJugar()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        if (subPanelComoJugar != null) subPanelComoJugar.SetActive(false);
    }

    public void CerrarControles()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        if (subPanelControles != null) subPanelControles.SetActive(false);
    }

    public void CerrarAudio()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        if (subPanelAudio != null) subPanelAudio.SetActive(false);
    }

    public void CerrarAcercaDe()
    {
        if (ControladorSFX.Instance != null) ControladorSFX.Instance.ReproducirClickMenu(); // ✅ AGREGAR
        if (subPanelAcercaDe != null) subPanelAcercaDe.SetActive(false);
    }

    // ✅ CONTROL DE AUDIO
    private void CambiarVolumenMusica(float volumen)
    {
        volumenMusica = volumen;
        PlayerPrefs.SetFloat("VolumenMusica", volumen);
        PlayerPrefs.Save();
        Debug.Log($"🎵 Volumen música: {volumen}");
    }

    private void CambiarVolumenEfectos(float volumen)
    {
        volumenEfectos = volumen;
        PlayerPrefs.SetFloat("VolumenEfectos", volumen);
        PlayerPrefs.Save();
        Debug.Log($"🔊 Volumen efectos: {volumen}");
    }

    private void ToggleSilenciar()
    {
        audioActivado = !audioActivado;
        
        if (audioActivado)
        {
            AudioListener.volume = 1f;
            Debug.Log("🔊 Audio activado");
        }
        else
        {
            AudioListener.volume = 0f;
            Debug.Log("🔇 Audio silenciado");
        }
    }

    private void CerrarTodosLosSubPaneles()
    {
        if (subPanelComoJugar != null) subPanelComoJugar.SetActive(false);
        if (subPanelControles != null) subPanelControles.SetActive(false);
        if (subPanelAudio != null) subPanelAudio.SetActive(false);
        if (subPanelAcercaDe != null) subPanelAcercaDe.SetActive(false);
    }
}