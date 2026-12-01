
using UnityEngine;

public class EnemigoIACorregido : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 2f;
    public float rangoDeteccion = 5f;
    public float rangoAtaque = 1.2f;

    [Header("Corrección de animación")]
    [Tooltip("Actívalo si las animaciones izquierda y derecha están intercambiadas.")]
    public bool invertirDireccionHorizontalAnimator = true;

    [Header("Búsqueda / Vigilancia")]
    public float tiempoCambioMirada = 2.5f;
    private float cronometroMirada = 0f;
    private Vector2 direccionBusqueda = Vector2.down;

    [Header("Ataque")]
    public int danoAtaque = 10;
    public float tiempoEntreAtaques = 1.5f;
    public float duracionMaximaAtaque = 0.8f;

    private float siguienteAtaque = 0f;
    private float cronometroAtaque = 0f;

    [Header("Hitboxes de la Espada (4 Direcciones)")]
    public Collider2D hitboxAbajo;
    public Collider2D hitboxArriba;
    public Collider2D hitboxIzquierda;
    public Collider2D hitboxDerecha;

    [Header("Componentes")]
    private Transform jugador;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 ultimaDireccion = Vector2.down;
    private bool estaAtacando = false;
    private bool muerto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        BuscarJugador();
        ElegirNuevaDireccionBusqueda();

        DesactivarTodosLosHitboxes();
    }

    void Update()
    {
        if (muerto) return;

        if (jugador == null)
        {
            BuscarJugador();
            VigilarOrizontalVertical();
            return;
        }

        if (estaAtacando)
        {
            rb.linearVelocity = Vector2.zero;
            cronometroAtaque -= Time.deltaTime;

            if (cronometroAtaque <= 0f)
            {
                FinalizarAtaque();
            }

            return;
        }

        float distancia =
            Vector2.Distance(transform.position, jugador.position);

        if (distancia <= rangoAtaque)
        {
            rb.linearVelocity = Vector2.zero;

            if (Time.time >= siguienteAtaque)
            {
                Atacar();
                siguienteAtaque = Time.time + tiempoEntreAtaques;
            }
            else
            {
                DetenerEnemigo();
            }
        }
        else if (distancia <= rangoDeteccion)
        {
            MoverHaciaJugador();
        }
        else
        {
            VigilarOrizontalVertical();
        }
    }

    public void MorirAI()
    {
        muerto = true;
        estaAtacando = false;

        rb.linearVelocity = Vector2.zero;

        DesactivarTodosLosHitboxes();
    }

    void BuscarJugador()
    {
        GameObject objJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objJugador != null)
            jugador = objJugador.transform;
    }

    // Convierte la dirección real a la dirección que necesita el Animator.
    Vector2 ObtenerDireccionAnimator(Vector2 direccion)
    {
        if (invertirDireccionHorizontalAnimator)
        {
            direccion.x *= -1f;
        }

        return direccion;
    }

    void ActualizarAnimatorDireccion()
    {
        if (animator == null) return;

        Vector2 direccionAnimator =
            ObtenerDireccionAnimator(ultimaDireccion);

        animator.SetFloat("Horizontal", direccionAnimator.x);
        animator.SetFloat("Vertical", direccionAnimator.y);
        animator.SetFloat("LastHorizontal", direccionAnimator.x);
        animator.SetFloat("LastVertical", direccionAnimator.y);
    }

    void MoverHaciaJugador()
    {
        DesactivarTodosLosHitboxes();

        // Movimiento físico: NO se invierte.
        Vector2 direccion =
            ((Vector2)jugador.position -
            (Vector2)transform.position).normalized;

        rb.linearVelocity = direccion * velocidad;

        ActualizarDireccionDominante(direccion);

        // Animación: se aplica la corrección horizontal.
        ActualizarAnimatorDireccion();

        if (animator != null)
            animator.SetBool("IsMoving", true);
    }

    void VigilarOrizontalVertical()
    {
        DesactivarTodosLosHitboxes();

        rb.linearVelocity = Vector2.zero;

        cronometroMirada -= Time.deltaTime;

        if (cronometroMirada <= 0f)
        {
            ElegirNuevaDireccionBusqueda();
            cronometroMirada = tiempoCambioMirada;
        }

        ultimaDireccion = direccionBusqueda;

        ActualizarAnimatorDireccion();

        if (animator != null)
            animator.SetBool("IsMoving", false);
    }

    void ElegirNuevaDireccionBusqueda()
    {
        int opcion = Random.Range(0, 4);

        switch (opcion)
        {
            case 0: direccionBusqueda = Vector2.up; break;
            case 1: direccionBusqueda = Vector2.down; break;
            case 2: direccionBusqueda = Vector2.left; break;
            case 3: direccionBusqueda = Vector2.right; break;
        }
    }

    void DetenerEnemigo()
    {
        rb.linearVelocity = Vector2.zero;

        ActualizarAnimatorDireccion();

        if (animator != null)
            animator.SetBool("IsMoving", false);
    }

    void Atacar()
    {
        estaAtacando = true;
        cronometroAtaque = duracionMaximaAtaque;

        rb.linearVelocity = Vector2.zero;

        if (jugador != null)
        {
            Vector2 direccionAtaque =
                ((Vector2)jugador.position -
                (Vector2)transform.position).normalized;

            ActualizarDireccionDominante(direccionAtaque);
        }

        ActualizarAnimatorDireccion();

        if (animator != null)
        {
            animator.SetBool("IsMoving", false);
            animator.ResetTrigger("Atacar");
            animator.SetTrigger("Atacar");
        }

        Debug.Log("¡El Enemigo atacó al jugador!");
    }

    public void FinalizarAtaque()
    {
        estaAtacando = false;
        cronometroAtaque = 0f;

        DesactivarTodosLosHitboxes();

        if (animator != null)
            animator.ResetTrigger("Atacar");
    }

    // HITBOXES: utilizan la dirección REAL, no la dirección invertida del Animator.
    public void ActivarHitboxEspada()
    {
        DesactivarTodosLosHitboxes();

        if (Mathf.Abs(ultimaDireccion.x) >
            Mathf.Abs(ultimaDireccion.y))
        {
            if (ultimaDireccion.x > 0 && hitboxDerecha != null)
                hitboxDerecha.enabled = true;

            else if (ultimaDireccion.x < 0 && hitboxIzquierda != null)
                hitboxIzquierda.enabled = true;
        }
        else
        {
            if (ultimaDireccion.y > 0 && hitboxArriba != null)
                hitboxArriba.enabled = true;

            else if (ultimaDireccion.y < 0 && hitboxAbajo != null)
                hitboxAbajo.enabled = true;
        }

        Invoke("DesactivarTodosLosHitboxes", 0.2f);
    }

    public void DesactivarHitboxEspada()
    {
        DesactivarTodosLosHitboxes();
    }

    void DesactivarTodosLosHitboxes()
    {
        CancelInvoke("DesactivarTodosLosHitboxes");

        if (hitboxAbajo != null) hitboxAbajo.enabled = false;
        if (hitboxArriba != null) hitboxArriba.enabled = false;
        if (hitboxIzquierda != null) hitboxIzquierda.enabled = false;
        if (hitboxDerecha != null) hitboxDerecha.enabled = false;
    }

    void ActualizarDireccionDominante(Vector2 dir)
    {
        if (dir == Vector2.zero) return;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            ultimaDireccion =
                new Vector2(dir.x > 0 ? 1 : -1, 0);
        }
        else
        {
            ultimaDireccion =
                new Vector2(0, dir.y > 0 ? 1 : -1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}
