using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AlbumManager : MonoBehaviour
{
    public static AlbumManager Instance;
    
    [Header("Configuración")]
    public int totalRecuerdos = 5;
    public GameObject panelAlbum;
    public GameObject imagenRecuerdoPrefab;
    public Transform contenedorRecuerdos;
    
    [Header("UI")]
    public TMPro.TextMeshProUGUI textoProgreso;
    public GameObject panelVictoria;
    
    private int recuerdosActuales = 0;
    private GameObject imagenActual; // Para rastrear la imagen mostrada
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        if (panelAlbum != null) panelAlbum.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
    }
    
    public void AgregarRecuerdo(Sprite imagenRecuerdo)
    {
        recuerdosActuales++;
        
        // 1. Actualizar texto de progreso
        if (textoProgreso != null)
        {
            textoProgreso.text = "Recuerdos: " + recuerdosActuales + "/" + totalRecuerdos;
        }
        
        // 2. Eliminar la imagen anterior si existe
        if (imagenActual != null)
        {
            Destroy(imagenActual);
        }
        
        // 3. Crear la nueva imagen
        if (imagenRecuerdoPrefab != null && contenedorRecuerdos != null && imagenRecuerdo != null)
        {
            imagenActual = Instantiate(imagenRecuerdoPrefab, contenedorRecuerdos);
            Image imgComponent = imagenActual.GetComponent<Image>();
            
            if (imgComponent != null)
            {
                imgComponent.sprite = imagenRecuerdo;
                imgComponent.color = Color.white;
                
                // Forzar tamaño correcto
                RectTransform rectTransform = imagenActual.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.sizeDelta = new Vector2(600, 400);
                    rectTransform.localScale = Vector3.one;
                }
            }
        }
        
        // 4. Mostrar el panel del álbum temporalmente
        StartCoroutine(MostrarAlbumTemporal());
        
        // 5. Verificar si completó
        if (recuerdosActuales >= totalRecuerdos)
        {
            StartCoroutine(GanarCapitulo());
        }
    }
    
    private IEnumerator MostrarAlbumTemporal()
    {
        if (panelAlbum != null)
        {
            panelAlbum.SetActive(true);
            yield return new WaitForSeconds(2f);
            panelAlbum.SetActive(false);
        }
    }
    
    private IEnumerator GanarCapitulo()
    {
        yield return new WaitForSeconds(2.5f);
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }
    }
    
    public void ToggleAlbum()
    {
        if (panelAlbum != null)
        {
            panelAlbum.SetActive(!panelAlbum.activeSelf);
        }
    }
}