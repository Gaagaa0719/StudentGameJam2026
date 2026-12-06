using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class JankenManager : MiniGame
{
    // 敵のジャンケン画像を表示する場所
    [SerializeField] private Image enemyImage;

    // プレイヤーのジャンケン画像を表示する場所
    [SerializeField] private Image playerImage;


    // グーの画像
    [SerializeField] private Sprite rockSprite;

    // チョキの画像
    [SerializeField] private Sprite scissorsSprite;

    // パーの画像
    [SerializeField] private Sprite paperSprite;


    // 敵の手が表示されてからクリックできる制限時間
    [SerializeField] private float clickLimit = 1.5f;


    // 敵が出した手を保存する
    // 0 = グー
    // 1 = チョキ
    // 2 = パー
    private int enemyHand;


    // ゲームが終了しているか確認する
    private bool isFinished;


    // プレイヤーがクリックできる状態か確認する
    private bool canClick;


    // 敵の手が表示された時間を保存する
    private float showTime;



    // Unityを再生したとき最初に呼ばれる
    private void Start()
    {
        // OnStart関数を呼び出す
        OnStart(0f);
    }



    // ミニゲーム開始時に呼ばれる
    protected override void OnStart(float dp)
    {
        // ゲーム終了状態をリセットする
        isFinished = false;


        // 最初はクリックできない状態にする
        canClick = false;


        // 最初はプレイヤーの画像を非表示にする
        playerImage.gameObject.SetActive(false);


        // 最初は敵の画像を非表示にする
        enemyImage.gameObject.SetActive(false);


        // ジャンケン開始処理を呼び出す
        StartCoroutine(StartJanken());
    }



    // 敵がジャンケンの手を出す処理
    IEnumerator StartJanken()
    {
        // 1～2秒の間でランダムな待ち時間を作る
        float waitTime = Random.Range(1f, 2f);


        // ランダムな時間だけ待つ
        yield return new WaitForSeconds(waitTime);


        // 敵の手を0～2の中からランダムに決める
        enemyHand = Random.Range(0, 3);



        // 敵がグーの場合
        if (enemyHand == 0)
        {
            // 敵の画像をグーに変更する
            enemyImage.sprite = rockSprite;

            Debug.Log("敵：グー");
        }


        // 敵がチョキの場合
        if (enemyHand == 1)
        {
            // 敵の画像をチョキに変更する
            enemyImage.sprite = scissorsSprite;

            Debug.Log("敵：チョキ");
        }


        // 敵がパーの場合
        if (enemyHand == 2)
        {
            // 敵の画像をパーに変更する
            enemyImage.sprite = paperSprite;

            Debug.Log("敵：パー");
        }



        // 敵の画像を表示する
        enemyImage.gameObject.SetActive(true);


        // 敵の画像が表示された時間を記録する
        showTime = Time.time;


        // ここからプレイヤーがクリックできるようにする
        canClick = true;
    }



    // ゲーム中に毎フレーム実行される
    private void Update()
    {
        // ゲームがすでに終了している場合
        if (isFinished)
        {
            // これより下の処理を行わない
            return;
        }


        // まだ敵が手を表示していない場合
        if (canClick == false)
        {
            // クリック処理を行わない
            return;
        }


        // マウスが接続されていない場合は処理しない
        if (Mouse.current == null)
        {
            return;
        }



        // 敵の手が表示されてから何秒経過したか計算する
        float elapsedTime = Time.time - showTime;


        // 制限時間を超えた場合
        if (elapsedTime > clickLimit)
        {
            // 時間切れなので負け
            Lose();

            return;
        }



        // 左クリックされた場合
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // 左クリックはグー
            SelectHand(0);

            return;
        }


        // 中クリックされた場合
        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            // 中クリックはチョキ
            SelectHand(1);

            return;
        }


        // 右クリックされた場合
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            // 右クリックはパー
            SelectHand(2);

            return;
        }
    }



    // MiniGameで必要な関数
    public override void OnPrimary()
    {
        // 今回はUpdateでクリックを読み取るため
        // ここでは処理を行わない
    }



    // プレイヤーが選んだ手を処理する関数
    private void SelectHand(int playerHand)
    {
        // 1回クリックしたらそれ以上クリックできないようにする
        canClick = false;



        // プレイヤーがグーを選んだ場合
        if (playerHand == 0)
        {
            // プレイヤーの画像をグーにする
            playerImage.sprite = rockSprite;

            Debug.Log("プレイヤー：グー");
        }


        // プレイヤーがチョキを選んだ場合
        if (playerHand == 1)
        {
            // プレイヤーの画像をチョキにする
            playerImage.sprite = scissorsSprite;

            Debug.Log("プレイヤー：チョキ");
        }


        // プレイヤーがパーを選んだ場合
        if (playerHand == 2)
        {
            // プレイヤーの画像をパーにする
            playerImage.sprite = paperSprite;

            Debug.Log("プレイヤー：パー");
        }



        // プレイヤーの画像を表示する
        playerImage.gameObject.SetActive(true);



        // プレイヤーが正しい後出しをしたか確認する
        if (
            playerHand == 0 && enemyHand == 1 ||
            playerHand == 1 && enemyHand == 2 ||
            playerHand == 2 && enemyHand == 0
        )
        {
            // 正しい勝ち手を出したので勝利
            Win();

            return;
        }



        // 勝ち条件に当てはまらなければ負け
        // 負ける手も、あいこもここに入る
        Lose();
    }



    // 勝ったときに呼ばれる関数
    private void Win()
    {
        // ゲーム終了状態にする
        isFinished = true;


        // クリックできない状態にする
        canClick = false;


        // Logに勝ちと表示する
        Debug.Log("勝ち");


        // MiniGame側に勝利したことを伝える
        FinishGame(true);
    }



    // 負けたときに呼ばれる関数
    private void Lose()
    {
        // ゲーム終了状態にする
        isFinished = true;


        // クリックできない状態にする
        canClick = false;


        // Logに負けと表示する
        Debug.Log("負け");


        // MiniGame側に敗北したことを伝える
        FinishGame(false);
    }
}