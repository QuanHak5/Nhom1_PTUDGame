using UnityEngine;
namespace BoxPusher
{
    // Level04-only circuit: direct a beam, charge the Flame box and cross the sensor, then flip the lever.
    public sealed class Level04CircuitPrerequisite : MonoBehaviour
    {
        private DungeonMirror mirror;
        private DungeonRuneBox box;
        private SpriteRenderer sensor;
        private DungeonRun run;
        private bool flameDetected;
        [SerializeField, Min(.1f)] private float detectionRadius = .8f;
        public bool Ready => flameDetected && mirror && mirror.Solved;
        public string Hint => !mirror || !mirror.Solved ?
            "Dẫn tia sáng qua từng gương A → B → C trước khi bật cần gạt" :
            !flameDetected ? "Nạp hộp Lửa rồi đưa qua cảm biến lửa cạnh hàng rào" :
            "Mạch đã sẵn sàng: bật cần gạt kho cao";
        public void Setup(DungeonRun owner,DungeonMirror optical,DungeonRuneBox flame,SpriteRenderer marker)
        {run=owner;mirror=optical;box=flame;sensor=marker;}
        private void Update()
        {
            if(!run || !run.Active || !box || !sensor)return;
            if(!flameDetected && !box.Caged && box.Charged && !box.Carried &&
                Vector2.Distance(box.transform.position,sensor.transform.position)<detectionRadius)
            {flameDetected=true;run.Burst(sensor.transform.position,Color.red);DemoAudio.Play("Switch");
                run.Notice("Hộp Lửa đã cấp điện cảm biến. Dẫn tia tới đích rồi bật cần gạt kho cao.");}
            sensor.color=Ready?new Color(.3f,1f,.4f):flameDetected?new Color(1f,.72f,.18f):new Color(1f,.28f,.16f);
        }
    }
}
