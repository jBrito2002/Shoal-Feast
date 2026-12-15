using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Una fila de la tabla de controles: qué hace y con qué se hace.</summary>
[System.Serializable]
public class ControlEntry
{
    public string action;   // Lo que hace:  "Mover"
    public string input;    // Con qué:      "W A S D  /  Flechas"

    public ControlEntry() { }
    public ControlEntry(string action, string input)
    {
        this.action = action;
        this.input = input;
    }
}

/// <summary>Un bloque de la tabla con su título: "Movimiento", "Habilidades"...</summary>
[System.Serializable]
public class ControlGroup
{
    public string title;
    public List<ControlEntry> entries = new List<ControlEntry>();

    public ControlGroup() { }
    public ControlGroup(string title)
    {
        this.title = title;
    }
}

/// <summary>
/// Panel que muestra los controles del juego. Las filas NO están hechas a mano en la escena:
/// se construyen desde la lista "groups", así que añadir una habilidad nueva es añadir una línea
/// (en el Inspector o con AddControl), sin tocar el diseño del panel.
/// </summary>
public class ControlsPanel : MonoBehaviour
{
    [Header("Referencias de la escena")]
    [Tooltip("Lo que se muestra/oculta: el fondo oscuro que contiene la ventana.")]
    public GameObject panelRoot;
    [Tooltip("Contenedor con Vertical Layout Group donde se crean las filas.")]
    public RectTransform content;

    [Header("Contenido (editable)")]
    public List<ControlGroup> groups = new List<ControlGroup>();

    [Header("Estilo (opcional)")]
    [Tooltip("Vacío = la fuente por defecto de TextMeshPro. Arrastra la misma que usa el botón Play para que combine.")]
    public TMP_FontAsset font;
    public int headerSize = 44;
    public int rowSize = 34;
    public Color headerColor = new Color(0.55f, 0.85f, 1f, 1f);
    public Color actionColor = Color.white;
    public Color inputColor = new Color(1f, 0.85f, 0.4f, 1f);
    public float actionColumnWidth = 380f;
    public float inputColumnWidth = 480f;
    public float columnGap = 28f;

    public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

    /// <summary>Unity lo llama al añadir el componente: deja la lista ya llena y editable.</summary>
    void Reset()
    {
        groups = DefaultGroups();
    }

    static List<ControlGroup> DefaultGroups()
    {
        ControlGroup movement = new ControlGroup("Movimiento");
        movement.entries.Add(new ControlEntry("Mover", "W A S D  /  Flechas"));
        movement.entries.Add(new ControlEntry("Nadar hacia el cursor", "Mantener clic izquierdo"));

        // FUTURO: los grupos sin filas no se muestran. Cuando exista una habilidad,
        // añade aquí su fila (o en el Inspector). Ejemplo:
        //     abilities.entries.Add(new ControlEntry("Embestida", "Espacio"));
        ControlGroup abilities = new ControlGroup("Habilidades");

        return new List<ControlGroup> { movement, abilities };
    }

    void Awake()
    {
        Close();
    }

    void Update()
    {
        if (IsOpen && EscapePressed()) Close();
    }

    // ------------------------------------------------------------------ abrir / cerrar
    public void Open()
    {
        if (panelRoot == null)
        {
            Debug.LogWarning("ControlsPanel: falta asignar 'Panel Root' en el Inspector.", this);
            return;
        }
        if (content == null)
            Debug.LogWarning("ControlsPanel: falta asignar 'Content', el panel se abrirá vacío.", this);

        Rebuild();
        panelRoot.SetActive(true);
    }

    public void Close()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    // ------------------------------------------------------------------ API para el futuro
    /// <summary>Añade una fila desde código (crea el grupo si no existe). Útil para habilidades que se desbloquean.</summary>
    public void AddControl(string groupTitle, string action, string input)
    {
        ControlGroup group = groups.Find(g => g.title == groupTitle);
        if (group == null)
        {
            group = new ControlGroup(groupTitle);
            groups.Add(group);
        }
        group.entries.Add(new ControlEntry(action, input));

        if (IsOpen) Rebuild();
    }

    // ------------------------------------------------------------------ construcción de filas
    void Rebuild()
    {
        if (content == null) return;

        // Destroy se aplica al final del frame: se desactiva primero para que el layout lo ignore ya.
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject old = content.GetChild(i).gameObject;
            old.SetActive(false);
            Destroy(old);
        }

        foreach (ControlGroup group in groups)
        {
            if (group == null || group.entries == null || group.entries.Count == 0) continue;

            if (!string.IsNullOrEmpty(group.title)) AddHeader(group.title);
            foreach (ControlEntry entry in group.entries) AddRow(entry);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    void AddHeader(string title)
    {
        TMP_Text t = CreateText("Header", content, title, headerSize, headerColor, TextAlignmentOptions.Center);
        t.fontStyle = FontStyles.Bold;

        LayoutElement le = t.gameObject.AddComponent<LayoutElement>();
        le.minHeight = headerSize * 1.6f;   // aire sobre el encabezado
    }

    void AddRow(ControlEntry entry)
    {
        GameObject row = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        row.transform.SetParent(content, false);

        HorizontalLayoutGroup h = row.GetComponent<HorizontalLayoutGroup>();
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;
        h.childAlignment = TextAnchor.MiddleCenter;
        h.spacing = columnGap;

        // Acción a la derecha de su columna, tecla a la izquierda de la suya: queda una tabla centrada.
        TMP_Text action = CreateText("Action", row.transform, entry.action, rowSize, actionColor, TextAlignmentOptions.MidlineRight);
        SetWidth(action, actionColumnWidth);

        TMP_Text input = CreateText("Input", row.transform, entry.input, rowSize, inputColor, TextAlignmentOptions.MidlineLeft);
        SetWidth(input, inputColumnWidth);
    }

    TMP_Text CreateText(string objectName, Transform parent, string text, int size, Color color, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = alignment;
        t.raycastTarget = false;
        return t;
    }

    static void SetWidth(TMP_Text t, float width)
    {
        LayoutElement le = t.gameObject.AddComponent<LayoutElement>();
        le.minWidth = width;
        le.preferredWidth = width;
    }

    // ------------------------------------------------------------------ input (mismo patrón que PlayerController)
    static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}