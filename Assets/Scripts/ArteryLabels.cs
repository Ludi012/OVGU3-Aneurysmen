// ArteryLabels.cs
// Shows / hides artery name labels on an OBJ exported by the Artery Labeler.
//
// How it works
// - The labeled OBJ contains one small sphere per annotation, as its own object named
//   "LBL_<name>" (e.g. "LBL_Basilar_Artery"). When Unity imports the OBJ, each of those
//   becomes a child GameObject with that name.
// - On Start this script finds those children and creates a 3D text label (TextMeshPro)
//   above each sphere, with a thin line pointing to it. Labels always face the camera.
// - Press the toggle key (L by default) to show/hide all labels, or call ShowLabels(bool) /
//   ToggleLabels() from a UI Toggle, a Button or a VR controller action.
//
// Setup
// 1. Requires TextMeshPro (Window > TextMeshPro > Import TMP Essential Resources once).
// 2. Drag the labeled .obj into the scene, add this component to its root GameObject. Done.
//
// Works with the legacy Input Manager and with the new Input System.

using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
public class ArteryLabels : MonoBehaviour
{
    [Header("Markers in the OBJ")]
    [Tooltip("Objects whose name starts with this prefix are treated as label markers.")]
    public string markerPrefix = "LBL_";
    [Tooltip("Hide the small marker spheres together with the labels.")]
    public bool hideMarkersWithLabels = true;

    [Header("Visibility")]
    public bool visibleOnStart = true;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    public Key toggleKey = Key.L;
#else
    public KeyCode toggleKey = KeyCode.L;
#endif

    [Header("Appearance")]
    [Tooltip("Text height as a fraction of the model size.")]
    [Range(0.005f, 0.2f)] public float textHeight = 0.035f;
    [Tooltip("Distance from the marker to the label, as a fraction of the model size.")]
    [Range(0f, 0.5f)] public float labelOffset = 0.06f;
    [Tooltip("Draw labels on top of the geometry so they are never hidden behind vessels.")]
    public bool alwaysOnTop = true;
    public bool drawLeaderLine = true;
    public Color textColor = Color.white;
    [Tooltip("Color the leader line by artery name (same palette as the web labeler).")]
    public bool colorByName = true;
    public Color defaultLineColor = new Color(0.35f, 0.66f, 1f);

    [Header("Camera (empty = Camera.main)")]
    public Camera targetCamera;

    class Label
    {
        public string name;
        public Transform marker;
        public Renderer markerRenderer;
        public GameObject root;
        public TextMeshPro text;
        public LineRenderer line;
    }

    readonly List<Label> labels = new List<Label>();
    bool visible;
    float modelSize = 1f;

    public bool LabelsVisible => visible;
    public IReadOnlyList<string> LabelNames => labels.ConvertAll(l => l.name);

    void Start()
    {
        BuildLabels();
        ShowLabels(visibleOnStart);
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame) ToggleLabels();
#else
        if (Input.GetKeyDown(toggleKey)) ToggleLabels();
#endif
    }

    void LateUpdate()
    {
        if (!visible) return;
        var cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null) return;
        foreach (var l in labels)
        {
            if (l.marker == null) continue;
            Vector3 anchor = MarkerCenter(l);
            l.root.transform.position = anchor + Vector3.up * (labelOffset * modelSize);
            // Billboard: face the camera, keep the text upright.
            l.root.transform.rotation = Quaternion.LookRotation(l.root.transform.position - cam.transform.position, cam.transform.up);
            if (l.line != null)
            {
                l.line.SetPosition(0, anchor);
                l.line.SetPosition(1, l.root.transform.position - Vector3.up * (textHeight * modelSize * 0.6f));
            }
        }
    }

    // ---------- Public API (hook these to UI / VR input) ----------

    /// <summary>Show or hide all labels. Use as a UI Toggle's "On Value Changed (bool)" target.</summary>
    public void ShowLabels(bool show)
    {
        visible = show;
        foreach (var l in labels)
        {
            if (l.root != null) l.root.SetActive(show);
            if (l.line != null) l.line.gameObject.SetActive(show);
            if (hideMarkersWithLabels && l.markerRenderer != null) l.markerRenderer.enabled = show;
        }
    }

    /// <summary>Flip visibility. Use as a Button's "On Click" target.</summary>
    public void ToggleLabels() => ShowLabels(!visible);

    /// <summary>Show or hide a single label by its name (e.g. "Basilar Artery").</summary>
    public void SetLabelVisible(string labelName, bool show)
    {
        foreach (var l in labels)
        {
            if (!string.Equals(l.name, labelName, System.StringComparison.OrdinalIgnoreCase)) continue;
            l.root.SetActive(show && visible);
            if (l.line != null) l.line.gameObject.SetActive(show && visible);
            if (hideMarkersWithLabels && l.markerRenderer != null) l.markerRenderer.enabled = show && visible;
        }
    }

    /// <summary>Recreate the labels (e.g. after re-importing the OBJ or changing settings).</summary>
    [ContextMenu("Rebuild labels")]
    public void BuildLabels()
    {
        Clear();
        modelSize = ComputeModelSize();
        var container = new GameObject("ArteryLabels (generated)").transform;
        container.SetParent(transform, false);

        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            int idx = t.name.IndexOf(markerPrefix, System.StringComparison.Ordinal);
            if (idx < 0 || t == container) continue;
            var r = t.GetComponent<Renderer>();
            if (r == null) continue; // only mesh objects are markers
            string labelName = PrettyName(t.name.Substring(idx + markerPrefix.Length));

            var l = new Label { name = labelName, marker = t, markerRenderer = r };
            l.root = new GameObject("Label " + labelName);
            l.root.transform.SetParent(container, true);

            l.text = l.root.AddComponent<TextMeshPro>();
            l.text.text = labelName;
            l.text.alignment = TextAlignmentOptions.Center;
            l.text.enableWordWrapping = false;
            l.text.color = textColor;
            l.text.fontStyle = FontStyles.Bold;
            l.text.outlineWidth = 0.25f;
            l.text.outlineColor = new Color32(0, 0, 0, 230);
            if (alwaysOnTop)
            {
                var overlay = Shader.Find("TextMeshPro/Distance Field Overlay");
                if (overlay != null) l.text.fontMaterial.shader = overlay;
            }
            // Scale the text so its height is textHeight * model size, whatever the font.
            l.text.fontSize = 10;
            l.text.ForceMeshUpdate();
            float h = Mathf.Max(l.text.textBounds.size.y, 1e-4f);
            l.root.transform.localScale = Vector3.one * (textHeight * modelSize / h);

            if (drawLeaderLine)
            {
                var lineGo = new GameObject("Line " + labelName);
                lineGo.transform.SetParent(container, true);
                l.line = lineGo.AddComponent<LineRenderer>();
                l.line.positionCount = 2;
                l.line.useWorldSpace = true;
                l.line.widthMultiplier = modelSize * 0.003f;
                l.line.material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color"));
                var c = colorByName ? ColorForName(labelName) : defaultLineColor;
                l.line.startColor = l.line.endColor = c;
                l.line.material.color = c;
            }
            labels.Add(l);
        }
        if (labels.Count == 0)
            Debug.LogWarning($"[ArteryLabels] No child objects starting with \"{markerPrefix}\" found under {gameObject.name}. " +
                             "Is this an OBJ exported by the Artery Labeler with annotations?", this);
        LateUpdate();
    }

    // ---------- Helpers ----------

    void Clear()
    {
        var old = new List<GameObject>();
        foreach (Transform child in transform)
            if (child.name == "ArteryLabels (generated)") old.Add(child.gameObject);
        foreach (var go in old)
        {
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
        }
        labels.Clear();
    }

    static Vector3 MarkerCenter(Label l) =>
        l.markerRenderer != null ? l.markerRenderer.bounds.center : l.marker.position;

    float ComputeModelSize()
    {
        var rs = GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return 1f;
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return Mathf.Max(b.size.magnitude, 1e-3f);
    }

    // "Basilar_Artery_2" -> "Basilar Artery" (the _2 suffix only makes duplicate names unique).
    static string PrettyName(string raw)
    {
        raw = Regex.Replace(raw, @"_\d+$", "");
        return raw.Replace('_', ' ').Trim();
    }

    static readonly Dictionary<string, string> NameColors = new Dictionary<string, string>
    {
        { "aneurysm", "#ff3b3b" }, { "basilar", "#3f8cff" }, { "ba", "#3f8cff" },
        { "vertebral", "#2ec4b6" }, { "va", "#2ec4b6" }, { "internal", "#f4a259" }, { "ica", "#f4a259" },
        { "middle", "#9b5de5" }, { "mca", "#9b5de5" }, { "aca", "#00bbf9" }, { "pca", "#00f5d4" },
        { "posterior cerebral", "#00f5d4" }, { "anterior cerebral", "#00bbf9" },
        { "superior", "#8ac926" }, { "sca", "#8ac926" }, { "posterior inferior", "#ff924c" }, { "pica", "#ff924c" },
        { "anterior inferior", "#c77dff" }, { "aica", "#c77dff" },
        { "anterior communicating", "#fee440" }, { "acoma", "#fee440" },
        { "posterior communicating", "#f15bb5" }, { "pcoma", "#f15bb5" },
    };

    Color ColorForName(string n)
    {
        n = n.ToLowerInvariant();
        string best = null;
        foreach (var k in NameColors.Keys)
            if ((n == k || n.StartsWith(k + " ")) && (best == null || k.Length > best.Length)) best = k;
        return best != null && ColorUtility.TryParseHtmlString(NameColors[best], out var c) ? c : defaultLineColor;
    }
}
