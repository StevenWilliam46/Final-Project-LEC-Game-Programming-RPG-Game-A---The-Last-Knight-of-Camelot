using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Singleton manager yang menangani fade + perpindahan scene.
/// Letakkan script ini di GameObject "SceneTransitionManager" 
/// yang ada di setiap scene (atau pakai DontDestroyOnLoad).
/// 
/// SETUP:
/// 1. Buat GameObject "SceneTransitionManager" di scene
/// 2. Tambah script ini
/// 3. Buat Canvas (Screen Space - Overlay, Sort Order: 999)
///    └─ Panel (Image, warna hitam, alpha 0) → assign ke fadePanel
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("UI")]
    [Tooltip("Panel hitam fullscreen untuk efek fade")]
    public Image fadePanel;

    [Header("Transition Settings")]
    [Range(0.1f, 2f)]
    public float fadeDuration = 0.6f;

    // Nama spawn point yang akan dipakai saat masuk scene tujuan
    // Diset oleh TeleportZone sebelum load scene
    public static string TargetSpawnPointID { get; set; } = "DefaultSpawn";

    // ─────────────────────────────────────────────
    void Awake()
    {
        // Singleton pattern — satu instance per scene
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Pastikan panel mulai transparan
        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            c.a = 0f;
            fadePanel.color = c;
            fadePanel.raycastTarget = false;
        }
    }

    void Start()
    {
        // Fade-in saat scene baru dimuat
        StartCoroutine(FadeIn());
    }

    // ─────────────────────────────────────────────
    // PUBLIC API
    // ─────────────────────────────────────────────

    /// <summary>
    /// Panggil dari TeleportZone: fade out → load scene → fade in
    /// </summary>
    public void TransitionToScene(string sceneName, string spawnPointID = "DefaultSpawn")
    {
        TargetSpawnPointID = spawnPointID;
        StartCoroutine(TransitionRoutine(sceneName));
    }

    // ─────────────────────────────────────────────
    // COROUTINES
    // ─────────────────────────────────────────────

    IEnumerator TransitionRoutine(string sceneName)
    {
        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene(sceneName);
        // FadeIn() akan dipanggil otomatis di Start() scene baru
    }

    IEnumerator FadeOut()
    {
        if (fadePanel == null) yield break;
        fadePanel.raycastTarget = true;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            SetPanelAlpha(alpha);
            yield return null;
        }
        SetPanelAlpha(1f);
    }

    IEnumerator FadeIn()
    {
        if (fadePanel == null) yield break;
        SetPanelAlpha(1f);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            SetPanelAlpha(alpha);
            yield return null;
        }
        SetPanelAlpha(0f);
        fadePanel.raycastTarget = false;
    }

    void SetPanelAlpha(float alpha)
    {
        if (fadePanel == null) return;
        Color c = fadePanel.color;
        c.a = alpha;
        fadePanel.color = c;
    }
}
