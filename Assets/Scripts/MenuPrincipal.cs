using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Configuración de Escenas")]
    [Tooltip("Nombre exacto de la escena del juego a la que se cambiará al pulsar Jugar")]
    public string nombreEscenaJuego = "mapa 1";
    [Tooltip("Escena a cargar al pulsar Jugar (para que cargue el audio de esa escena)")]
    public string nombreEscenaPlay = "";

    [Header("UI Persistente (Partida Nueva)")]
    [Tooltip("Arrastra aquí tu Prefab del HUD si aún no está en mapa 1")]
    public GameObject prefabHUD;

    [Header("Paneles de Interfaz")]
    public GameObject panelOpciones;   // Arrastra aquí tu panel de opciones desde la jerarquía
    public GameObject panelHistoria;   // Arrastra aquí tu panel de historia desde la jerarquía
    public GameObject panelControles;  // Arrastra aquí tu panel de controles desde la jerarquía

    public void Jugar()
    {
        if (!string.IsNullOrEmpty(nombreEscenaPlay))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nombreEscenaPlay);
        }
        else if (panelHistoria != null)
        {
            panelHistoria.SetActive(true);
        }
        else
        {
            CargarJuegoReal();
        }
    }

    public void IrAControles()
    {
        if (panelHistoria != null) panelHistoria.SetActive(false);
        if (panelControles != null) panelControles.SetActive(true);
    }

    public void CargarJuegoReal()
    {
        Time.timeScale = 1f;
        DatosTransporte.puntoAparicion = "";

        if (PlayerPrefs.HasKey("SlotsInventarioGuardados"))
        {
            PlayerPrefs.DeleteKey("SlotsInventarioGuardados");
        }

        if (prefabHUD != null && FindFirstObjectByType<ControladorCorazones>(FindObjectsInactive.Include) == null)
        {
            GameObject hud = Instantiate(prefabHUD);
            hud.name = prefabHUD.name;
            DontDestroyOnLoad(hud);
        }

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void AbrirOpciones()
    {
        if (panelOpciones != null)
        {
            panelOpciones.SetActive(true);
        }
        else
        {
            Debug.LogWarning("El panel de opciones no está asignado en el Inspector.");
        }
    }

    public void CerrarOpciones()
    {
        if (panelOpciones != null)
        {
            panelOpciones.SetActive(false);
        }
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}