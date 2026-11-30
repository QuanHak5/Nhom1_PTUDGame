using UnityEngine;
namespace BoxPusher
{
    // Local to Level04 factory. Timer begins in safe state and warns before each burst.
    public sealed class Level04FlameJet : MonoBehaviour
    {
        [SerializeField, Min(.25f)] private float quietSeconds = 2f;
        [SerializeField, Min(.25f)] private float warningSeconds = 1.1f;
        [SerializeField, Min(.25f)] private float burningSeconds = 1.2f;
        [SerializeField, Min(.1f)] private float horizontalRadius = .55f;
        [SerializeField, Min(.1f)] private float flameHeight = 1.05f;
        [SerializeField, Min(1)] private int damage = 1;
        private DungeonRun run;
        private SpriteRenderer sprite, halo;
        private float clock;
        private bool wasBurning, wasWarning;
        private float hitCooldown;
        public void Setup(DungeonRun owner, float delay, SpriteRenderer warningLight)
        {
            run = owner; sprite = GetComponent<SpriteRenderer>(); halo = warningLight; clock = -Mathf.Max(0, delay);
        }
        private void Update()
        {
            if (!run || !run.Active || !run.Hero || !sprite) return;
            clock += Time.deltaTime;
            hitCooldown = Mathf.Max(0, hitCooldown - Time.deltaTime);
            float period = quietSeconds + warningSeconds + burningSeconds;
            float phase = clock < 0 ? 0 : clock % period;
            bool warn = phase >= quietSeconds && phase < quietSeconds + warningSeconds;
            bool burn = phase >= quietSeconds + warningSeconds;
            sprite.size = new Vector2(horizontalRadius * 1.7f, burn ? flameHeight : .13f);
            sprite.color = burn ? new Color(1f,.36f,.12f) : warn ? new Color(1f,.18f,.12f) : new Color(.5f,.45f,.4f);
            if(halo)halo.color=burn?new Color(1f,.35f,.08f,.45f):warn?new Color(1f,.08f,.06f,.42f):new Color(.6f,.16f,.09f,.08f);
            if(warn && !wasWarning) DemoAudio.Play("Warn");
            wasWarning=warn;
            if (burn && !wasBurning) { DemoAudio.Play("Rune"); run.Burst(transform.position, new Color(1f,.4f,.1f), 5); }
            wasBurning = burn;
            // Stone and charged Frost boxes can shield the jet, like the existing trap.
            if (burn) foreach (var box in run.Crates)
                if (box && !box.Carried && !box.Caged &&
                    (box.Element == Rune.Stone || box.Element == Rune.Frost && box.Charged) &&
                    Mathf.Abs(box.transform.position.x - transform.position.x) < horizontalRadius + .3f &&
                    Mathf.Abs(box.transform.position.y - transform.position.y) < flameHeight)
                { sprite.color = new Color(.4f,.85f,.7f); return; }
            Vector2 p = run.Hero.transform.position;
            if (burn && hitCooldown <= 0 && Mathf.Abs(p.x - transform.position.x) < horizontalRadius &&
                p.y > transform.position.y - .4f && p.y < transform.position.y + flameHeight)
            { run.Damage(damage, transform.position.x); hitCooldown = 1f; }
        }
    }
}
