using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CambioEscenaSalida : MonoBehaviour
{
    public string nombreEscenaSiguiente;
    
    [Tooltip("Nombre del SpawnPoint en la escena destino (ej: 'SalidaChoza')")]
    [SerializeField] private string nombreSpawnDestino;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerPrefs.SetInt("CompletoInterior", 1);
            PlayerPrefs.Save();
            
            if (TransicionEscena.Instance != null)
            {
                StartCoroutine(TransicionEscena.Instance.CargarEscenaConFade(nombreEscenaSiguiente, nombreSpawnDestino));
            }
            else
            {
                SceneManager.LoadScene(nombreEscenaSiguiente);
            }
        }
    }
}