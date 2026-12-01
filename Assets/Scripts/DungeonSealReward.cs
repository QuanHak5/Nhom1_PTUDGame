using UnityEngine;

namespace BoxPusher
{
    public sealed class DungeonSealReward : MonoBehaviour
    {
        private DungeonRun run;
        private DungeonSeal seal;
        private SpriteRenderer view;
        private Collider2D blocker;
        private bool announce;
        private string notice;

        public void Setup(DungeonRun owner, DungeonSeal source, bool notify = true, string notice = null)
        {
            run = owner;
            seal = source;
            announce = notify;
            this.notice = notice ?? "Ấn đã hiện lối leo bí mật!";
            view = GetComponent<SpriteRenderer>();
            blocker = GetComponent<Collider2D>();
            view.enabled = false;
            blocker.enabled = false;
        }

        private void Update()
        {
            if (!seal || !seal.Lit)
                return;
            view.enabled = true;
            blocker.enabled = true;
            run.Burst(transform.position, Color.cyan, 12);
            if (announce)
            {
                run.Notice(notice);
                DemoAudio.Play("V11Awaken");
            }
            enabled = false;
        }
    }
}
