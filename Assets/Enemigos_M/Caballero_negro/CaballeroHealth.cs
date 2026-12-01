using UnityEngine;
using System.Collections;

public class CaballeroHealth : MonoBehaviour, IRecibirDanio
{
    [Header("Configuración de Jefe")]
    [Tooltip("Déjalo activado solo si este objeto es un jefe que usa la barra de jefe.")]
    public bool esJefe = true;

    [Header("Vida del Caballero Oscuro")]
    public int vidaMaxima = 3;
    private int vidaActual;

    private Animator animator;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    private bool muerto = false;

    private BarraJefeEnemigo barraJefe;

    [Header("Efecto de Daño")]
    public float tiempoParpadeo = 0.1f;
    public int numeroParpadeos = 3;

    [Header("Audio de Derrota")]
    public AudioClip sonidoDerrota; // <--- Aquí arrastras tu archivo .wav en el Inspector

    void Start()
    {
        vidaActual = vidaMaxima;

        animator = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (esJefe)
        {
            barraJefe = GetComponent<BarraJefeEnemigo>();
            if (barraJefe != null)
            {
                barraJefe.vidaMaxima = vidaMaxima;
                barraJefe.vidaActual = vidaActual;
            }
        }

        if (animator != null)
        {
            animator.SetBool("IsDead", false);
        }
    }

    // =========================
    // RECIBIR DAÑO DE EMBESTIDA
    // =========================

    public void RecibirDanio(int cantidad)
    {
        TakeDamage(cantidad);
    }

    // =========================
    // RECIBIR DAÑO DE LA ESPADA
    // =========================

    public void TakeDamage(int danio)
    {
        if (muerto)
            return;

        vidaActual = Mathf.Max(vidaActual - danio, 0);

        Debug.Log(
            "¡Golpe al Caballero Oscuro! Vida restante: " +
            vidaActual
        );

        // Solo si es jefe afecta la barra de jefe
        if (esJefe)
        {
            if (barraJefe != null)
            {
                barraJefe.ActualizarDaño(vidaActual);
            }
            else if (ControladorBarraJefe.Instancia != null)
            {
                ControladorBarraJefe.Instancia.RecibirDaño(vidaActual);
                if (vidaActual <= 0)
                {
                    ControladorBarraJefe.Instancia.gameObject.SetActive(false);
                }
            }
        }

        // Actualizamos la barra de vida flotante si la tiene equipada
        BarraVidaFlotante barraFlotante = GetComponent<BarraVidaFlotante>();
        if (barraFlotante != null)
        {
            barraFlotante.ActualizarBarra(vidaActual, vidaMaxima);
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(ParpadearDano());
        }
    }

    // =========================
    // PARPADEAR AL RECIBIR DAÑO
    // =========================

    IEnumerator ParpadearDano()
    {
        if (spriteRenderer == null)
            yield break;

        for (int i = 0; i < numeroParpadeos; i++)
        {
            spriteRenderer.enabled = false;

            yield return new WaitForSeconds(tiempoParpadeo);

            spriteRenderer.enabled = true;

            yield return new WaitForSeconds(tiempoParpadeo);
        }

        spriteRenderer.enabled = true;
    }

    // =========================
    // MUERTE
    // =========================

    void Morir()
    {
        if (muerto)
            return;

        muerto = true;

        if (esJefe)
        {
            if (barraJefe != null)
            {
                barraJefe.OcultarBarra();
            }
            else if (ControladorBarraJefe.Instancia != null)
            {
                ControladorBarraJefe.Instancia.gameObject.SetActive(false);
            }
        }

        StopAllCoroutines();

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (col != null)
            col.enabled = false;

        // Reproducimos el sonido de derrota en la posición exacta del caballero
        if (sonidoDerrota != null)
        {
            AudioSource.PlayClipAtPoint(sonidoDerrota, transform.position);
        }

        EnemigoIA ia = GetComponent<EnemigoIA>();

        if (ia != null)
        {
            ia.MorirAI();
        }

        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }

        Debug.Log("El Caballero Oscuro ha muerto.");
    }

    // =========================
    // DESTRUIR AL FINAL DE LA ANIMACIÓN
    // =========================

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}