
using UnityEngine;
using System.Collections;

public class LaserGiratorio : MonoBehaviour
{
    [Header("Anticipación")]
    public float retrasoAntesDelDisparo = 0.5f;

    [Header("Rotación")]
    public float velocidadRotacion = 60f;

    [Header("Duración")]
    public float duracion = 2f;

    [Header("Daño")]
    public float intervaloDanio = 1f;

    [Header("Efectos")]
    public GameObject efectoCarga;
    public GameObject efectoLaser;
    public float duracionCarga = 1f;

    [Header("Origen y visual")]
    public Transform puntoOrigen;
    public SpriteRenderer spriteLaser;

    [Header("Collider")]
    public BoxCollider2D colliderLaser;
    [Range(0.1f, 1f)]
    public float grosorCollider = 0.8f;

    [Header("Obstáculos")]
    public LayerMask capasObstaculos;

    public float longitudMaxima = 10f;
    public float margenObstaculo = 0.05f;

    private Transform jugador;
    private Transform origenDanio;

    private float siguienteDanio;
    private bool activo;

    private Vector3 escalaOriginalSprite;
    private Vector3 posicionOriginalSprite;

    private Vector2 origenLocal;
    private float longitudSpriteOriginal;
    private float grosorOriginalCollider;

    private void Awake()
    {
        if (spriteLaser != null)
        {
            escalaOriginalSprite =
                spriteLaser.transform.localScale;

            posicionOriginalSprite =
                spriteLaser.transform.localPosition;

            if (spriteLaser.sprite != null)
            {
                longitudSpriteOriginal =
                    spriteLaser.sprite.bounds.size.x *
                    Mathf.Abs(escalaOriginalSprite.x);
            }
        }

        if (colliderLaser != null)
        {
            grosorOriginalCollider =
                colliderLaser.size.y;

            colliderLaser.enabled = false;
            colliderLaser.isTrigger = true;
        }
    }

    public void Inicializar(Transform objetivo, Transform origen)
    {
        jugador = objetivo;
        origenDanio = origen;

        activo = false;

        if (puntoOrigen != null)
        {
            origenLocal =
                transform.InverseTransformPoint(
                    puntoOrigen.position
                );
        }

        if (efectoCarga != null)
            efectoCarga.SetActive(true);

        if (efectoLaser != null)
            efectoLaser.SetActive(false);

        StartCoroutine(SecuenciaLaser());
    }

    private IEnumerator SecuenciaLaser()
    {
        yield return new WaitForSeconds(duracionCarga);

        yield return new WaitForSeconds(retrasoAntesDelDisparo);

        if (efectoCarga != null)
            efectoCarga.SetActive(false);

        if (efectoLaser != null)
            efectoLaser.SetActive(true);

        yield return new WaitForSeconds(duracion);

        DesactivarDanio();

        Destroy(gameObject);
    }

    private void Update()
    {
        if (jugador == null)
            return;

        Vector2 direccion =
            jugador.position - transform.position;

        float angulo = Mathf.Atan2(
            direccion.y,
            direccion.x
        ) * Mathf.Rad2Deg;

        float nuevoAngulo = Mathf.MoveTowardsAngle(
            transform.eulerAngles.z,
            angulo,
            velocidadRotacion * Time.deltaTime
        );

        transform.rotation =
            Quaternion.Euler(0f, 0f, nuevoAngulo);
    }

    private void LateUpdate()
    {
        if (activo)
            ActualizarLaser();
    }

    
private void ActualizarLaser()
{
    if (puntoOrigen == null ||
        spriteLaser == null ||
        colliderLaser == null)
        return;

    // Obtener la longitud cuando el Animator
    // haya asignado el primer sprite.
    if (longitudSpriteOriginal <= 0f)
    {
        if (spriteLaser.sprite == null)
            return;

        longitudSpriteOriginal =
            spriteLaser.sprite.bounds.size.x *
            Mathf.Abs(escalaOriginalSprite.x);

        if (longitudSpriteOriginal <= 0f)
            return;
    }

    Vector2 direccion = transform.right;

    // Detectar el primer obstáculo.
    RaycastHit2D impacto = Physics2D.Raycast(
        puntoOrigen.position,
        direccion,
        longitudMaxima,
        capasObstaculos
    );

    float longitudActual = longitudMaxima;

    if (impacto.collider != null)
    {
        longitudActual = Mathf.Max(
            0f,
            impacto.distance - margenObstaculo
        );
    }

    // Convertir longitud mundial a longitud local.
    float escalaX = Mathf.Abs(transform.lossyScale.x);

    if (escalaX < 0.0001f)
        return;

    float longitudLocal = longitudActual / escalaX;

    // Ajustar el sprite.
    float factor = longitudLocal / longitudSpriteOriginal;

    Vector3 escalaNueva = escalaOriginalSprite;
    escalaNueva.x *= factor;

    spriteLaser.transform.localScale = escalaNueva;

    // Posicionar el sprite desde PuntoOrigen.
    spriteLaser.transform.localPosition = new Vector3(
        origenLocal.x + longitudLocal * 0.5f,
        posicionOriginalSprite.y,
        posicionOriginalSprite.z
    );

    // Ajustar collider de daño.
    colliderLaser.size = new Vector2(
        longitudLocal,
        grosorOriginalCollider * grosorCollider
    );

    colliderLaser.offset = new Vector2(
        origenLocal.x + longitudLocal * 0.5f,
        origenLocal.y
    );
}


    public void ActivarDanio()
    {
        if (activo)
            return;

        if (puntoOrigen == null ||
            spriteLaser == null ||
            colliderLaser == null)
        {
            Debug.LogError(
                "Faltan referencias en LaserGiratorio."
            );
            return;
        }

        activo = true;
        siguienteDanio = 0f;

        ActualizarLaser();

        colliderLaser.enabled = true;

        Debug.Log("DAÑO DEL LÁSER ACTIVADO");
    }

    public void DesactivarDanio()
    {
        activo = false;

        if (colliderLaser != null)
            colliderLaser.enabled = false;

        Debug.Log("DAÑO DEL LÁSER DESACTIVADO");
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!activo || Time.time < siguienteDanio)
            return;

        caminar jugadorScript =
            other.GetComponentInParent<caminar>();

        if (jugadorScript == null)
            return;

        jugadorScript.RecibirDanioRaices(
            origenDanio != null
                ? origenDanio
                : transform
        );

        siguienteDanio =
            Time.time + intervaloDanio;

        Debug.Log("JUGADOR ALCANZADO POR EL LÁSER");
    }

    private void OnDisable()
    {
        activo = false;

        if (colliderLaser != null)
            colliderLaser.enabled = false;
    }
}
