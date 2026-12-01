using UnityEngine;

public class BarraJefeEnemigo : MonoBehaviour
{
    [Header("Referencia automática (no hace falta asignar a mano)")]
    [SerializeField] private ControladorBarraJefe barraAsignada;

    [Header("Vida si no usa componente enemigo")]
    public int vidaMaxima = 20;
    public int vidaActual = 20;

    [Header("Activación por cercanía")]
    public Transform player;
    public float detectionRadius = 10f;
    public bool ocultarAlAlejarse = true;
    public float margenSalida = 2f;

    private enemigo scriptEnemigo;
    private bool barraMostrandose = false;

    private void Awake()
    {
        scriptEnemigo = GetComponent<enemigo>();
        VincularBarra();
    }

    private void OnEnable()
    {
        VincularBarra();
    }

    private void Start()
    {
        VincularBarra();

        if (scriptEnemigo != null)
        {
            vidaMaxima = Mathf.Max(1, scriptEnemigo.vida);
            vidaActual = vidaMaxima;
            if (player == null) player = scriptEnemigo.player;
            detectionRadius = scriptEnemigo.detectionRadius;
        }
        else
        {
            vidaMaxima = Mathf.Max(1, vidaMaxima);
            vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        }

        if (player == null)
        {
            GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
            if (objJugador != null)
            {
                player = objJugador.transform;
            }
        }
    }

    public void VincularBarra()
    {
        if (ControladorBarraJefe.Instancia != null)
        {
            barraAsignada = ControladorBarraJefe.Instancia;
            return;
        }

        if (barraAsignada == null)
        {
            barraAsignada = FindFirstObjectByType<ControladorBarraJefe>(FindObjectsInactive.Include);
        }
    }

    private void Update()
    {
        if (barraAsignada == null)
        {
            VincularBarra();
            if (barraAsignada == null) return;
        }

        int vidaAUsar = scriptEnemigo != null ? scriptEnemigo.vida : vidaActual;
        Transform objetivoPlayer = scriptEnemigo != null && scriptEnemigo.player != null ? scriptEnemigo.player : player;
        float radioEntrada = scriptEnemigo != null ? scriptEnemigo.detectionRadius : detectionRadius;

        if (vidaAUsar <= 0)
        {
            OcultarBarra();
            return;
        }

        if (objetivoPlayer == null)
            return;

        float distancia = Vector2.Distance(transform.position, objetivoPlayer.position);
        float radioSalida = radioEntrada + Mathf.Max(0f, margenSalida);

        if (!barraMostrandose && distancia <= radioEntrada)
        {
            MostrarBarra();
        }
        else if (ocultarAlAlejarse && barraMostrandose && distancia > radioSalida)
        {
            OcultarBarra();
        }
    }

    public void MostrarBarra()
    {
        VincularBarra();
        if (barraAsignada == null) return;

        int vidaAUsar = scriptEnemigo != null ? scriptEnemigo.vida : vidaActual;
        barraMostrandose = true;
        barraAsignada.InicializarVida(vidaMaxima);
        barraAsignada.RecibirDaño(vidaAUsar);
        barraAsignada.gameObject.SetActive(true);
    }

    public void OcultarBarra()
    {
        barraMostrandose = false;
        VincularBarra();
        if (barraAsignada != null)
        {
            barraAsignada.gameObject.SetActive(false);
        }
    }

    public void ActualizarDaño(int nuevaVida)
    {
        vidaActual = Mathf.Clamp(nuevaVida, 0, vidaMaxima);

        VincularBarra();
        if (barraAsignada == null) return;

        if (vidaActual <= 0)
        {
            OcultarBarra();
            return;
        }

        if (!barraMostrandose)
        {
            barraMostrandose = true;
            barraAsignada.gameObject.SetActive(true);
        }

        barraAsignada.RecibirDaño(vidaActual);
    }

    private void OnDisable()
    {
        OcultarBarra();
    }
}