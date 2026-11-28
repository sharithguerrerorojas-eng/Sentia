using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Header("Identificación")]
    [Tooltip("Nombre único de este punto de aparición (ej: 'Inicio', 'SalidaChoza', 'PuenteInicio')")]
    [SerializeField] private string nombreSpawn;
    
    [Tooltip("Si es el punto de aparición por defecto de esta escena")]
    [SerializeField] private bool esPorDefecto = false;

    public string NombreSpawn => nombreSpawn;
    public bool EsPorDefecto => esPorDefecto;
    public Vector3 Posicion => transform.position;

    // ✅ Registrar este spawn point al cargar la escena
    private void Awake()
    {
        SpawnManager.RegistrarSpawn(this);
    }

    private void OnDestroy()
    {
        SpawnManager.DesregistrarSpawn(this);
    }

    // Dibujar el punto en la vista Scene para identificarlo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = esPorDefecto ? Color.green : Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}