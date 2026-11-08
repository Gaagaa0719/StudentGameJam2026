using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sakemottekoi.MainGame
{
    public class PhaseFadeUI : FadeUIBase
    {
        [SerializeField]
        private GamePhase targetPhase;

        protected virtual GamePhase TargetPhase => targetPhase;

        protected override void Awake()
        {
            base.Awake();
            GameManager.OnPhaseChanged += HandlePhaseChange;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameManager.OnPhaseChanged -= HandlePhaseChange;
        }

        private void HandlePhaseChange(GamePhase currentPhase)
        {
            if (currentPhase == TargetPhase) FadeInAsync(destroyCancellationToken).Forget();
            else FadeOutAsync(destroyCancellationToken).Forget();
        }
    }
}
