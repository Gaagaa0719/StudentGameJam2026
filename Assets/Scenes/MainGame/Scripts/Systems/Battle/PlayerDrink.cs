using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Result;
using System.Threading;
using UnityEngine;

namespace Sakemottekoi.MainGame
{
    public class PlayerDrink : GameSystem<BattleContext>
    {
        public override string Id => "PlayerDrink";

        public override OrderRule OrderRule => new OrderRelative();

        public override bool IsOneShot => false;

        public override async UniTask ExecuteAsync(CancellationToken token, BattleContext context)
        {
            Player player = GameManager.Instance.Player;
            AlcoholGlass glass = context.playerDrink;
            if (glass == null) return;
            Transform transform = glass.transform;

            // 酒を飲むアニメーションを再生
            await PlayDrinkAnimation(transform, token);

            // 酒を飲む処理
            bool isOver = player.Drink(glass);

            // 少し待機
            await UniTask.WaitForSeconds(0.2f, cancellationToken: token);

            // ミニゲームの発生確率
            float probDoMinigame = player.Drunkenness / player.MaxDrunkenness;
            if (probDoMinigame < Random.value) return;

            MiniGame game = MiniGameManager.Instance.GetRandomOne();
            bool result = await game.StartGameAsync(player.Drunkenness);
            if (result) return;

            // ミニゲームに失敗した、かつもう限界の場合
            if (isOver)
            {
                GameManager.Instance.EndGame(ResultType.Lose);
            }
        }

        private async UniTask PlayDrinkAnimation(Transform glassTrans, CancellationToken token)
        {
            // カメラの目の前まで移動
            await glassTrans.DOMove(new Vector3(0f, 0.4f, -9f), 1f).ToUniTask(cancellationToken: token);

            // 少し待機
            await UniTask.WaitForSeconds(0.2f, cancellationToken: token);

            // 飲むアニメーション
            await glassTrans.DORotateQuaternion(Quaternion.Euler(-30f, 0f, 0f), 0.5f).ToUniTask(cancellationToken: token);

            // 少し待機
            await UniTask.WaitForSeconds(0.2f, cancellationToken: token);
        }
    }
}
