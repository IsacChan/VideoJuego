
using UnityEngine;

public class BotonContinuarHistoria : MonoBehaviour
{
    public void Continuar()
    {
        if (GestorCinematicaPiedra.Instancia == null)
        {
            Debug.LogError(
                "No se encontró el GestorCinematicaPiedra."
            );
            return;
        }

        GestorCinematicaPiedra.Instancia.FinalizarCinematica();
    }
}
