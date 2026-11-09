using System;
using UnityEngine;

namespace Sakemottekoi.MainGame
{
    public abstract class Actor : MonoBehaviour
    {
        public static event Action<Actor> OnDrunkennessChanged;

        [SerializeField]
        private float maxDrunkenness = 100;

        public float Drunkenness { protected set; get; } = 0;

        public float MaxDrunkenness => maxDrunkenness;

        /// <summary>
        /// 引数に渡されたグラスを消費し、自身の酔い度を更新する。
        /// </summary>
        /// <param name="glass">飲むグラス</param>
        /// <returns>酔い度が限界を超えたかどうかの真偽値</returns>
        public bool Drink(AlcoholGlass glass)
        {
            glass.Consume();
            AddDrunkenness(glass.Amount);

            return IsDrunkennessOver();
        }

        /// <summary>
        /// 酔い度が限界を超えているかどうかを返す。
        /// </summary>
        public bool IsDrunkennessOver()
        {
            return MaxDrunkenness <= Drunkenness;
        }

        public void AddDrunkenness(float value)
        {
            SetDrunkenness(Drunkenness + value);
        }

        public void RemoveDrunkenness(float value)
        {
            SetDrunkenness(Drunkenness - value);
        }

        public void SetDrunkenness(float value)
        {
            Drunkenness = Mathf.Clamp(value, 0, MaxDrunkenness);
            OnDrunkennessChanged?.Invoke(this);
        }
    }
}