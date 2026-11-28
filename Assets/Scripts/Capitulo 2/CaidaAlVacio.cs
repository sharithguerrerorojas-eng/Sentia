using UnityEngine;
using UnityEngine.SceneManagement;

public class CaidaAlVacio : MonoBehaviour
{
    [SerializeField] private float limiteY = -10f;
    [SerializeField] private string escenaDestino = "MinijuegoFaro";

    private void Update()
    {
        if (transform.position.y < limiteY)
        {
            Debug.Log($"💀 Nova cayó (Y={transform.position.y:F1}). Reiniciando...");
            PlayerPrefs.SetInt("CristalesRecolectados", 0);
            PlayerPrefs.Save();
            SceneManager.LoadScene(escenaDestino);
        }
    }
}