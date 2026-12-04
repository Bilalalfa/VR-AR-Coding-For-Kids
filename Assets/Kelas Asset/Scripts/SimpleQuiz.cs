using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleQuiz : MonoBehaviour
{
    [System.Serializable]
    public class QuestionData
    {
        public string question;
        public string[] answers;
        public int correctAnswer;
    }

    public QuestionData[] questions;

    public TMP_Text questionText;
    public TMP_Text resultText;
    public Button[] answerButtons;
    public TMP_Text[] answerLabels;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip finishSound;

    private int currentQuestion = 0;
    private int score = 0;
    private bool waitingNext = false;

    void Start()
    {
        SetupButtons();
        ShowQuestion();
    }

    void SetupButtons()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(index));
        }
    }

    void ShowQuestion()
    {
        if (questions == null || questions.Length == 0)
        {
            questionText.text = "Belum ada soal";
            if (resultText != null) resultText.text = "";
            HideAllAnswers();
            return;
        }

        if (currentQuestion >= questions.Length)
        {
            EndQuiz();
            return;
        }

        QuestionData q = questions[currentQuestion];
        questionText.text = q.question;

        if (resultText != null)
            resultText.text = "";

        int count = Mathf.Min(answerButtons.Length, answerLabels.Length, q.answers.Length);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < count)
            {
                answerButtons[i].gameObject.SetActive(true);
                answerButtons[i].interactable = true;

                answerLabels[i].gameObject.SetActive(true);
                answerLabels[i].text = q.answers[i];
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false);

                if (i < answerLabels.Length)
                {
                    answerLabels[i].text = "";
                    answerLabels[i].gameObject.SetActive(false);
                }
            }
        }
    }

    void CheckAnswer(int selectedAnswer)
    {
        if (waitingNext) return;
        if (currentQuestion >= questions.Length) return;

        QuestionData q = questions[currentQuestion];

        if (selectedAnswer == q.correctAnswer)
        {
            score++;
            if (resultText != null) resultText.text = "Correct!";
            PlaySound(correctSound);
        }
        else
        {
            if (resultText != null) resultText.text = "Wrong!";
            PlaySound(wrongSound);
        }

        HideAllAnswers();

        waitingNext = true;
        Invoke(nameof(NextQuestion), 1.2f);
    }

    void NextQuestion()
    {
        waitingNext = false;
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            EndQuiz();
        }
    }

    void EndQuiz()
    {
        HideAllAnswers();

        if (questionText != null)
            questionText.text = "Finish";

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "Your score: " + score + "/" + questions.Length;
        }

        PlaySound(finishSound);
    }

    void HideAllAnswers()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < answerLabels.Length; i++)
        {
            answerLabels[i].text = "";
            answerLabels[i].gameObject.SetActive(false);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}