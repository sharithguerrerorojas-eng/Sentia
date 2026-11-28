using UnityEngine;

public class CristalLuz : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Buscar el controlador del contador en la escena
            ControladorContador controlador = FindAnyObjectByType<ControladorContador>();
            
            if (controlador != null)
            {
                controlador.SumarCristal();
            }
            else
            {
                Debug.LogError("❌ No se encontró ControladorContador en la escena");
            }
            
            if (ControladorSFX.Instance != null)
            {
                ControladorSFX.Instance.ReproducirRecolectarCristal();
            }

            Destroy(gameObject);
        }
    }
}