using System.Collections.Generic;
using UnityEngine;

public static class DatosTransporte
{
    // Punto de destino en el siguiente mapa
    public static string puntoAparicion = "";

    // Sincronización de vida entre niveles
    public static float vidaJugador = 20f;
    public static bool datosInicializados = false;

    // Inventario guardado entre escenas
    public static List<SlotGuardado> slotsInventario = new List<SlotGuardado>();
}