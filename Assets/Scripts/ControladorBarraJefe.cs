using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorBarraJefe : MonoBehaviour
{
    public static ControladorBarraJefe Instancia { get; private set; }

    [Header("Posición y tamaño del contenedor")]
    public Vector2 posicionAnclada = new Vector2(15f, -48f);
    public Vector2 tamanoBarra = new Vector2(860f, 52f);

    [Header("Medidas dentro del Background (Left/Right/Top/Bottom)")]
    public float fillLeft = 84f;
    public float fillRight = 12f;
    public float fillTop = 10f;
    public float fillBottom = 10f;

    [Header("Estilo del Background generado por código")]
    public Color colorBordeExterior = new Color(0.07f, 0.04f, 0.02f, 1f);
    public Color colorMarcoDorado = new Color(0.92f, 0.68f, 0.20f, 1f);
    public Color colorInteriorOscuro = new Color(0.14f, 0.08f, 0.05f, 0.96f);
    public Color colorSombraSuperior = new Color(0.06f, 0.03f, 0.02f, 1f);
    public int grosorBorde = 3;
    public bool incluirPanelIzquierdo = true;
    public Color colorPanelIzquierdo = new Color(0.32f, 0.14f, 0.07f, 1f);

    [Header("Relleno rojo intenso por código")]
    public Color colorRojoIntenso = new Color(1f, 0.05f, 0.05f, 1f);
    public Color colorBrilloSuperiorRojo = new Color(1f, 0.42f, 0.30f, 1f);

    private Image backgroundImage;
    private Image imagenRelleno;
    private Texture2D texFondo;
    private Sprite spriteFondo;
    private Texture2D texRelleno;
    private Sprite spriteRelleno;

    private int vidaMaxima = 20;
    private int vidaActual = 20;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        Slider sliderExistente = GetComponent<Slider>();
        if (sliderExistente != null)
        {
            sliderExistente.enabled = false;
        }

        ConstruirPorCodigo();
        ActualizarVisualVida();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        gameObject.SetActive(false);
    }

    public void ConstruirPorCodigo()
    {
        ConfigurarRectRaiz();
        CrearOActualizarBackground();
        CrearOActualizarRelleno();
    }

    private void ConfigurarRectRaiz()
    {
        RectTransform rect = GetComponent<RectTransform>();
        if (rect == null)
        {
            rect = gameObject.AddComponent<RectTransform>();
        }

        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicionAnclada;
        rect.sizeDelta = tamanoBarra;
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
    }

    private void CrearOActualizarBackground()
    {
        Transform bgTrans = transform.Find("Background_Codigo");
        GameObject bgObj;

        if (bgTrans == null)
        {
            bgObj = new GameObject("Background_Codigo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bgObj.transform.SetParent(transform, false);
        }
        else
        {
            bgObj = bgTrans.gameObject;
            bgObj.transform.SetParent(transform, false);
        }

        bgObj.transform.SetSiblingIndex(0);
        backgroundImage = bgObj.GetComponent<Image>();

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.pivot = new Vector2(0.5f, 0.5f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        bgRect.localScale = Vector3.one;

        int w = Mathf.Max(40, Mathf.RoundToInt(tamanoBarra.x));
        int h = Mathf.Max(16, Mathf.RoundToInt(tamanoBarra.y));
        int bExt = Mathf.Max(1, grosorBorde);
        int bDor = Mathf.Max(1, grosorBorde);
        int panelAncho = incluirPanelIzquierdo ? Mathf.Clamp(Mathf.RoundToInt(fillLeft) - 12, 16, w / 3) : 0;

        LimpiarRecurso(ref spriteFondo, ref texFondo);

        texFondo = new Texture2D(w, h, TextureFormat.RGBA32, false);
        texFondo.filterMode = FilterMode.Point;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool bordeExterno = x < bExt || x >= w - bExt || y < bExt || y >= h - bExt;
                bool bordeDorado = !bordeExterno && (
                    x < bExt + bDor ||
                    x >= w - bExt - bDor ||
                    y < bExt + bDor ||
                    y >= h - bExt - bDor
                );

                Color c;
                if (bordeExterno)
                {
                    c = colorBordeExterior;
                }
                else if (bordeDorado)
                {
                    c = colorMarcoDorado;
                }
                else if (incluirPanelIzquierdo && x < bExt + bDor + panelAncho)
                {
                    bool separadorPanel = x >= bExt + bDor + panelAncho - 2;
                    c = separadorPanel ? colorMarcoDorado : colorPanelIzquierdo;
                }
                else if (y >= h - bExt - bDor - 3)
                {
                    c = colorSombraSuperior;
                }
                else
                {
                    c = colorInteriorOscuro;
                }

                texFondo.SetPixel(x, y, c);
            }
        }

        texFondo.Apply();
        spriteFondo = Sprite.Create(texFondo, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);

        backgroundImage.sprite = spriteFondo;
        backgroundImage.color = Color.white;
        backgroundImage.type = Image.Type.Simple;
        backgroundImage.raycastTarget = false;
    }

    private void CrearOActualizarRelleno()
    {
        Transform fillTrans = transform.Find("Fill_Codigo");
        GameObject fillObj;

        if (fillTrans == null)
        {
            fillObj = new GameObject("Fill_Codigo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fillObj.transform.SetParent(transform, false);
        }
        else
        {
            fillObj = fillTrans.gameObject;
            fillObj.transform.SetParent(transform, false);
        }

        fillObj.transform.SetSiblingIndex(1);
        imagenRelleno = fillObj.GetComponent<Image>();

        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.pivot = new Vector2(0.5f, 0.5f);
        fillRect.offsetMin = new Vector2(fillLeft, fillBottom);
        fillRect.offsetMax = new Vector2(-fillRight, -fillTop);
        fillRect.localScale = Vector3.one;

        int altoRelleno = Mathf.Max(6, Mathf.RoundToInt(tamanoBarra.y - fillTop - fillBottom));
        LimpiarRecurso(ref spriteRelleno, ref texRelleno);

        texRelleno = new Texture2D(4, altoRelleno, TextureFormat.RGBA32, false);
        texRelleno.filterMode = FilterMode.Point;

        for (int y = 0; y < altoRelleno; y++)
        {
            bool franjaBrillo = y >= altoRelleno - Mathf.Max(2, altoRelleno / 4);
            Color filaColor = franjaBrillo ? colorBrilloSuperiorRojo : colorRojoIntenso;
            for (int x = 0; x < 4; x++)
            {
                texRelleno.SetPixel(x, y, filaColor);
            }
        }

        texRelleno.Apply();
        spriteRelleno = Sprite.Create(texRelleno, new Rect(0, 0, 4, altoRelleno), new Vector2(0.5f, 0.5f), 100f);

        imagenRelleno.sprite = spriteRelleno;
        imagenRelleno.color = Color.white;
        imagenRelleno.type = Image.Type.Filled;
        imagenRelleno.fillMethod = Image.FillMethod.Horizontal;
        imagenRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;
        imagenRelleno.fillAmount = (float)vidaActual / Mathf.Max(1, vidaMaxima);
        imagenRelleno.raycastTarget = false;
    }

    public void InicializarVida(int maxVida)
    {
        vidaMaxima = Mathf.Max(1, maxVida);
        vidaActual = vidaMaxima;

        if (imagenRelleno == null)
        {
            ConstruirPorCodigo();
        }

        ActualizarVisualVida();
    }

    public void RecibirDaño(int nuevaVidaActual)
    {
        vidaActual = Mathf.Clamp(nuevaVidaActual, 0, vidaMaxima);

        if (imagenRelleno == null)
        {
            ConstruirPorCodigo();
        }

        ActualizarVisualVida();
    }

    private void ActualizarVisualVida()
    {
        if (imagenRelleno == null) return;

        imagenRelleno.type = Image.Type.Filled;
        imagenRelleno.fillMethod = Image.FillMethod.Horizontal;
        imagenRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;
        imagenRelleno.fillAmount = (float)vidaActual / Mathf.Max(1, vidaMaxima);
    }

    private void LimpiarRecurso(ref Sprite sp, ref Texture2D tex)
    {
        if (sp != null)
        {
            Destroy(sp);
            sp = null;
        }
        if (tex != null)
        {
            Destroy(tex);
            tex = null;
        }
    }

    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
        }

        LimpiarRecurso(ref spriteFondo, ref texFondo);
        LimpiarRecurso(ref spriteRelleno, ref texRelleno);
    }
}