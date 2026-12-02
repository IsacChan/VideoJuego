
using UnityEngine;
using UnityEngine.Video;

public class ControladorCinematicaFinal : MonoBehaviour
{
    [Header("Video")]
    public VideoPlayer videoPlayer;

    [Header("Canvas de la cinemática")]
    public GameObject canvasCinematica;

    [Header("Interfaces que se ocultarán")]
    public GameObject[] interfazJugador;

    private float tiempoAnterior;
    private bool reproduciendo = false;
    private bool[] estadosInterfaz;

    private void Awake()
    {
        if (interfazJugador == null)
            interfazJugador = new GameObject[0];

        estadosInterfaz = new bool[interfazJugador.Length];

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;

            videoPlayer.timeUpdateMode =
                VideoTimeUpdateMode.UnscaledGameTime;

            videoPlayer.prepareCompleted += AlPrepararVideo;
            videoPlayer.loopPointReached += AlTerminarVideo;
        }

        if (canvasCinematica != null)
            canvasCinematica.SetActive(false);
    }

    public void ReproducirCinematica()
    {
        if (reproduciendo || videoPlayer == null ||
            canvasCinematica == null)
            return;

        reproduciendo = true;

        tiempoAnterior = Time.timeScale;

        // Guardar y ocultar interfaces.
        for (int i = 0; i < interfazJugador.Length; i++)
        {
            if (interfazJugador[i] == null)
                continue;

            estadosInterfaz[i] =
                interfazJugador[i].activeSelf;

            interfazJugador[i].SetActive(false);
        }

        // Mostrar cinemática.
        canvasCinematica.SetActive(true);

        // Pausar juego.
        Time.timeScale = 0f;

        // Preparar video.
        videoPlayer.Prepare();

        Debug.Log("Preparando cinemática final.");
    }

    private void AlPrepararVideo(VideoPlayer vp)
    {
        if (!reproduciendo)
            return;

        videoPlayer.Play();

        Debug.Log("Cinemática reproduciéndose.");
    }

    private void AlTerminarVideo(VideoPlayer vp)
    {
        RestaurarJuego();
    }

    private void RestaurarJuego()
    {
        if (!reproduciendo)
            return;

        // Detener video.
        if (videoPlayer != null)
            videoPlayer.Stop();

        // Ocultar Canvas cinematográfico.
        if (canvasCinematica != null)
            canvasCinematica.SetActive(false);

        // Restaurar interfaces.
        for (int i = 0; i < interfazJugador.Length; i++)
        {
            if (interfazJugador[i] != null)
            {
                interfazJugador[i].SetActive(
                    estadosInterfaz[i]
                );
            }
        }

        // Restaurar tiempo.
        Time.timeScale = tiempoAnterior;

        reproduciendo = false;

        Debug.Log("Cinemática terminada. Juego reanudado.");
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= AlPrepararVideo;
            videoPlayer.loopPointReached -= AlTerminarVideo;
        }

        if (reproduciendo)
        {
            // Restaurar interfaces si se interrumpe.
            for (int i = 0; i < interfazJugador.Length; i++)
            {
                if (interfazJugador[i] != null)
                {
                    interfazJugador[i].SetActive(
                        estadosInterfaz[i]
                    );
                }
            }

            if (canvasCinematica != null)
                canvasCinematica.SetActive(false);

            Time.timeScale = tiempoAnterior;
            reproduciendo = false;
        }
    }
}
