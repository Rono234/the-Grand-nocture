using System.Collections.Generic;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class StateConditionWatcher : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private List<GameStateCondition> conditions = new();
        [SerializeField] private List<GameObject> visibleWhenMet = new();
        [SerializeField] private List<GameObject> hiddenWhenMet = new();
        [SerializeField] private List<Collider2D> collidersEnabledWhenMet = new();
        [SerializeField] private List<Collider2D> collidersDisabledWhenMet = new();

        public bool ConditionsMet { get; private set; }

        private void OnEnable()
        {
            gameState.StateChanged += Evaluate;
            Evaluate();
        }

        private void OnDisable()
        {
            gameState.StateChanged -= Evaluate;
        }

        public void Evaluate()
        {
            ConditionsMet = AreConditionsMet();

            foreach (GameObject target in visibleWhenMet)
            {
                if (target != null) target.SetActive(ConditionsMet);
            }

            foreach (GameObject target in hiddenWhenMet)
            {
                if (target != null) target.SetActive(!ConditionsMet);
            }

            foreach (Collider2D target in collidersEnabledWhenMet)
            {
                if (target != null) target.enabled = ConditionsMet;
            }

            foreach (Collider2D target in collidersDisabledWhenMet)
            {
                if (target != null) target.enabled = !ConditionsMet;
            }
        }

        private bool AreConditionsMet()
        {
            foreach (GameStateCondition condition in conditions)
            {
                if (!condition.IsMet(gameState))
                {
                    return false;
                }
            }

            return conditions.Count > 0;
        }
    }
}

