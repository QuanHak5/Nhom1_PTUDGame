using System;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BoxPusher.Editor
{
    internal sealed class DungeonLevelPreviewWindow : EditorWindow
    {
        private enum PreviewMode { Schematic, Visual }

        private static readonly string[] Levels = CreateLevelLabels();
        private static readonly string[] ModeNames = { "Schematic Preview", "Visual Preview" };
        private static readonly string[] LayerNames =
        {
            "Địa hình", "Player", "Hộp", "Ấn và cần gạt", "Cửa và cổng", "Gương", "Thang và bè",
            "Quái", "Boss", "Dây leo và cầu", "Cơ quan", "Phần thưởng"
        };

        [SerializeField] private int level;
        [SerializeField] private PreviewMode mode;
        [SerializeField] private PreviewLayer layers = PreviewLayer.All;
        [SerializeField] private bool labels;
        [SerializeField] private bool visualOutlines;
        private DungeonLevelPreviewData layout;
        private DungeonLevelVisualPreview visual;
        private DungeonLevelPreviewData.Item selected;
        private DungeonLevelPositionDrafts drafts;
        private string error;
        private string writeError;
        private string search = string.Empty;
        private Vector2 scroll;

        [MenuItem("Tools/Box Pusher Dungeon/Preview Level")]
        private static void Open()
        {
            var window = GetWindow<DungeonLevelPreviewWindow>("Preview Level");
            window.minSize = new Vector2(350f, 270f);
            string sceneName = Path.GetFileNameWithoutExtension(SceneManager.GetActiveScene().path);
            for (int i = 0; i < DungeonDesign.Count; i++)
            {
                if (sceneName != DungeonDesign.Scene(i))
                    continue;
                window.level = i;
                break;
            }
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
                window.RefreshLayout(true);
        }

        private void OnEnable()
        {
            drafts = CreateInstance<DungeonLevelPositionDrafts>();
            drafts.hideFlags = HideFlags.HideAndDontSave;
            SceneView.beforeSceneGui += UpdateVisualVisibility;
            SceneView.duringSceneGui += DrawScene;
            EditorApplication.playModeStateChanged += PlayModeChanged;
            Undo.undoRedoPerformed += RefreshAfterUndo;
        }

        private void OnDisable()
        {
            SceneView.beforeSceneGui -= UpdateVisualVisibility;
            SceneView.duringSceneGui -= DrawScene;
            EditorApplication.playModeStateChanged -= PlayModeChanged;
            Undo.undoRedoPerformed -= RefreshAfterUndo;
            if (drafts)
            {
                Undo.ClearUndo(drafts);
                DestroyImmediate(drafts);
            }
            Clear();
        }

        private void RefreshAfterUndo()
        {
            if (layout != null && !EditorApplication.isPlayingOrWillChangePlaymode)
                RefreshLayout(false, preserveSelection: true);
            Repaint();
        }

        private void PlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
                Clear();
            Repaint();
        }

        private static string[] CreateLevelLabels()
        {
            var choices = new string[DungeonDesign.Count];
            for (int i = 0; i < choices.Length; i++)
                choices[i] = DungeonDesign.Scene(i) + " · " + DungeonDesign.Names[i];
            return choices;
        }

        private void RefreshLayout(bool frame, bool preserveSelection = false)
        {
            var selection = preserveSelection ? selected : null;
            ReleaseVisual();
            layout = null;
            selected = null;
            if (!preserveSelection)
                scroll = Vector2.zero;
            error = null;
            writeError = null;
            try
            {
                layout = DungeonLevelPreviewData.Read(level, mode == PreviewMode.Visual, out visual);
                UpdateVisualVisibility();
                if (selection != null)
                    selected = Array.Find(layout.Items, item => selection.Anchor.HasValue
                        ? item.Anchor?.Id == selection.Anchor.Value.Id
                        : item.Name == selection.Name && item.Layer == selection.Layer && item.Position == selection.Position);
                if (frame)
                    Frame(layout.Bounds);
            }
            catch (Exception exception)
            {
                ReleaseVisual();
                layout = null;
                error = exception.Message;
                Debug.LogWarning("Box Pusher Preview: " + error);
            }
            SceneView.RepaintAll();
        }

        private void Clear()
        {
            ReleaseVisual();
            layout = null;
            selected = null;
            error = null;
            writeError = null;
            SceneView.RepaintAll();
        }

        private void ReleaseVisual()
        {
            visual?.Dispose();
            visual = null;
        }

        private void SetMode(PreviewMode choice)
        {
            mode = choice;
            if (layout == null)
                return;

            if (mode == PreviewMode.Visual && visual == null)
                RefreshLayout(false, preserveSelection: true);
            else
            {
                UpdateVisualVisibility();
                SceneView.RepaintAll();
            }
        }

        private void UpdateVisualVisibility(SceneView _ = null)
        {
            visual?.SetVisible(mode == PreviewMode.Visual &&
                StageUtility.GetCurrentStageHandle() == StageUtility.GetMainStageHandle());
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Preview Level RC6", EditorStyles.boldLabel);
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorGUILayout.HelpBox("Dừng Play Mode để xem lại Preview.", MessageType.Info);
                return;
            }

            int choice = EditorGUILayout.Popup("Màn", level, Levels);
            if (choice != level)
            {
                level = choice;
                RefreshLayout(true);
            }

            var modeChoice = (PreviewMode)GUILayout.Toolbar((int)mode, ModeNames);
            if (modeChoice != mode)
                SetMode(modeChoice);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Tạo lại Preview"))
                    RefreshLayout(true);
                using (new EditorGUI.DisabledScope(layout == null))
                {
                    if (GUILayout.Button("Toàn màn"))
                        Frame(layout.Bounds);
                    if (GUILayout.Button("Ẩn"))
                        Clear();
                }
            }

            if (error != null)
                EditorGUILayout.HelpBox(error, MessageType.Warning);
            if (layout == null)
            {
                EditorGUILayout.HelpBox("Chọn một màn hoặc nhấn Tạo lại Preview để xem trong Scene View.", MessageType.Info);
                return;
            }

            EditorGUI.BeginChangeCheck();
            layers = (PreviewLayer)EditorGUILayout.MaskField(mode == PreviewMode.Visual ? "Lớp sơ đồ và danh sách" :
                "Lớp hiển thị", (int)layers, LayerNames);
            if (mode == PreviewMode.Visual)
                visualOutlines = EditorGUILayout.Toggle("Hiện viền sơ đồ", visualOutlines);
            labels = EditorGUILayout.Toggle("Hiện tên khi phóng to", labels);
            if (EditorGUI.EndChangeCheck())
            {
                if (selected != null && !Visible(selected))
                    selected = null;
                SceneView.RepaintAll();
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Mở mã bố cục"))
                    OpenSource(level < 2 ? "DungeonFactory.Campaign.cs" :
                        level == 2 ? "DungeonFactory.Crystal.cs" : "DungeonFactory.World20.cs");
                if (level < 2 && GUILayout.Button("Mở mã nhánh phụ"))
                    OpenSource("DungeonFactory.EarlyUpgrades.cs");
            }

            EditorGUILayout.Space(4f);
            search = EditorGUILayout.TextField("Lọc danh sách", search);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (DungeonLevelPreviewData.Item item in layout.Items)
            {
                if (!Visible(item) || (!string.IsNullOrEmpty(search) &&
                    item.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0))
                    continue;

                using (new EditorGUILayout.HorizontalScope())
                {
                    Rect swatch = GUILayoutUtility.GetRect(10, 10, GUILayout.ExpandWidth(false));
                    swatch.y += 4f;
                    EditorGUI.DrawRect(swatch, ColorFor(item.Layer));
                    if (GUILayout.Button(item.Name + (item.Conditional ? " · có điều kiện" : ""),
                        item == selected ? EditorStyles.miniButton : EditorStyles.label))
                    {
                        selected = item;
                        writeError = null;
                        Frame(item.Bounds, 4f);
                        SceneView.RepaintAll();
                    }
                }
            }
            EditorGUILayout.EndScrollView();

            if (selected == null)
                return;
            EditorGUILayout.Space(3f);
            string coordinates = string.Format(CultureInfo.InvariantCulture, "({0:0.00}, {1:0.00})",
                selected.Position.x, selected.Position.y);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("X, Y  " + coordinates, EditorStyles.boldLabel);
                if (GUILayout.Button("Sao chép tọa độ", GUILayout.ExpandWidth(false)))
                    EditorGUIUtility.systemCopyBuffer = coordinates;
            }
            DrawPositionEditor();
        }

        private void DrawPositionEditor()
        {
            if (!selected.Anchor.HasValue)
            {
                EditorGUILayout.LabelField("Chỉ đọc · Vị trí do bố cục hoặc cơ quan quy định.", EditorStyles.miniLabel);
                return;
            }

            DungeonPositionAnchor anchor = selected.Anchor.Value;
            float? draft = drafts.Get(anchor);
            float x = draft ?? selected.Position.x;
            EditorGUILayout.LabelField("Gốc", FormatX(anchor.Authored.x));
            EditorGUILayout.LabelField("Đã lưu", FormatX(selected.Position.x));
            EditorGUI.BeginChangeCheck();
            float typedX = EditorGUILayout.DelayedFloatField("X nháp", x);
            if (EditorGUI.EndChangeCheck())
                SetDraft(anchor, typedX);

            string invalid = draft.HasValue ? DungeonLevelPositionEditing.Validate(layout, selected, x) : null;
            if (invalid != null || writeError != null)
                EditorGUILayout.HelpBox(invalid ?? writeError, MessageType.Warning);
            else
                EditorGUILayout.LabelField($"Kéo theo X · vùng [{FormatX(anchor.MinX)}, {FormatX(anchor.MaxX)}]",
                    EditorStyles.miniLabel);

            var asset = DungeonLevelOverrides.Load(level);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(!draft.HasValue || invalid != null || !asset))
                    if (GUILayout.Button("Apply"))
                        WritePosition(x);
                using (new EditorGUI.DisabledScope(!draft.HasValue))
                    if (GUILayout.Button("Revert"))
                    {
                        drafts.Set(anchor, null);
                        writeError = null;
                        SceneView.RepaintAll();
                    }
                using (new EditorGUI.DisabledScope(!asset || !asset.HasEntry(anchor.Id)))
                    if (GUILayout.Button("Về mặc định"))
                        WritePosition(null);
            }
        }

        private void WritePosition(float? x)
        {
            DungeonPositionAnchor anchor = selected.Anchor.Value;
            if (!DungeonLevelPositionEditing.TryWrite(level, layout, selected, x, out writeError))
                return;
            drafts.Set(anchor, null, undo: false);
            RefreshLayout(false, preserveSelection: true);
        }

        private void SetDraft(DungeonPositionAnchor anchor, float x)
        {
            if (float.IsNaN(x) || float.IsInfinity(x))
            {
                writeError = "Tọa độ cần là số hữu hạn.";
                return;
            }
            drafts.Set(anchor, Mathf.Abs(x - selected.Position.x) <= .0005f ? null : x);
            writeError = null;
            Repaint();
            SceneView.RepaintAll();
        }

        private static string FormatX(float x) => x.ToString("0.00", CultureInfo.InvariantCulture);

        private bool Visible(DungeonLevelPreviewData.Item item) => (item.Layer & layers) != 0;

        private void DrawScene(SceneView view)
        {
            if (layout == null || EditorApplication.isPlayingOrWillChangePlaymode
                || PrefabStageUtility.GetCurrentPrefabStage() != null)
                return;

            DrawPositionHandle();
            if (Event.current.type != EventType.Repaint)
                return;

            CompareFunction previousTest = Handles.zTest;
            bool schematic = mode == PreviewMode.Schematic;
            try
            {
                Handles.zTest = CompareFunction.Always;
                using (new Handles.DrawingScope(Color.white, Matrix4x4.identity))
                {
                    if (schematic || visualOutlines)
                    {
                        // Put terrain behind the thinner markers and draw the selected item last.
                        foreach (DungeonLevelPreviewData.Item item in layout.Items)
                            if (item.Layer == PreviewLayer.Terrain && Visible(item) && item != selected)
                                DrawItem(item, false, false, schematic);
                        foreach (DungeonLevelPreviewData.Item item in layout.Items)
                            if (item.Layer != PreviewLayer.Terrain && Visible(item) && item != selected)
                                DrawItem(item, false, labels && view.size < 15f, schematic);
                    }
                    if (selected != null && Visible(selected))
                    {
                        DrawItem(selected, true, true, schematic);
                        DrawDraft(selected);
                    }
                }
            }
            finally
            {
                Handles.zTest = previousTest;
            }

            Handles.BeginGUI();
            try
            {
                GUI.Label(new Rect(10f, 14f, 290f, 23f),
                    DungeonDesign.Scene(level) + " · " + ModeNames[(int)mode], EditorStyles.helpBox);
            }
            finally
            {
                Handles.EndGUI();
            }
        }

        private void DrawPositionHandle()
        {
            if (selected == null || !selected.Anchor.HasValue || !Visible(selected))
                return;
            DungeonPositionAnchor anchor = selected.Anchor.Value;
            float x = drafts.Get(anchor) ?? selected.Position.x;
            Vector3 center = new(Mathf.Clamp(x, anchor.MinX, anchor.MaxX), selected.Position.y, 0f);
            float size = HandleUtility.GetHandleSize(center) * .20f;
            EditorGUI.BeginChangeCheck();
            using (new Handles.DrawingScope(new Color32(255, 190, 83, 255), Matrix4x4.identity))
            {
                Vector3 moved = Handles.Slider(center, Vector3.right, size, Handles.ArrowHandleCap, .01f);
                if (EditorGUI.EndChangeCheck())
                    SetDraft(anchor, Mathf.Clamp(moved.x, anchor.MinX, anchor.MaxX));
            }
        }

        private void DrawDraft(DungeonLevelPreviewData.Item item)
        {
            if (!item.Anchor.HasValue)
                return;
            float? x = drafts.Get(item.Anchor.Value);
            if (!x.HasValue || !item.Anchor.Value.Accepts(x.Value))
                return;

            Color outline = DungeonLevelPositionEditing.Validate(layout, item, x.Value) == null
                ? new Color32(255, 190, 83, 255) : new Color32(255, 105, 105, 255);
            Color fill = outline;
            fill.a = .24f;
            Vector3 shift = Vector3.right * (x.Value - item.Position.x);
            var ghost = new Vector3[item.Corners.Length];
            for (int i = 0; i < ghost.Length; i++)
                ghost[i] = item.Corners[i] + shift;
            Handles.DrawSolidRectangleWithOutline(ghost, fill, outline);
        }

        private static void DrawItem(DungeonLevelPreviewData.Item item, bool highlighted, bool displayName, bool filled)
        {
            Color outline = highlighted ? Color.white : ColorFor(item.Layer);
            Color fill = outline;
            fill.a = highlighted ? .52f : item.Conditional ? .10f : item.Layer == PreviewLayer.Terrain ? .35f : .28f;
            if (!filled)
                fill.a = 0f;
            if (item.Conditional)
                outline.a = highlighted ? 1f : .9f;

            Handles.DrawSolidRectangleWithOutline(item.Corners, fill, item.Conditional ? Color.clear : outline);
            if (item.Conditional)
            {
                using (new Handles.DrawingScope(outline))
                    for (int i = 0; i < item.Corners.Length; i++)
                        Handles.DrawDottedLine(item.Corners[i], item.Corners[(i+1) % item.Corners.Length], 4f);
            }
            if (displayName)
            {
                Vector3 anchor = new(item.Bounds.center.x, item.Bounds.max.y + .12f, 0f);
                Handles.Label(anchor, item.Name, EditorStyles.helpBox);
            }
        }

        private static void Frame(Bounds content, float minimum = 7f)
        {
            var view = SceneView.lastActiveSceneView ?? GetWindow<SceneView>();
            view.in2DMode = true;
            content.size = new Vector3(Mathf.Max(content.size.x + 2f, minimum), Mathf.Max(content.size.y + 1.5f, minimum), .1f);
            view.Frame(content, true);
            view.Repaint();
        }

        private static void OpenSource(string filename)
        {
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Scripts/" + filename);
            if (script)
                AssetDatabase.OpenAsset(script);
        }

        private static Color ColorFor(PreviewLayer layer) => layer switch
        {
            PreviewLayer.Terrain => new Color32(153, 173, 192, 255),
            PreviewLayer.Player => new Color32(116, 243, 199, 255),
            PreviewLayer.Crate => new Color32(255, 175, 94, 255),
            PreviewLayer.Switch => new Color32(255, 231, 115, 255),
            PreviewLayer.Gate => new Color32(107, 182, 255, 255),
            PreviewLayer.Mirror => new Color32(216, 153, 255, 255),
            PreviewLayer.Lift => new Color32(106, 241, 255, 255),
            PreviewLayer.Enemy => new Color32(255, 135, 129, 255),
            PreviewLayer.Boss => new Color32(255, 78, 141, 255),
            PreviewLayer.Route => new Color32(120, 226, 131, 255),
            PreviewLayer.Puzzle => new Color32(179, 167, 237, 255),
            PreviewLayer.Reward => new Color32(255, 198, 117, 255),
            _ => Color.white
        };
    }
}
