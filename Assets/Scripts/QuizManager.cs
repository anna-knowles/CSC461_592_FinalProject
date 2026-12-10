using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public List<QuestionData> questions;
    public QuizUI ui;
    public PodiumButton[] choiceButtons;   // True, False, AI, Human only
    public GameObject playAgainButton;     // shown only when the round ends
    public float revealSeconds = 6f;

    [Header("Answer Sounds")]
    public AudioClip correctAnswerSound;
    public AudioClip incorrectAnswerSound;

    public AudioClip applauseSound;

    [Header("End Game Celebration")]
    public AnimalAnimation[] animals;

    public float applauseStartTime = 2f;
    public float applauseLength = 4f;

    public float roundSeconds = 120f;
    float timeLeft;
    bool timerRunning;
    bool gameOver;
    public bool CanAnswer { get; private set; }

    int index, score, streak;
    bool? pickedTrue, pickedAI;

    public int questionsPerRound = 10;
    int roundCount;

    void Start()
    {
        if (questions == null || questions.Count == 0)
        {
            Debug.LogError("QuizManager: no questions assigned!");
            return;
        }
        StartRound();
    }

    void StartRound()
    {
        StopAllCoroutines();
        index = 0;
        score = 0;
        streak = 0;
        gameOver = false;
        timeLeft = roundSeconds;
        if (playAgainButton != null) playAgainButton.SetActive(false);
        Shuffle();
        Shuffle();
        roundCount = Mathf.Min(questionsPerRound, questions.Count);
      
        ShowCurrent();
    }

    void ShowCurrent()
    {
        pickedTrue = pickedAI = null;
        foreach (var b in choiceButtons) b.SetSelected(false);
        ui.ShowQuestion(questions[index]);
        ui.SetScore(score);
        ui.SetTimer(timeLeft);
        CanAnswer = true;
        timerRunning = true;
    }

    public void OnButtonPressed(ButtonKind kind)
    {
        // Play Again only works once the round is over
        if (kind == ButtonKind.PlayAgain)
        {
            if (gameOver) StartRound();
            return;
        }

        if (!CanAnswer) return;
        Debug.Log("Pressed: " + kind);

        switch (kind)
        {
            case ButtonKind.True: pickedTrue = true; break;
            case ButtonKind.False: pickedTrue = false; break;
            case ButtonKind.AI: pickedAI = true; break;
            case ButtonKind.Human: pickedAI = false; break;
        }

        // Auto-submit once both answers are picked
        if (pickedTrue != null && pickedAI != null)
            StartCoroutine(SubmitAfterDelay());
    }

    IEnumerator SubmitAfterDelay()
    {
        timerRunning = false;
        CanAnswer = false;                       // stops extra presses during the pause
        yield return new WaitForSeconds(0.6f);   // lets the kid see their second pick sink
        SubmitAnswer();
    }

    void SubmitAnswer()
    {
        timerRunning = false;
        if (pickedTrue == null || pickedAI == null) return;

        CanAnswer = false;
        var q = questions[index];
        bool factRight = pickedTrue == q.factIsTrue;
        bool authorRight = pickedAI == q.madeByAI;

        if (factRight && authorRight)
        {
            if (correctAnswerSound != null)
                AudioSource.PlayClipAtPoint(correctAnswerSound, Camera.main.transform.position);
        }
        else
        {
            if (incorrectAnswerSound != null)
                AudioSource.PlayClipAtPoint(incorrectAnswerSound, Camera.main.transform.position);
        }

        int points = 0;
        if (factRight) points += 100;
        if (authorRight) points += 100;
        if (factRight && authorRight) { streak++; points += 50 * streak; }
        else streak = 0;

        score += points;
        ui.ShowReveal(q, factRight, authorRight, points, score);
        StartCoroutine(NextAfterDelay());
    }

    IEnumerator NextAfterDelay()
    {
        yield return new WaitForSeconds(revealSeconds);
        index++;
        if (index >= roundCount)
            EndRound();
        else
            ShowCurrent();
    }

    void Update()
    {
        if (!timerRunning || !CanAnswer) return;   // clock pauses during the reveal
        timeLeft -= Time.deltaTime;
        ui.SetTimer(timeLeft);
        if (timeLeft <= 0f) EndRound();
    }

    void EndRound()
    {
        Debug.Log("END ROUND CALLED");
        StopAllCoroutines();
        timerRunning = false;
        CanAnswer = false;
        gameOver = true;
        ui.SetTimer(Mathf.Max(0f, timeLeft));
        ui.ShowResults(score);
        if (applauseSound != null)
        {
            StartCoroutine(PlayApplause());
        }
        foreach (AnimalAnimation animal in animals)
        {
            if (animal != null)
                animal.Celebrate();
        }
        if (playAgainButton != null) playAgainButton.SetActive(true);
    }


    IEnumerator PlayApplause()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.clip = applauseSound;
        source.spatialBlend = 0f;
        source.time = applauseStartTime;
        source.Play();

        yield return new WaitForSeconds(applauseLength);

        Destroy(source);
    }

    void Shuffle()
    {
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            var temp = questions[i];
            questions[i] = questions[j];
            questions[j] = temp;
        }
    }
}