using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PersistenciaCorazones : MonoBehaviour
{
    private static PersistenciaCorazones instance;

    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private string ultimaEscenaProcesada = "";

    void Awake()
    {
        canvas = GetComponentInChildren<Canvas>(true);
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        canvasGroup = GetComponentInChildren<CanvasGroup>(true);
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            AsegurarVisibilidadYCamara();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (instance != this)
            return;

        AsegurarVisibilidadYCamara();

        // Evita duplicar el reinicio si se dispara más de una vez para la misma carga inmediata
        if (ultimaEscenaProcesada != scene.name || mode == LoadSceneMode.Single)
        {
            ultimaEscenaProcesada = scene.name;
            ReiniciarLlavesEnCambioDeMapa();
        }
    }

    private void AsegurarVisibilidadYCamara()
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (canvas != null)
        {
            if (!canvas.gameObject.activeSelf)
                canvas.gameObject.SetActive(true);

            if (!canvas.enabled)
                canvas.enabled = true;

            if (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
            {
                canvas.worldCamera = Camera.main;
            }
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
    }

    private void ReiniciarLlavesEnCambioDeMapa()
    {
        // 1. Busca componentes en la escena que manejen llaves y pone sus contadores en 0 si existen
        MonoBehaviour[] todosLosScripts = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        string[] nombresCamposLlaves = {
            "llaves", "llavesActuales", "cantidadLlaves", "numLlaves",
            "keys", "currentKeys", "keyCount"
        };

        foreach (MonoBehaviour mb in todosLosScripts)
        {
            if (mb == null) continue;

            Type tipo = mb.GetType();
            if (!tipo.Name.ToLower().Contains("llave") &&
                !tipo.Name.ToLower().Contains("key") &&
                !tipo.Name.ToLower().Contains("transporte") &&
                !tipo.Name.ToLower().Contains("jugador") &&
                !tipo.Name.ToLower().Contains("caminar") &&
                !tipo.Name.ToLower().Contains("progreso"))
            {
                continue;
            }

            foreach (string nombreCampo in nombresCamposLlaves)
            {
                FieldInfo campo = tipo.GetField(nombreCampo, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (campo != null && campo.FieldType == typeof(int))
                {
                    campo.SetValue(campo.IsStatic ? null : mb, 0);
                }

                PropertyInfo prop = tipo.GetProperty(nombreCampo, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop != null && prop.CanWrite && prop.PropertyType == typeof(int))
                {
                    prop.SetValue(prop.GetMethod.IsStatic ? null : mb, 0);
                }
            }
        }

        // 2. Si dentro de este HUD hay algún objeto llamado UI_Llaves, resetea textos numéricos a "0"
        Transform uiLlaves = transform.Find("UI_Llaves");
        if (uiLlaves != null)
        {
            foreach (Text txt in uiLlaves.GetComponentsInChildren<Text>(true))
            {
                if (txt.text.Contains("/"))
                {
                    string[] partes = txt.text.Split('/');
                    if (partes.Length == 2)
                        txt.text = "0/" + partes[1].Trim();
                }
                else
                {
                    txt.text = "0";
                }
            }
        }
    }
}