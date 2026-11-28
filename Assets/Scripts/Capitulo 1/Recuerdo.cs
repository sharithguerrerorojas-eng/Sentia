using UnityEngine;

public class Recuerdo : MonoBehaviour
{
    [Header("Datos del Recuerdo")]
    public int idRecuerdo;
    public string descripcionRecuerdo;
    public Sprite imagenRecuerdo; // ¡Arrastra aquí la imagen generada por IA!

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos que quien toca el orbe sea Nova (el Player)
        if (collision.CompareTag("Player"))
        {
            if (ControladorSFX.Instance != null)
            ControladorSFX.Instance.ReproducirRecolectarOrbe();
            
            // Avisamos al AlbumManager que recogimos este recuerdo, pasándole SOLO la imagen
            if (AlbumManager.Instance != null)
            {
                AlbumManager.Instance.AgregarRecuerdo(imagenRecuerdo);
            }
            else
            {
                Debug.LogError("No se encontró el AlbumManager en la escena.");
            }
            
            // Destruimos el orbe del escenario
            Destroy(gameObject);
        }
    }
}