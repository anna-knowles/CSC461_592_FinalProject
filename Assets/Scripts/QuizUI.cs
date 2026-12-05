using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizUI : MonoBehaviour
{
    public Image questionImage;
    public TMP_Text statementText;
    public TMP_Text promptText;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject feedbackPanel;
    public TMP_Text feedbackText;

    public void ShowQuestion(QuestionData q)
    {
        feedbackPanel.SetActive(false);
        questionImage.sprite = q.image;
        statementText.text = q.statement;
        //promptText.text = "True or False? Who made this?";
    }

    public void ShowReveal(QuestionData q, bool factRight, bool authorRight, int points, int totalScore)
    {
        feedbackPanel.SetActive(true);
        string fact = factRight ? "Fact: correct!" : "Fact: not quite.";
        string author = authorRight ? "Maker: correct!" : "Maker: not quite.";
        feedbackText.text = $"{fact}\n{author}\n+{points} points\n\n{q.explanation}";
        scoreText.text = "Score: " + totalScore;
    }

    public void ShowResults(int finalScore)
    {
        feedbackPanel.SetActive(true);
        feedbackText.text = "Game over!\nFinal score: " + finalScore;
    }

    public void SetScore(int s) { scoreText.text = "Score: " + s; }

    public void SetTimer(float t)
    {
        int s = Mathf.CeilToInt(Mathf.Max(0f, t));
        timerText.text = (s / 60) + ":" + (s % 60).ToString("00");
    }
}