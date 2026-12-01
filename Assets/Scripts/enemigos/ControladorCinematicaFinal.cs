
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
        estadosInterfaz = new bool[interfazJugador.Length];

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.timeUpdateMode =
            VideoTimeUpdateMode.UnscaledGameTime;

        videoPlayer.prepareCompleted += AlPrepararVideo;
        videoPlayer.loopPointReached += AlTerminarVideo;

        canvasCinematica.SetActive(false);
    }

    public void ReproducirCinematica()
    {
        if (reproduciendo || videoPlayer == null)
            return;

        reproduciendo = true;

        tiempoAnterior = Time.timeScale;

        // Ocultar interfaces del juego.
        for (int i = 0; i < interfazJugador.Length; i++)
        {
            if (interfazJugador[i] == null)
                continue;

            estadosInterfaz[i] =
                interfazJugador[i].activeSelf;

            interfazJugador[i].SetActive(false);
        }

        // Mostrar Canvas de la cinemática.
        canvasCinematica.SetActive(true);

        // Pausar el juego.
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

        // Ocultar cinemática.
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

        // Reanudar tiempo del juego.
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
            Time.timeScale = tiempoAnterior;
        }
    }
}
