
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class IniciarNuevaPartida : MonoBehaviour
{
    [Header("Configuración")]
    public string escenaInicial = "Mapa_1";

    public void Iniciar()
    {
        Debug.Log("Iniciando una partida nueva...");

        // Restaurar el tiempo normal
        Time.timeScale = 1f;

        // Reiniciar el progreso de salas y objetos
        ProgresoMundo.Reiniciar();

        // Reiniciar datos de transporte
        DatosTransporte.puntoAparicion = "";
        DatosTransporte.vidaJugador = 20f;
        DatosTransporte.datosInicializados = false;
        DatosTransporte.slotsInventario.Clear();

        // Eliminar datos guardados del inventario
        PlayerPrefs.DeleteKey("SlotsInventarioGuardados");
        PlayerPrefs.Save();

        // Reiniciar las llaves del jugador
        InventarioJugador inventario =
            FindFirstObjectByType<InventarioJugador>(
                FindObjectsInactive.Include
            );

        if (inventario != null)
        {
            inventario.RestaurarLlaves(0);
        }

        // Vaciar el inventario persistente
        InventoryManager invManager =
            InventoryManager.instancia != null
            ? InventoryManager.instancia
            : FindFirstObjectByType<InventoryManager>(
                FindObjectsInactive.Include
            );

        if (invManager != null)
        {
            invManager.RestaurarSlotsGuardados(
                new List<SlotGuardado>()
            );
        }

        // Eliminar la partida anterior
        SistemaGuardado.EliminarPartida();

        // Cargar el primer mapa
        SceneManager.LoadScene(escenaInicial);
    }
}

