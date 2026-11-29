using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeCodigoMapa : MonoBehaviour
{
    [Header("Fade de Entrada al Mapa")]
    [Range(0.1f, 5f)]
    public float duracion = 0.8f;

    [Tooltip("Orden muy alto para quedar por encima de todo")]
    public int sortingOrderEncimaDeTodo = 32767;

    [Header("Canvas Persistentes (DontDestroyOnLoad)")]
    [Tooltip("Inicia desactivados y luego aparecen suave durante el fade")]
    public bool fadeSuaveEnCanvasPersistentes = true;

    private GameObject objetoOverlay;
    private Image imagenNegra;
    private readonly List<CanvasGroup> gruposPersistentes = new List<CanvasGroup>();

    private void Awake()
    {
        CrearOverlayEncimaDeTodo();
        SetAlphaNegro(1f);

        if (fadeSuaveEnCanvasPersistentes)
        {
            PrepararYDesactivarCanvasPersistentes();
        }
    }

    private void Start()
    {
        if (imagenNegra != null)
            StartCoroutine(RutinaFadeEntrada());
        else
            ActivarPersistentesCompletos();
    }

    private void PrepararYDesactivarCanvasPersistentes()
    {
        gruposPersistentes.Clear();

        GameObject marcadorTemporal = new GameObject("MarcadorDontDestroy");
        DontDestroyOnLoad(marcadorTemporal);
        Scene escenaDontDestroy = marcadorTemporal.scene;
        Destroy(marcadorTemporal);

        if (!escenaDontDestroy.IsValid())
            return;

        GameObject[] raices = escenaDontDestroy.GetRootGameObjects();
        foreach (GameObject raiz in raices)
        {
            if (raiz == null || raiz == gameObject || raiz == objetoOverlay)
                continue;

            Canvas[] canvases = raiz.GetComponentsInChildren<Canvas>(true);
            foreach (Canvas c in canvases)
            {
                if (c == null || c.gameObject == objetoOverlay)
                    continue;

                CanvasGroup grupo = c.GetComponent<CanvasGroup>();
                if (grupo == null)
                    grupo = c.gameObject.AddComponent<CanvasGroup>();

                grupo.alpha = 0f;
                grupo.blocksRaycasts = false;
                grupo.interactable = false;

                // Iniciar desactivado para que no asome antes de tiempo
                c.gameObject.SetActive(false);

                if (!gruposPersistentes.Contains(grupo))
                    gruposPersistentes.Add(grupo);
            }
        }
    }

    private void CrearOverlayEncimaDeTodo()
    {
        objetoOverlay = new GameObject("FadeOverlayCodigo");
        objetoOverlay.transform.SetParent(transform, false);

        Canvas canvas = objetoOverlay.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = sortingOrderEncimaDeTodo;

        GameObject goImagen = new GameObject("PantallaNegra");
        goImagen.transform.SetParent(objetoOverlay.transform, false);

        imagenNegra = goImagen.AddComponent<Image>();
        imagenNegra.color = Color.black;
        imagenNegra.raycastTarget = false;

        RectTransform rect = imagenNegra.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private IEnumerator RutinaFadeEntrada()
    {
        SetAlphaNegro(1f);

        // Activar los Canvas ya con alpha = 0 antes de empezar a subirlos
        PrepararAlphaPersistentes(0f, interactuable: false);

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracion);

            SetAlphaNegro(1f - progreso);
            SetAlphaPersistentes(progreso, interactuable: false);

            yield return null;
        }

        SetAlphaNegro(0f);
        ActivarPersistentesCompletos();

        if (objetoOverlay != null)
            Destroy(objetoOverlay);
    }

    private void SetAlphaNegro(float alpha)
    {
        if (imagenNegra == null) return;
        Color c = imagenNegra.color;
        c.a = alpha;
        imagenNegra.color = c;
    }

    private void PrepararAlphaPersistentes(float alpha, bool interactuable)
    {
        for (int i = gruposPersistentes.Count - 1; i >= 0; i--)
        {
            CanvasGroup grupo = gruposPersistentes[i];
            if (grupo == null)
            {
                gruposPersistentes.RemoveAt(i);
                continue;
            }

            if (!grupo.gameObject.activeSelf)
                grupo.gameObject.SetActive(true);

            grupo.alpha = alpha;
            grupo.blocksRaycasts = interactuable;
            grupo.interactable = interactuable;
        }
    }

    private void SetAlphaPersistentes(float alpha, bool interactuable)
    {
        for (int i = gruposPersistentes.Count - 1; i >= 0; i--)
        {
            CanvasGroup grupo = gruposPersistentes[i];
            if (grupo == null)
            {
                gruposPersistentes.RemoveAt(i);
                continue;
            }

            if (!grupo.gameObject.activeSelf)
                grupo.gameObject.SetActive(true);

            grupo.alpha = alpha;
            grupo.blocksRaycasts = interactuable;
            grupo.interactable = interactuable;
        }
    }

    private void ActivarPersistentesCompletos()
    {
        SetAlphaPersistentes(1f, interactuable: true);
    }
}