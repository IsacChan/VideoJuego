
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorDerrota : MonoBehaviour
{
    public static ControladorDerrota Instancia { get; private set; }

    [Header("Interfaz")]
    public GameObject panelDerrota;
    public Button botonContinuar;
    public Button botonCancelar;

    [Header("Jugador")]
    public VidaJugador vidaJugador;

    [Header("Menú principal")]
    public string escenaMenu = "MenuPrincipal";

    private bool derrotaActiva = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Debug.LogError("Hay dos ControladorDerrota en la escena.");
            return;
        }

        Instancia = this;

        if (panelDerrota == null)
        {
            Debug.LogError("No está asignado el Panel Derrota.");
            return;
        }

        panelDerrota.SetActive(false);

        if (botonContinuar != null)
        {
            botonContinuar.onClick.RemoveListener(Continuar);
            botonContinuar.onClick.AddListener(Continuar);
        }

        if (botonCancelar != null)
        {
            botonCancelar.onClick.RemoveListener(Salir);
            botonCancelar.onClick.AddListener(Salir);
        }

        Debug.Log("ControladorDerrota inicializado correctamente.");
    }

    public void MostrarDerrota()
    {
        if (derrotaActiva)
            return;

        Debug.Log("Intentando mostrar panel de derrota.");

        if (panelDerrota == null)
        {
            Debug.LogError("No se puede mostrar la derrota: falta el panel.");
            return;
        }

        derrotaActiva = true;

        // Mostrar primero la interfaz.
        panelDerrota.SetActive(true);

        // Asegurar que el panel quede visible.
        panelDerrota.transform.SetAsLastSibling();

        Canvas.ForceUpdateCanvases();

        // Pausar el juego después de mostrar el panel.
        Time.timeScale = 0f;

        Debug.Log("Pantalla de derrota activada correctamente.");
    }

    public void Continuar()
    {
        if (!derrotaActiva)
            return;

        if (vidaJugador == null)
        {
            Debug.LogError("No se asignó VidaJugador.");
            return;
        }

        Time.timeScale = 1f;

        panelDerrota.SetActive(false);

        derrotaActiva = false;

        vidaJugador.RevivirEnCheckpoint();

        Debug.Log("Jugador revivido en el checkpoint.");
    }

    public void Salir()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaMenu);
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }
}
