using System;
using UnityEngine;

namespace BoxPusher
{
    internal sealed class DungeonEarlyFeedback : MonoBehaviour
    {
        private DungeonRun run;
        private Func<bool> ready;
        private Color color;

        public void Setup(DungeonRun owner, Func<bool> condition, Color tint)
        {
            run = owner;
            ready = condition;
            color = tint;
        }

        private void Update()
        {
            if (!run || !run.Active || ready == null || !ready())
                return;
            run.Burst(transform.position, color, 14);
            enabled = false;
        }
    }
}
