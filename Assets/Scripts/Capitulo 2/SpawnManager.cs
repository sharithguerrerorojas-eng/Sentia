using UnityEngine;
using System.Collections.Generic;

public static class SpawnManager
{
    private static List<SpawnPoint> spawnPoints = new List<SpawnPoint>();
    private static string spawnSolicitado = "";

    // ✅ Llamar esto desde el trigger de cambio de escena
    public static void SolicitarSpawn(string nombre)
    {
        spawnSolicitado = nombre;
        Debug.Log($"📍 Spawn solicitado: {nombre}");
    }

    public static void RegistrarSpawn(SpawnPoint sp)
    {
        if (!spawnPoints.Contains(sp))
            spawnPoints.Add(sp);
    }

    public static void DesregistrarSpawn(SpawnPoint sp)
    {
        spawnPoints.Remove(sp);
    }

    // ✅ El jugador llama esto para obtener su posición
    public static Vector3 ObtenerPosicionSpawn()
    {
        // 1. Buscar el spawn solicitado por nombre
        if (!string.IsNullOrEmpty(spawnSolicitado))
        {
            foreach (var sp in spawnPoints)
            {
                if (sp.NombreSpawn == spawnSolicitado)
                {
                    Debug.Log($"✅ Spawn encontrado por nombre: {sp.NombreSpawn} en {sp.Posicion}");
                    spawnSolicitado = ""; // Limpiar para la próxima
                    return sp.Posicion;
                }
            }
            Debug.LogWarning($"⚠️ Spawn '{spawnSolicitado}' no encontrado, buscando por defecto...");
        }

        // 2. Buscar el spawn por defecto
        foreach (var sp in spawnPoints)
        {
            if (sp.EsPorDefecto)
            {
                Debug.Log($"✅ Spawn por defecto: {sp.NombreSpawn} en {sp.Posicion}");
                return sp.Posicion;
            }
        }

        // 3. Si no hay ninguno, usar el primero registrado
        if (spawnPoints.Count > 0)
        {
            Debug.Log($"✅ Usando primer spawn disponible: {spawnPoints[0].Posicion}");
            return spawnPoints[0].Posicion;
        }

        // 4. Si no hay spawn points, usar posición original
        Debug.LogWarning("⚠️ No hay SpawnPoints en la escena. Usando posición del prefab.");
        return Vector3.zero;
    }
}