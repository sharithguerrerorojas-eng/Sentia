using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class VolverAInteriorChoza : MonoBehaviour
{
    [Header("Configuración")]
    public float tiempoEspera = 4f;
    public string nombreEscenaSiguiente = "InteriorChoza 2";
    
    private void Start()
    {
        Debug.Log($"⏳ Esperando {tiempoEspera} segundos antes de volver a {nombreEscenaSiguiente}...");
        StartCoroutine(VolverDespuesDeUnTiempo());
    }
    
    private IEnumerator VolverDespuesDeUnTiempo()
    {
        yield return new WaitForSeconds(tiempoEspera);
        
        Debug.Log($"🔄 Cargando escena: {nombreEscenaSiguiente}");
        SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}