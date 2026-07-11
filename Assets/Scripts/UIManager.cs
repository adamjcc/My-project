using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    int score;

    public TMP_Text ScoreText; // helps you control a UI text with your PlayerCapsule through PlayerScript

    public GameObject MenuPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreText.text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = $"{score}";
    }

    public void ShowMenu(bool isVisible)
    {
        MenuPanel.SetActive(isVisible);

        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;

        Cursor.visible = isVisible;
    }

    public void SetScore(int newScore)
    {
        score = newScore;
    }

    public void IncrementScore()
    {
        score++;
        print("Increment");
    }
}
