using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CambioEscena : MonoBehaviour
{
    [SerializeField] private string nombreEscenaSiguiente;
    
    [Tooltip("Nombre del SpawnPoint en la escena destino (ej: 'EntradaJardin')")]
    [SerializeField] private string nombreSpawnDestino;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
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