
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GestorCinematicaPiedra : MonoBehaviour
{
    public static GestorCinematicaPiedra Instancia { get; private set; }

    public static bool CinematicaEnCurso { get; private set; }

    [Header("Jugador")]
    [SerializeField] private Rigidbody2D jugadorRigidbody;

    [Tooltip("Asigna únicamente los scripts de movimiento y control del jugador.")]
    [SerializeField] private Behaviour[] controlesJugador;

    [Header("Cámara del mapa")]
    private Camera camaraMapa;
    private AudioListener audioMapa;

    private float escalaTiempoAnterior = 1f;

    private bool[] estadosControles;
    private bool estadoFisicas;
    private Vector2 velocidadAnterior;
    private float velocidadAngularAnterior;

    private Scene escenaMapa;
    private string nombreEscenaCinematica;

    private bool cargando = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    public void IniciarCinematica(string nombreEscena)
    {
        if (cargando || CinematicaEnCurso)
            return;

        if (!Application.CanStreamedLevelBeLoaded(nombreEscena))
        {
            Debug.LogError(
                "No se encuentra la escena de cinemática: " + nombreEscena
            );
            return;
        }

        nombreEscenaCinematica = nombreEscena;

        CinematicaEnCurso = true;
        cargando = true;

        escenaMapa = SceneManager.GetActiveScene();

        escalaTiempoAnterior = Time.timeScale;
Time.timeScale = 0f;

        StartCoroutine(CargarCinematica());
    }

    private IEnumerator CargarCinematica()
    {
        // 1. Capturar la cámara del mapa.
        camaraMapa = Camera.main;

        if (camaraMapa != null)
        {
            audioMapa = camaraMapa.GetComponent<AudioListener>();

            camaraMapa.enabled = false;

            if (audioMapa != null)
                audioMapa.enabled = false;
        }

        // 2. Detener al jugador.
        if (controlesJugador != null)
        {
            estadosControles = new bool[controlesJugador.Length];

            for (int i = 0; i < controlesJugador.Length; i++)
            {
                if (controlesJugador[i] == null)
                    continue;

                estadosControles[i] = controlesJugador[i].enabled;
                controlesJugador[i].enabled = false;
            }
        }

        if (jugadorRigidbody != null)
        {
            estadoFisicas = jugadorRigidbody.simulated;
            velocidadAnterior = jugadorRigidbody.linearVelocity;
            velocidadAngularAnterior = jugadorRigidbody.angularVelocity;

            jugadorRigidbody.linearVelocity = Vector2.zero;
            jugadorRigidbody.angularVelocity = 0f;
            jugadorRigidbody.simulated = false;
        }

        // 3. Cargar la escena de historia sin descargar el mapa.
        AsyncOperation carga = SceneManager.LoadSceneAsync(
            nombreEscenaCinematica,
            LoadSceneMode.Additive
        );

        if (carga == null)
        {
            Debug.LogError("No se pudo iniciar la carga de la cinemática.");
            RestaurarJuego();
            yield break;
        }

        while (!carga.isDone)
            yield return null;

        // 4. Establecer la escena de historia como escena activa.
        Scene escenaHistoria =
            SceneManager.GetSceneByName(nombreEscenaCinematica);

        if (escenaHistoria.IsValid())
        {
            SceneManager.SetActiveScene(escenaHistoria);
        }

        cargando = false;

        Debug.Log("Cinemática iniciada correctamente.");
    }

    public void FinalizarCinematica()
    {
        if (!CinematicaEnCurso || cargando)
            return;

        StartCoroutine(RegresarAlMapa());
    }

    private IEnumerator RegresarAlMapa()
    {
        cargando = true;

        // 1. Volver a establecer el mapa como escena activa.
        if (escenaMapa.IsValid() && escenaMapa.isLoaded)
        {
            SceneManager.SetActiveScene(escenaMapa);
        }

        // 2. Descargar solamente la escena de historia.
        Scene escenaHistoria =
            SceneManager.GetSceneByName(nombreEscenaCinematica);

        if (escenaHistoria.IsValid() && escenaHistoria.isLoaded)
        {
            AsyncOperation descarga =
                SceneManager.UnloadSceneAsync(escenaHistoria);

            if (descarga != null)
            {
                while (!descarga.isDone)
                    yield return null;
            }
        }

        // 3. Restaurar cámara, física y controles.
        RestaurarJuego();

        Debug.Log("Regreso al mapa completado.");
    }

    private void RestaurarJuego()
    {
        Time.timeScale = escalaTiempoAnterior;

        if (camaraMapa != null)
            camaraMapa.enabled = true;

        if (audioMapa != null)
            audioMapa.enabled = true;

        if (jugadorRigidbody != null)
        {
            jugadorRigidbody.simulated = estadoFisicas;
            jugadorRigidbody.linearVelocity = velocidadAnterior;
            jugadorRigidbody.angularVelocity = velocidadAngularAnterior;
        }

        if (controlesJugador != null && estadosControles != null)
        {
            for (int i = 0; i < controlesJugador.Length; i++)
            {
                if (controlesJugador[i] != null)
                {
                    controlesJugador[i].enabled = estadosControles[i];
                }
            }
        }

        CinematicaEnCurso = false;
        cargando = false;
    }

    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
            CinematicaEnCurso = false;
        }
    }
}
