using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct SlotGuardado
{
    public string nombreItem;
    public int cantidad;
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instancia;

    [Header("Visibilidad")]
    [Tooltip("Si es true, el panel del inventario inicia oculto al cargar escena")]
    public bool ocultarAlCargarEscena = true;

    [Tooltip("Destruye objetos llamados 'Canvas 1' y 'Canvas 2' si no pertenecen a este inventario")]
    public bool destruirCanvas1Y2 = true;

    [Header("Configuración")]
    [Tooltip("Número total de casillas que tendrá el inventario")]
    public int numeroDeSlots = 10;

    [Header("Referencias")]
    public Transform slotContainer;
    public GameObject slotPrefab;
    [Tooltip("Panel visual del inventario (ej. InventoryPanel). Si se deja vacío, se busca por nombre 'InventoryPanel'.")]
    public GameObject inventoryPanel;

    [Header("Catálogo de ítems para cargar partida")]
    [Tooltip("Arrastra aquí todos los ItemData de tu juego para poder recrearlos al cargar")]
    public List<ItemData> catalogoItems = new List<ItemData>();

    [Header("Diagnóstico")]
    public bool mostrarLogsPersistencia = true;

    private List<InventoryItem> slots = new List<InventoryItem>();

    private void Awake()
    {
        instancia = this;

        if (destruirCanvas1Y2)
        {
            LimpiarCanvas1Y2();
        }

        ResolverReferenciasUI();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            instancia = null;
        }
    }

    private void Start()
    {
        if (destruirCanvas1Y2)
        {
            LimpiarCanvas1Y2();
        }

        ResolverReferenciasUI();

        if (slots.Count == 0)
        {
            InicializarInventario();
        }

        if (ocultarAlCargarEscena && inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        instancia = this;

        if (destruirCanvas1Y2)
        {
            LimpiarCanvas1Y2();
        }

        ResolverReferenciasUI();

        if (slots.Count == 0)
        {
            InicializarInventario();
        }
        else
        {
            RefrescarLayoutSlots();
        }

        if (ocultarAlCargarEscena && inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    public void LimpiarCanvas1Y2()
    {
        GameObject[] todos = FindObjectsByType<GameObject>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in todos)
        {
            if (obj == null) continue;
            if (obj == gameObject || obj.transform.IsChildOf(transform) || transform.IsChildOf(obj.transform))
                continue;

            if (obj.name == "Canvas 1" || obj.name == "Canvas 2")
            {
                obj.SetActive(false);
                Destroy(obj);
            }
        }
    }

    private void ResolverReferenciasUI()
    {
        ResolverSlotContainer();

        if (inventoryPanel == null)
        {
            Transform[] hijosPropios = GetComponentsInChildren<Transform>(true);
            foreach (Transform t in hijosPropios)
            {
                if (t != null && t.name == "InventoryPanel")
                {
                    inventoryPanel = t.gameObject;
                    break;
                }
            }
        }
    }

    private void ResolverSlotContainer()
    {
        Transform[] hijosPropios = GetComponentsInChildren<Transform>(true);
        foreach (Transform t in hijosPropios)
        {
            if (t != null && t.name == "SlotContainer")
            {
                slotContainer = t;
                return;
            }
        }

        if (slotContainer == null)
        {
            Transform[] todos = FindObjectsByType<Transform>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            foreach (Transform t in todos)
            {
                if (t != null && t.name == "SlotContainer")
                {
                    slotContainer = t;
                    return;
                }
            }
        }
    }

    public void RefrescarLayoutSlots()
    {
        if (slotContainer == null) return;

        Canvas.ForceUpdateCanvases();

        RectTransform containerRect = slotContainer as RectTransform;
        if (containerRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);

            if (containerRect.parent is RectTransform parentRect)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
            }
        }
    }

    public void AbrirInventario()
    {
        ResolverReferenciasUI();
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(true);
            RefrescarLayoutSlots();
        }
    }

    public void CerrarInventario()
    {
        ResolverReferenciasUI();
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    public void AlternarInventario()
    {
        ResolverReferenciasUI();
        if (inventoryPanel != null)
        {
            bool nuevoEstado = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(nuevoEstado);
            if (nuevoEstado)
            {
                RefrescarLayoutSlots();
            }
        }
    }

    private void ReconstruirSlotsForzado()
    {
        if (slotContainer == null) return;

        for (int i = slotContainer.childCount - 1; i >= 0; i--)
        {
            Transform hijo = slotContainer.GetChild(i);
            hijo.gameObject.SetActive(false);
            hijo.SetParent(null);
            Destroy(hijo.gameObject);
        }

        slots.Clear();
        CrearSlots(numeroDeSlots);
    }

    public void InicializarInventario()
    {
        ResolverReferenciasUI();
        if (slotContainer == null) return;

        List<ItemData> itemsGuardados = new List<ItemData>();
        List<int> cantidadesGuardadas = new List<int>();

        foreach (var slot in slots)
        {
            if (slot != null && slot.itemActual != null)
            {
                itemsGuardados.Add(slot.itemActual);
                cantidadesGuardadas.Add(slot.cantidad);
            }
            else
            {
                itemsGuardados.Add(null);
                cantidadesGuardadas.Add(0);
            }
        }

        ReconstruirSlotsForzado();

        for (int i = 0; i < Mathf.Min(itemsGuardados.Count, slots.Count); i++)
        {
            if (itemsGuardados[i] != null)
            {
                slots[i].AsignarItem(itemsGuardados[i], cantidadesGuardadas[i]);
            }
        }

        RefrescarLayoutSlots();
    }

    public void CrearSlots(int cantidad)
    {
        if (slotPrefab == null || slotContainer == null) return;

        for (int i = 0; i < cantidad; i++)
        {
            GameObject nuevo = Instantiate(slotPrefab, slotContainer);
            nuevo.name = $"Slot_{i + 1}";
            nuevo.transform.localScale = Vector3.one;

            InventoryItem item = nuevo.GetComponent<InventoryItem>();
            if (item != null) slots.Add(item);
        }

        RefrescarLayoutSlots();
    }

    public bool AñadirItem(ItemData item, int cantidad = 1)
    {
        if (item == null)
        {
            Debug.LogWarning("Intentaste añadir un item null");
            return false;
        }

        if (slots.Count == 0)
        {
            InicializarInventario();
        }

        foreach (var slot in slots)
        {
            if (slot != null && slot.itemActual != null && slot.itemActual.nombreItem == item.nombreItem)
            {
                if (slot.cantidad < item.maxStack)
                {
                    slot.cantidad += cantidad;
                    slot.ActualizarUI();
                    return true;
                }
            }
        }

        foreach (var slot in slots)
        {
            if (slot != null && slot.itemActual == null)
            {
                slot.AsignarItem(item, cantidad);
                return true;
            }
        }

        Debug.Log("¡Inventario lleno!");
        return false;
    }

    public List<SlotGuardado> ObtenerSlotsGuardados()
    {
        List<SlotGuardado> lista = new List<SlotGuardado>();
        foreach (var slot in slots)
        {
            if (slot != null && slot.itemActual != null && slot.cantidad > 0)
            {
                lista.Add(new SlotGuardado
                {
                    nombreItem = slot.itemActual.nombreItem,
                    cantidad = slot.cantidad
                });

                if (mostrarLogsPersistencia)
                {
                    Debug.Log($"[ObtenerSlotsGuardados] Guardando '{slot.itemActual.nombreItem}' (x{slot.cantidad}) en escena '{SceneManager.GetActiveScene().name}'.");
                }
            }
            else
            {
                lista.Add(new SlotGuardado
                {
                    nombreItem = "",
                    cantidad = 0
                });
            }
        }
        return lista;
    }

    public void RestaurarSlotsGuardados(List<SlotGuardado> datosSlots)
    {
        if (datosSlots == null || datosSlots.Count == 0)
        {
            if (mostrarLogsPersistencia)
            {
                Debug.LogWarning("[RestaurarSlotsGuardados] datosSlots vino null o vacío; se omite para no perder ítems.");
            }
            return;
        }

        ResolverReferenciasUI();

        if (slotContainer == null)
        {
            Debug.LogWarning("RestaurarSlotsGuardados: no se encontró slotContainer.");
            return;
        }

        if (slots.Count != numeroDeSlots)
        {
            ReconstruirSlotsForzado();
        }

        for (int i = 0; i < Mathf.Min(datosSlots.Count, slots.Count); i++)
        {
            if (slots[i] == null)
                continue;

            slots[i].itemActual = null;
            slots[i].cantidad = 0;
            slots[i].ActualizarUI();

            string nombreBuscado = datosSlots[i].nombreItem;
            int cant = datosSlots[i].cantidad;

            if (!string.IsNullOrEmpty(nombreBuscado) && cant > 0)
            {
                ItemData encontrado = catalogoItems.Find(x => x != null && x.nombreItem == nombreBuscado);

                if (mostrarLogsPersistencia)
                {
                    Debug.Log($"[RestaurarSlotsGuardados] Slot {i}: guardado='{nombreBuscado}' (x{cant}) | Catalogo={(encontrado != null ? encontrado.name : "NULL")}");
                }

                if (encontrado != null)
                {
                    slots[i].AsignarItem(encontrado, cant);
                }
                else
                {
                    Debug.LogWarning($"RestaurarSlotsGuardados: no se encontró '{nombreBuscado}' en catalogoItems.");
                }
            }
        }

        RefrescarLayoutSlots();
    }

    public int ObtenerCantidadItem(ItemData item)
    {
        if (item == null)
            return 0;

        int total = 0;

        foreach (InventoryItem slot in slots)
        {
            if (slot != null && slot.itemActual == item)
            {
                total += slot.cantidad;
            }
        }

        return total;
    }

    public bool EliminarCantidadItem(ItemData item, int cantidadEliminar)
    {
        if (item == null || cantidadEliminar <= 0)
            return false;

        int disponible = ObtenerCantidadItem(item);

        if (disponible < cantidadEliminar)
        {
            Debug.LogWarning("No hay suficientes unidades de " + item.nombreItem);
            return false;
        }

        int restante = cantidadEliminar;

        foreach (InventoryItem slot in slots)
        {
            if (slot == null || slot.itemActual != item)
                continue;

            int cantidadQuitar = Mathf.Min(slot.cantidad, restante);

            slot.cantidad -= cantidadQuitar;
            restante -= cantidadQuitar;

            if (slot.cantidad <= 0)
            {
                slot.LimpiarSlot();
            }
            else
            {
                slot.ActualizarUI();
            }

            if (restante <= 0)
                break;
        }

        InventoryNavigation navegacion =
            FindFirstObjectByType<InventoryNavigation>();

        if (navegacion != null)
            navegacion.ActualizarPanelVisual();

        return true;
    }
}