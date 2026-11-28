using UnityEngine;

public class ActivarTransicionAlSalir : MonoBehaviour
{
    private void Start()
    {
        // Verificar si Nova ya completó el interior
        bool completoInterior = PlayerPrefs.GetInt("CompletoInterior", 0) == 1;
        
        if (completoInterior)
        {
            Debug.Log("🌟 Nova ya completó el interior. Activando transición de luz...");
            
            // Buscar el TransicionManager y activar la transición
            TransicionIluminacion transicion = FindObjectOfType<TransicionIluminacion>();
            if (transicion != null)
            {
                transicion.IniciarTransicion();
            }
        }
        else
        {
            Debug.Log("🌑 Primera vez en el exterior. Mantener oscuro.");
        }
    }
}