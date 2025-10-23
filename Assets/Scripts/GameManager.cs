using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public Text messageText; //画面に表示するメッセージ
    public AudioSource cueSound; //合図音
    public AudioSource successSound; //成功時の音
    public AudioSource failSound; //失敗時の音

    private bool canInput = false; //入力できるか
    private bool gameEnded = false; //ゲームが終わったか
    private float cueTime; //音が鳴った瞬間
    private float pressTime; //スペース押した瞬間

    private bool waiting = false;

    private bool canInputSpace = false;

    [SerializeField] float restart = 5f;
    [SerializeField] float flyingrestart = 1.5f;

    [SerializeField] float shortestTime = 3.0f;
    [SerializeField] float longestTime = 5.0f;

    [SerializeField] float SuccessTiming = 0.5f;

    void Start()
    {
        messageText.text = "スペースキーで開始！";
        canInputSpace = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!canInput && !gameEnded && canInputSpace)
            {
                StartCoroutine(StartGame());
                canInputSpace = false;
            }
            else if (canInput && !gameEnded)
            {
                pressTime = Time.time;
                Judgement();
            }
            else if (waiting && !canInput && !gameEnded)
            {
                pressTime = Time.time;
                EarlyPress(); // ← 新しく追加するフライング判定
            }
        }
    }

    IEnumerator StartGame()
    {
        cueSound.Play();
        messageText.text = "構え...";

        waiting = true;
        float waitTime = Random.Range(shortestTime, longestTime); //ランダム待機
        yield return new WaitForSeconds(waitTime);
        if (gameEnded)
        {
            yield break;
        }
        waiting = false;

        cueTime = Time.time;
        canInput = true;
        messageText.text = "今だ！";
    }

    void EarlyPress()
    {
        waiting = false;
        gameEnded = true;
        canInput = false;

        StopAllCoroutines();
        messageText.text = "早すぎ！フライング！";
        failSound.Play();

        StartCoroutine(Restart(flyingrestart));
    }

    void Judgement()
    {
        canInput = false;
        gameEnded = true;

        float reaction = pressTime - cueTime;
        /*
        if (reaction < 0f)
        {
            messageText.text = "早すぎ！フライング！";
            failSound.Play();
        }
        */

        if (reaction <= SuccessTiming)
        {
            messageText.text = "成功！";
            successSound.Play();
        }
        else
        {
            messageText.text = "遅い！斬られた…";
            failSound.Play();
        }

        // 数秒後にリスタート
        StartCoroutine(Restart(restart));
    }

    IEnumerator Restart(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        messageText.text = "スペースキーで再挑戦！";
        gameEnded = false;
        canInputSpace = true;
    }
}
