using UnityEngine;
using System.Collections;

public class SecuenciaFinalPlaza : MonoBehaviour
{
    [SerializeField] private GameObject fondoOscuro;
    [SerializeField] private GameObject fondoBrillante;
    [SerializeField] private GameObject nuroAtrapado;
    [SerializeField] private GameObject nuroLibre;
    
    private void Start()
    {
        if (fondoOscuro != null) fondoOscuro.SetActive(true);
        if (fondoBrillante != null) fondoBrillante.SetActive(false);
        if (nuroAtrapado != null) nuroAtrapado.SetActive(true);
        if (nuroLibre != null) nuroLibre.SetActive(false);
    }
    
    public void IniciarSecuencia()
    {
        StartCoroutine(SecuenciaIluminacion());
    }
    
    private IEnumerator SecuenciaIluminacion()
    {
        Debug.Log("✨ La plaza se ilumina...");
        
        // Nuro se libera
        if (nuroAtrapado != null) nuroAtrapado.SetActive(false);
        if (nuroLibre != null) nuroLibre.SetActive(true);
        
        // Fade del fondo
        if (fondoOscuro != null && fondoBrillante != null)
        {
            SpriteRenderer srOscuro = fondoOscuro.GetComponent<SpriteRenderer>();
            SpriteRenderer srBrillante = fondoBrillante.GetComponent<SpriteRenderer>();
            
            if (srOscuro != null && srBrillante != null)
            {
                float tiempo = 0f;
                srBrillante.color = new Color(1f, 1f, 1f, 0f);
                fondoBrillante.SetActive(true);
                
                while (tiempo < 3f)
                {
                    tiempo += Time.deltaTime;
                    float t = tiempo / 3f;
                    srOscuro.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, t));
                    srBrillante.color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 1f, t));
                    yield return null;
                }
                
                fondoOscuro.SetActive(false);
            }
        }
        
        Debug.Log("✅ Plaza iluminada. Nuro liberado.");
    }
}