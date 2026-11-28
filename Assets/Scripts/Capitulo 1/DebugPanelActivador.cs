using UnityEngine;

public class DebugPanelActivador : MonoBehaviour
{
    public GameObject panelAObservar;
    
    private bool estadoAnterior;
    
    private void Start()
    {
        if (panelAObservar != null)
        {
            estadoAnterior = panelAObservar.activeSelf;
        }
    }
    
    private void Update()
    {
        if (panelAObservar != null)
        {
            bool estadoActual = panelAObservar.activeSelf;
            
            if (estadoActual != estadoAnterior)
            {
                Debug.Log($"⚠️ [CAMBIO DETECTADO] Panel '{panelAObservar.name}' cambió de {estadoAnterior} a {estadoActual}");
                Debug.Log($"📍 Stack trace: {new System.Diagnostics.StackTrace().ToString()}");
                estadoAnterior = estadoActual;
            }
        }
    }
}