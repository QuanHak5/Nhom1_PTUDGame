using UnityEngine;

namespace BoxPusher
{
    public sealed class ExitZone : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private Door gate;

        public void Configure(GameManager manager, Door door)
        {
            game = manager;
            gate = door;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (game && (!gate || gate.IsOpen) && other.GetComponent<Player>())
                game.CompleteLevel();
        }
    }
}
