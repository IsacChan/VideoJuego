using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomManager : MonoBehaviour
{
    [Header("Configuración de Spawner (Enemigos y Puntos)")]
    [SerializeField] private List<GameObject> enemigosPrefabs = new List<GameObject>();
    [SerializeField] private List<Transform> puntosDeSpawn = new List<Transform>();

    [Header("Cofre de Recompensa")]
    [SerializeField] private GameObject cofreDeSala;

    private SpriteRenderer spriteCofre;
    private Collider2D colisionCofre;

    private List<GameObject> enemigosInstanciados = new List<GameObject>();
    private bool salaIniciada = false;
    private bool cofreActivado = false;

    [Header("Sistema de guardado")]
    [SerializeField] private string idSala = ""; // Se autogenera limpio por escena

    private void Awake()
    {
        if (string.IsNullOrEmpty(idSala))
        {
            idSala = SceneManager.GetActiveScene().name + "_" + gameObject.name;
        }
    }

    private void Start()
    {
        if (cofreDeSala != null)
        {
            spriteCofre = cofreDeSala.GetComponent<SpriteRenderer>();
            colisionCofre = cofreDeSala.GetComponent<Collider2D>();

            if (spriteCofre != null)
                spriteCofre.enabled = false;

            if (colisionCofre != null)
                colisionCofre.enabled = false;
        }

        StartCoroutine(InicializarSalaDespuesDeCargar());
    }

    private IEnumerator InicializarSalaDespuesDeCargar()
    {
        yield return null;

        bool completada = ProgresoMundo.EstaCompletado(idSala);
        Debug.Log($"[RoomManager] {idSala} | completada={completada} | prefabs={enemigosPrefabs.Count} | spawns={puntosDeSpawn.Count}");

        if (completada)
        {
            salaIniciada = true;
            cofreActivado = true;

            RestaurarCofre();

            Debug.Log("Sala completada restaurada: " + idSala);
            yield break;
        }

        SpawnearEnemigos();
    }

    private void SpawnearEnemigos()
    {
        if (enemigosPrefabs.Count == 0 || puntosDeSpawn.Count == 0)
        {
            Debug.LogWarning($"[RoomManager] {idSala} sin prefabs o sin puntos de spawn asignados.");
            return;
        }

        foreach (Transform punto in puntosDeSpawn)
        {
            if (punto != null && enemigosPrefabs.Count > 0)
            {
                GameObject prefabAleatorio = enemigosPrefabs[Random.Range(0, enemigosPrefabs.Count)];
                GameObject enemigoCreado = Instantiate(prefabAleatorio, punto.position, Quaternion.identity);
                enemigosInstanciados.Add(enemigoCreado);
            }
        }

        salaIniciada = true;
        Debug.Log("Enemigos nacidos en sala: " + idSala);
    }

    private void Update()
    {
        if (!salaIniciada || cofreActivado) return;

        enemigosInstanciados.RemoveAll(enemigo => enemigo == null);

        if (enemigosInstanciados.Count == 0)
        {
            LiberarCofre();
        }
    }

    private void LiberarCofre()
    {
        cofreActivado = true;
        ProgresoMundo.Registrar(idSala);

        if (cofreDeSala == null)
            return;

        ChestRoomKey llave = cofreDeSala.GetComponent<ChestRoomKey>();
        if (llave != null && llave.LlaveRecogida)
        {
            cofreDeSala.SetActive(false);
            return;
        }

        if (!cofreDeSala.activeSelf)
            cofreDeSala.SetActive(true);

        if (spriteCofre != null)
            spriteCofre.enabled = true;

        if (colisionCofre != null)
            colisionCofre.enabled = true;

        Collider2D[] colliders = cofreDeSala.GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            if (col != null)
                col.enabled = true;
        }

        Debug.Log("¡Sala despejada! El cofre ha aparecido en " + idSala);
    }

    private void RestaurarCofre()
    {
        if (cofreDeSala == null)
            return;

        ChestRoomKey llave = cofreDeSala.GetComponent<ChestRoomKey>();
        if (llave != null && llave.LlaveRecogida)
        {
            cofreDeSala.SetActive(false);
            Debug.Log("Cofre especial ya recogido en " + idSala);
            return;
        }

        if (!cofreDeSala.activeSelf)
            cofreDeSala.SetActive(true);

        if (spriteCofre != null)
            spriteCofre.enabled = true;

        if (colisionCofre != null)
            colisionCofre.enabled = true;

        Collider2D[] colliders = cofreDeSala.GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            if (col != null)
                col.enabled = true;
        }
    }
}