using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionBoard : NetworkBehaviour
{
    [Serializable]
    struct Question
    {
        public string question;
        public List<string> answers;
        public int correctAnswer;
        [HideInInspector] public List<int> playerAnswers;

        public string GetAnswer() { return answers[correctAnswer]; }
    }
    enum Stage { Demo, Question, Answer }

    [SerializeField] GameObject questionCanvas;
    [SerializeField] TMP_Text timerText;
    [SerializeField] GameObject timerObject;
    [SerializeField] GameObject startObject;
    [SerializeField] int timerTimeInSeconds;
    DataContainer setupValues;
    [SyncVar] int timer = 0;
    Stage demoStage = Stage.Demo;
    [SyncVar] int answerCount = 0;
    [SyncVar] bool timerActive = false;

    [SerializeField] Question[] questions;

    [Header("Animation settings")]
    [SerializeField] Animator animator;
    [SerializeField] string[] animationNames;

    [Header("Question Objects")]
    [SerializeField] GameObject questionObject;
    [SerializeField] TMP_Text questionText;
    [SerializeField] TMP_Text[] choisesText;
    int questionIndex = 0;

    [Header("Answer Objects")]
    [SerializeField] GameObject answerObject;
    [SerializeField] TMP_Text answerText;
    [SerializeField] Button continueButton;
    [SerializeField] TMP_Text[] answerChoises;
    [SerializeField] GameObject[] answerCounts;
    [SerializeField] GameObject[] correctMarkers;

    [HideInInspector] public Transform localPlayer;
    bool hasAnswered = false;
    int previousAnswer = 0;

    private void Start()
    {
        if (isServer)
        {
            setupValues = GameObject.Find("Data").GetComponent<DataContainer>();
            questionCanvas.transform.position = setupValues.canvasPosition;
            return;
        }
        startObject.SetActive(false);
    }

    private void Update()
    {
        questionCanvas.transform.LookAt(localPlayer, Vector3.up);
        questionCanvas.transform.Rotate(0, 180, 0);
        timerObject.SetActive(timerActive);
        if (timerObject.activeInHierarchy) { timerText.text = timer.ToString(); }
    }

    public void StartAnimation()
    {
        if (!isServer) { return; }
        RPCStartAnimation();

        animator.Play(animationNames[questionIndex]);
    }

    [ClientRpc]
    void RPCStartAnimation()
    {
        startObject.SetActive(false);
    }

    public void OnAnswerSelect(int answer)
    {
        if(hasAnswered)
        {
            CMDOnAnswerChange(answer, previousAnswer);
        }
        else
        {
            CMDOnAnswerSelect(answer);
        }

        hasAnswered = true;
        previousAnswer = answer;
    }

    [Command(requiresAuthority = false)]
    void CMDOnAnswerSelect(int answer)
    {
        questions[questionIndex].playerAnswers[answer] += 1;
        answerCount++;
        if (!timerActive && answerCount == NetworkServer.connections.Count)
        {
            timerActive = true;
            IEnumerator coroutine = QuestionTimer();
            StartCoroutine(coroutine);
        }
    }

    [Command(requiresAuthority = false)]
    void CMDOnAnswerChange(int answer, int oldAnswer)
    {
        questions[questionIndex].playerAnswers[answer] += 1;
        questions[questionIndex].playerAnswers[oldAnswer] -= 1;
    }

    public void NextQuestion()
    {
        answerCount = 0;
        questions[questionIndex].playerAnswers = new int[questions[questionIndex].answers.Count].ToList<int>();
        RPCNextQuestion(questions[questionIndex]);
    }

    [ClientRpc]
    void RPCNextQuestion(Question q)
    {
        demoStage = Stage.Question;
        questionObject.SetActive(true);
        answerObject.SetActive(false);
        hasAnswered = false;

        questionText.text = q.question;
        for (int i = 0; i < q.answers.Count; i++)
        {
            choisesText[i].text = q.answers[i];
        }
    }

    void ShowAnswers()
    {
        timerActive = true;
        RPCShowAnswer(questions[questionIndex]);
        IEnumerator coroutine = QuestionTimer();
        StartCoroutine(coroutine);
    }

    [ClientRpc]
    void RPCShowAnswer(Question q)
    {
        demoStage = Stage.Answer;
        questionObject.SetActive(false);
        answerObject.SetActive(true);
        answerText.text = q.question;
        correctMarkers[q.correctAnswer].SetActive(true);
        for (int i = 0; i < answerChoises.Length; i++)
        {
            answerChoises[i].text = q.answers[i];
            Transform[] answerMarks = answerCounts[i].GetComponentsInChildren<Transform>(true);
            for (int j = 1; j < answerMarks.Length && j <= q.playerAnswers[i]; j++)
            {
                answerMarks[j].gameObject.SetActive(true);
            }
        }
    }

    void ShowAnswersContinue()
    {
        continueButton.gameObject.SetActive(true);
    }

    public void FinnishQuestion()
    {
        continueButton.gameObject.SetActive(false);
        questionIndex++;

        if (questionIndex < questions.Length)
        {
            RPCHideAnswers();
            animator.Play(animationNames[questionIndex]);
        }
        else
        {
            RPCFinnishQuestions();
        }
    }

    [ClientRpc]
    void RPCHideAnswers()
    {
        foreach (GameObject marker in correctMarkers)
        {
            marker.SetActive(false);
        }
        for (int i = 0; i < answerChoises.Length; i++)
        {
            Transform[] answerMarks = answerCounts[i].GetComponentsInChildren<Transform>(true);
            for (int j = 1; j < answerMarks.Length; j++)
            {
                answerMarks[j].gameObject.SetActive(false);
            }
        }
    }

    [ClientRpc]
    void RPCFinnishQuestions()
    {
        questionCanvas.SetActive(false);
    }

    IEnumerator QuestionTimer()
    {
        timer = timerTimeInSeconds;
        while (timer > 0)
        {
            yield return new WaitForSeconds(1f);
            timer--;
        }

        switch (demoStage)
        {
            case Stage.Question:
                ShowAnswers();
                break;
            case Stage.Answer:
                ShowAnswersContinue();
                break;
            default:
                break;
        }

        timerActive = false;
    }
}
