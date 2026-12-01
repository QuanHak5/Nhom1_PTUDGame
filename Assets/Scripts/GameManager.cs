using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoxPusher
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private int levelIndex = -1;
        [SerializeField] private Player player;
        private bool loading;
        private bool paused;
        private bool showSettings;
        private float elapsed;
        private int shards;
        private int failures;
        private Box[] crates;
        private int stars;
        private int score;
        private bool personalBest;
        [SerializeField] private Door gate;
        public void SetGate(Door value) => gate = value;
        public void CollectShard() { if (!Completed && !loading) shards++; }
        private static string Key(int index, string field) => "BPA.LostCore." + index + "." + field;
        private static int Unlocked => Mathf.Clamp(PlayerPrefs.GetInt("BPA.LostCore.Unlocked", 0),0,LevelCatalog.Count-1);
        private static int Failures(int i) => PlayerPrefs.GetInt(Key(i,"attempts"),0);
        private static string Clock(float t) => ((int)t/60).ToString("00") + ":" + ((int)t%60).ToString("00");
        private void Start() { Time.timeScale = 1f; if(levelIndex>=0) { failures=Failures(levelIndex); crates=FindObjectsByType<Box>(); } }
        private void TogglePause() { if(Completed || loading) return; paused = !paused; Time.timeScale = paused ? 0f : 1f; if(player) player.Interactive = !paused; }
        private void Fail() {
            if(loading || Completed) return;
            PlayerPrefs.SetInt(Key(levelIndex,"attempts"), failures+1);
            PlayerPrefs.Save();
            Retry();
        }
        private GUIStyle title;
        private GUIStyle heading;
        private GUIStyle body;
        private GUIStyle detail;
        private GUIStyle action;
        private GUIStyle smallAction;

        public bool Completed { get; private set; }
        public int LevelIndex => levelIndex;
        public Player CurrentPlayer => player;

        public void Configure(int index, Player actor)
        {
            levelIndex = index;
            player = actor;
        }

        private void Update()
        {
            if (levelIndex < 0)
            {
                if (Input.GetKeyDown(KeyCode.Return))
                    LoadLevel(Unlocked);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape)) { if (Completed) LoadMenu(); else TogglePause(); return; }
            if (paused || loading) return;
            if (Completed) { if (Input.GetKeyDown(KeyCode.Return)) Advance(); return; }
            elapsed += Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.R)) { Fail(); return; }
            if (player && player.transform.position.y < -1.8f) { Fail(); return; }
            // A lost crate can make a puzzle unsolvable. Restart the attempt.
            foreach (Box box in crates ?? System.Array.Empty<Box>())
                if (box && box.transform.position.y < -2.5f) { Fail(); return; }
        }

        public void CompleteLevel()
        {
            if (Completed || loading || levelIndex < 0)
                return;

            Completed = true;
            var level = LevelCatalog.Levels[levelIndex];
            int moves = player ? player.Moves : 0;
            stars = 1 + (elapsed <= level.ParSeconds ? 1 : 0) + (moves <= level.ParMoves ? 1 : 0);
            score = Mathf.Max(1000,1000 + Mathf.Max(0,level.ParSeconds-Mathf.CeilToInt(elapsed))*20
                + Mathf.Max(0,level.ParMoves-moves)*30 + shards*200 - failures*100);
            #if UNITY_EDITOR
            if (FindAnyObjectByType<SmokeDriver>())
            {
                if (player) player.Interactive = false;
                DemoAudio.Play("Victory");
                return;
            }
            #endif
            float best = PlayerPrefs.GetFloat(Key(levelIndex,"time"),float.MaxValue);
            personalBest = elapsed < best;
            if(personalBest) PlayerPrefs.SetFloat(Key(levelIndex,"time"),elapsed);
            PlayerPrefs.SetInt(Key(levelIndex,"stars"),Mathf.Max(stars,PlayerPrefs.GetInt(Key(levelIndex,"stars"),0)));
            PlayerPrefs.SetInt(Key(levelIndex,"score"),Mathf.Max(score,PlayerPrefs.GetInt(Key(levelIndex,"score"),0)));
            PlayerPrefs.SetInt("BPA.LostCore.Unlocked",Mathf.Max(Unlocked,Mathf.Min(levelIndex+1,LevelCatalog.Count-1)));
            PlayerPrefs.DeleteKey(Key(levelIndex,"attempts"));
            PlayerPrefs.Save();
            if (player)
                player.Interactive = false;
            DemoAudio.Play("Victory");
        }

        public void Retry()
        {
            if (levelIndex >= 0)
                LoadLevel(levelIndex);
        }

        public void Advance()
        {
            if (!Completed)
                return;

            if (levelIndex + 1 == LevelCatalog.Count)
                LoadMenu();
            else
                LoadLevel(levelIndex + 1);
        }

        public void LoadMenu() => Load("MainMenu");

        public void LoadLevel(int index) { if(index>=0 && index<LevelCatalog.Count) Load(LevelCatalog.SceneName(index)); }

        private void Load(string name)
        {
            if (loading)
                return;

            loading = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(name);
        }

        private void OnGUI()
        {
            if (title == null)
                CreateStyles();

            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0f)
                return;

            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            if (levelIndex < 0)
                DrawMenu(width, height);
            else
                DrawLevel(width, height);

            GUI.matrix = previous;
        }

        private void DrawMenu(float width, float height)
        {
            float left = Mathf.Max(36f, (width - 1180f) * 0.5f);
            float top = (height - 590f) * 0.5f;
            Panel(new Rect(left, top, 650f, 590f), 0.96f);
            Fill(new Rect(left, top, 650f, 4f), DemoArt.Teal);

            GUI.Label(new Rect(left + 34f, top + 34f, 530f, 58f), "BOX PUSHER", title);
            GUI.Label(new Rect(left + 36f, top + 88f, 530f, 44f), "ADVENTURE  /  THE LOST CORE", heading);
            GUI.Label(new Rect(left + 36f, top + 150f, 530f, 56f),
                "Restore the lost core. Master ten physics puzzles, collect energy and beat your best time.", body);

            if (Button(new Rect(left + 36f, top + 230f, 272f, 49f), "CONTINUE", true))
                LoadLevel(Unlocked);
            if (Button(new Rect(left + 321f, top + 230f, 96f, 49f), "QUIT", false))
                Application.Quit();

            GUI.Label(new Rect(left + 36f, top + 313f, 527f, 30f), "LEVEL SELECT", detail);
            for (int index = 0; index < LevelCatalog.Count; index++)
            {
                var slot = new Rect(left + 36f + (index%5)*112f, top + 353f + (index/5)*58f, 103f, 50f);
                int earned = PlayerPrefs.GetInt(Key(index,"stars"),0);
                bool locked = index > Unlocked;
                if (Button(slot, (index+1).ToString("00") + (locked ? " LOCK" : "  " + earned + "/3"), !locked && index==Unlocked) && !locked)
                    LoadLevel(index);
            }

            if (Button(new Rect(left+435f,top+230f,135f,49f),"AUDIO",false)) showSettings=!showSettings;
            if(showSettings) DrawAudio(new Rect(left+35f,top+276f,535f,32f));
            GUI.Label(new Rect(left + 36f, top + 492f, 536f, 48f),
                "A / D or arrows   Move       Space   Jump\nHold E   Grab and move a crate", detail);
        }

        private void DrawLevel(float width, float height)
        {
            LevelDefinition level = LevelCatalog.Levels[levelIndex];
            Panel(new Rect(24f, 24f, 591f, 104f), 0.96f);
            Fill(new Rect(24f, 24f, 4f, 104f), DemoArt.Teal);
            GUI.Label(new Rect(44f, 36f, 548f, 36f),
                (levelIndex + 1).ToString("00") + "  /  " + level.Title, heading);
            GUI.Label(new Rect(45f, 72f, 544f, 44f), level.Hint, body);

            Panel(new Rect(width-345f,24f,321f,104f),.96f);
            GUI.Label(new Rect(width-330f,32f,306f,30f),"TIME "+Clock(elapsed)+"   CORE "+shards+"/3",heading);
            GUI.Label(new Rect(width-330f,65f,300f,25f),"MOVES "+(player ? player.Moves : 0)+"   FAILS "+failures,detail);
            if (gate && level.GateSeconds > 0f) GUI.Label(new Rect(width-330f,89f,300f,25f),"GATE "+gate.SecondsLeft.ToString("0.0")+"s",detail);
            if (!Completed && !paused && Button(new Rect(width-150f,140f,126f,40f),"PAUSE",false)) TogglePause();

            Panel(new Rect(24f, height - 58f, 561f, 35f), 0.94f);
            GUI.Label(new Rect(37f, height - 53f, 540f, 26f),
                "A / D  Move     Space  Jump     E  Grab     R  Retry     Esc  Pause", detail);

            if (paused)
            {
                Fill(new Rect(0,0,width,height),new Color(0,0,0,.65f));
                var pause = new Rect((width-440)/2,(height-350)/2,440,350);
                Panel(pause,1f);
                GUI.Label(new Rect(pause.x+30,pause.y+20,380,55),"PAUSED",title);
                if(Button(new Rect(pause.x+30,pause.y+90,380,46),"RESUME",true)) TogglePause();
                if(Button(new Rect(pause.x+30,pause.y+145,380,46),"RESTART",false)) Fail();
                if(Button(new Rect(pause.x+30,pause.y+200,380,46),"MAIN MENU",false)) LoadMenu();
                DrawAudio(new Rect(pause.x+30,pause.y+265,380,35));
                return;
            }
            if (!Completed) return;

            Fill(new Rect(0f, 0f, width, height), new Color32(9, 15, 20, 178));
            var panel = new Rect((width - 550f) * 0.5f, (height - 390f) * 0.5f, 550f, 390f);
            Panel(panel, 1f);
            Fill(new Rect(panel.x, panel.y, panel.width, 4f), DemoArt.Teal);
            bool final = levelIndex == LevelCatalog.Count - 1;
            GUI.Label(new Rect(panel.x + 32f, panel.y + 35f, 480f, 63f),
                final ? "VICTORY" : "LEVEL CLEAR", title);
            GUI.Label(new Rect(panel.x + 35f, panel.y + 113f, 480f, 43f),
                final ? "You reached the surface." : level.Title + " complete.", body);

            GUI.Label(new Rect(panel.x+35,panel.y+160,480,40),"STARS  "+stars+"/3    SCORE  "+score,heading);
            GUI.Label(new Rect(panel.x+35,panel.y+205,480,32),"TIME  "+Clock(elapsed)+"    MOVES  "+(player ? player.Moves : 0)+"    CORE  "+shards+"/3",detail);
            GUI.Label(new Rect(panel.x+35,panel.y+242,480,30),personalBest ? "NEW PERSONAL BEST!" : "BEST  "+Clock(PlayerPrefs.GetFloat(Key(levelIndex,"time"),elapsed)),heading);
            if (Button(new Rect(panel.x + 35f, panel.y + 307f, 250f, 49f),
                final ? "MAIN MENU" : "NEXT LEVEL", true))
                Advance();
            if (Button(new Rect(panel.x + 298f, panel.y + 307f, 135f, 49f), "RETRY", false))
                Retry();
        }

        private void DrawAudio(Rect r)
        {
            GUI.Label(new Rect(r.x,r.y,100,r.height),"VOLUME",detail);
            float v=GUI.HorizontalSlider(new Rect(r.x+110,r.y+10,r.width-120,20),AudioListener.volume,0f,1f);
            if(Mathf.Abs(v-AudioListener.volume)>.001f) { AudioListener.volume=v; PlayerPrefs.SetFloat("BPA.LostCore.Volume",v); PlayerPrefs.Save(); }
        }

        private void CreateStyles()
        {
            title = Text(47, FontStyle.Bold, DemoArt.Chalk);
            heading = Text(27, FontStyle.Bold, DemoArt.Teal);
            body = Text(19, FontStyle.Normal, DemoArt.Chalk);
            body.wordWrap = true;
            detail = Text(15, FontStyle.Normal, new Color32(174, 199, 200, 255));
            action = Text(17, FontStyle.Bold, DemoArt.Ink);
            action.alignment = TextAnchor.MiddleCenter;
            smallAction = Text(15, FontStyle.Bold, DemoArt.Chalk);
            smallAction.alignment = TextAnchor.MiddleCenter;
        }

        private static GUIStyle Text(int size, FontStyle weight, Color color)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = size,
                fontStyle = weight,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset()
            };
            style.normal.textColor = color;
            return style;
        }

        private bool Button(Rect rect, string label, bool primary)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            Color background = primary
                ? (hover ? new Color32(166, 252, 222, 255) : DemoArt.Teal)
                : (hover ? new Color32(61, 91, 102, 255) : new Color32(37, 60, 72, 255));
            Fill(rect, background);
            GUI.Label(rect, label, primary ? action : smallAction);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private static void Panel(Rect rect, float alpha)
        {
            Fill(rect, new Color(0.055f, 0.095f, 0.13f, alpha));
            Fill(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), new Color32(46, 77, 90, 255));
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
