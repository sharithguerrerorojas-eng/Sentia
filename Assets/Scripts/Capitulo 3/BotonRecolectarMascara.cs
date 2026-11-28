using UnityEngine;

public class BotonRecolectarMascara : MonoBehaviour
{
    [SerializeField] private MascaraInteractiva mascara;

    private void Update()
    {
        if (mascara != null && Input.GetKeyDown(KeyCode.E))
        {
            mascara.Recolectar();
        }
    }
}