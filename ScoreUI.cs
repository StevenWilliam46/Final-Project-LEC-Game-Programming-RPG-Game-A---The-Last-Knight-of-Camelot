using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text scoreText;
    
    [Header("Popup Settings")]
    public TMP_Text popupText; // Text "+10" yang muncul saat kill
    public float popupDuration = 1f;

    private int displayedScore = 0;
    private int targetScore = 0;
    private float popupTimer = 0f;

    void Update()
    {
        // Ambil score dari ScoreManager
        if (ScoreManager.Instance != null)
            targetScore = ScoreManager.Instance.GetScore();

        // Animasi score naik perlahan
        if (displayedScore < targetScore)
        {
            displayedScore += Mathf.CeilToInt((targetScore - displayedScore) * Time.deltaTime * 5f);
            if (displayedScore > targetScore) displayedScore = targetScore;
        }

        scoreText.text = "Score: " + displayedScore;

        // Popup timer
        if (popupTimer > 0)
        {
            popupTimer -= Time.deltaTime;
            popupText?.gameObject.SetActive(true);
            // Fade out popup
            if (popupText != null)
            {
                Color c = popupText.color;
                c.a = popupTimer / popupDuration;
                popupText.color = c;
            }
        }
        else
        {
            popupText?.gameObject.SetActive(false);
        }
    }

    // Panggil dari ScoreManager saat score bertambah
    public void ShowPopup(int amount)
    {
        if (popupText != null)
        {
            popupText.text = "+" + amount;
            popupText.color = new Color(1f, 0.8f, 0f, 1f); // warna kuning
            popupTimer = popupDuration;
        }
    }
}