using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoxPusher
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private int levelIndex = -1;
        [SerializeField] private Player player;
        private bool loading;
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
                    LoadLevel(0);
                return;
            }

            if (Input.GetKeyDown(KeyCode.R) || (player && player.transform.position.y < -5f))
                Retry();
            else if (Input.GetKeyDown(KeyCode.Escape))
                LoadMenu();
            else if (Completed && Input.GetKeyDown(KeyCode.Return))
                Advance();
        }

        public void CompleteLevel()
        {
            if (Completed || loading || levelIndex < 0)
                return;

            Completed = true;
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

        public void LoadLevel(int index) => Load(LevelCatalog.SceneName(index));

        private void Load(string name)
        {
            if (loading)
                return;

            loading = true;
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
            float top = (height - 510f) * 0.5f;
            Panel(new Rect(left, top, 610f, 510f), 0.96f);
            Fill(new Rect(left, top, 610f, 4f), DemoArt.Teal);

            GUI.Label(new Rect(left + 34f, top + 34f, 530f, 58f), "BOX PUSHER", title);
            GUI.Label(new Rect(left + 36f, top + 88f, 530f, 44f), "ADVENTURE", heading);
            GUI.Label(new Rect(left + 36f, top + 150f, 530f, 56f),
                "Move cargo through six puzzle rooms in an old mine and its freight plant.", body);

            if (Button(new Rect(left + 36f, top + 230f, 272f, 49f), "START GAME", true))
                LoadLevel(0);
            if (Button(new Rect(left + 321f, top + 230f, 96f, 49f), "QUIT", false))
                Application.Quit();

            GUI.Label(new Rect(left + 36f, top + 313f, 527f, 30f), "LEVEL SELECT", detail);
            for (int index = 0; index < LevelCatalog.Count; index++)
            {
                var slot = new Rect(left + 36f + index * 86f, top + 353f, 73f, 42f);
                if (Button(slot, (index + 1).ToString("00"), false))
                    LoadLevel(index);
            }

            GUI.Label(new Rect(left + 36f, top + 428f, 536f, 48f),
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

            if (Button(new Rect(width - 230f, 24f, 96f, 40f), "RETRY", false))
                Retry();
            if (Button(new Rect(width - 126f, 24f, 102f, 40f), "MENU", false))
                LoadMenu();

            Panel(new Rect(24f, height - 58f, 561f, 35f), 0.94f);
            GUI.Label(new Rect(37f, height - 53f, 540f, 26f),
                "A / D  Move     Space  Jump     E  Grab     R  Retry     Esc  Menu", detail);

            if (!Completed)
                return;

            Fill(new Rect(0f, 0f, width, height), new Color32(9, 15, 20, 178));
            var panel = new Rect((width - 550f) * 0.5f, (height - 275f) * 0.5f, 550f, 275f);
            Panel(panel, 1f);
            Fill(new Rect(panel.x, panel.y, panel.width, 4f), DemoArt.Teal);
            bool final = levelIndex == LevelCatalog.Count - 1;
            GUI.Label(new Rect(panel.x + 32f, panel.y + 35f, 480f, 63f),
                final ? "VICTORY" : "LEVEL CLEAR", title);
            GUI.Label(new Rect(panel.x + 35f, panel.y + 113f, 480f, 43f),
                final ? "You reached the surface." : level.Title + " complete.", body);

            if (Button(new Rect(panel.x + 35f, panel.y + 182f, 250f, 49f),
                final ? "MAIN MENU" : "NEXT LEVEL", true))
                Advance();
            if (Button(new Rect(panel.x + 298f, panel.y + 182f, 135f, 49f), "RETRY", false))
                Retry();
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
