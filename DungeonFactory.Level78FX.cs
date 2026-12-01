using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        // Tinh chỉnh nhanh tọa độ cụm thử thách phụ của Đền Chìm nếu bị chồng địa hình gốc của BuildWorld20
        private const float L7GalleryOffsetX = 4.5f;
        private const float L7GalleryBaseY = 4.65f;

        private void BuildLevel78FX(Camera cam)
        {
            if (level == 6) // Level 07 — Đền Chìm
            {
                SpawnScreenFX("Level07_08_FX/FX_Level07_Ambience", cam);
                BuildLevel07SunkenTempleUpgrade(cam);
            }
            else if (level == 7) // Level 08
            {
                SpawnScreenFX("Level07_08_FX/FX_Level08_Ambience", cam);
                BuildLevel08RedCryptUpgrade(cam);
            }
        }

        private GameObject SpawnScreenFX(string resourcePath, Camera cam)
        {
            var prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null || cam == null) return null;

            var fx = UnityEngine.Object.Instantiate(prefab, cam.transform);
            fx.transform.localPosition = new Vector3(0f, 0f, 5f);
            return fx;
        }

        private GameObject SpawnWorldFX(string resourcePath, Vector2 pos)
        {
            var prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null) return null;

            var fx = UnityEngine.Object.Instantiate(prefab, root);
            fx.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            return fx;
        }

        private void BuildLevel07SunkenTempleUpgrade(Camera cam)
        {
            if (run == null || run.Rooms == null || run.Rooms.Count == 0) return;

            var firstRoom = run.Rooms[0];
            var bossRoom = run.Rooms[run.Rooms.Count - 1];
            var hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            float startX = (hero != null ? hero.transform.position.x : 1.7f) + L7GalleryOffsetX;

            // Hạng mục 1, 2, 3, 4: Hành lang phụ trên cao (Gió + Băng -> Nhảy đôi địa hình động -> Gương bí mật -> Rương thưởng)
            BuildLevel07OptionalRoute(firstRoom, startX, L7GalleryBaseY);

            // Hạng mục 5, 6, 7: Nâng cấp đấu trường Nữ hoàng Băng (tín hiệu chuyển pha, cảnh báo nguy hiểm, thử thách phụ)
            BuildLevel07IceQueenArena(cam, bossRoom);
        }

        private void BuildLevel07OptionalRoute(DungeonRoom room, float originX, float baseY)
        {
            // Thang dây dẫn từ tầng chính lên hành lang phụ để không chặn lối giải đố chính
            float ladderX = originX - 0.8f;
            run.LaddersV12.Add(new Vector3(ladderX, 0.55f, baseY + 0.65f));
            Draw("Thang lên hành lang Gió - Băng", "RC2Vine", new Vector2(ladderX, (0.55f + baseY + 0.65f) * 0.5f), new Vector2(0.42f, baseY + 0.3f), -1, null, true);

            // --- 1. CÂU ĐỐ NHIỀU BƯỚC: HỘP GIÓ (STORM) + HỘP BĂNG (FROST) ---
            OneWay(originX, 11.2f, baseY);
            Draw("Vòm hành lang Gió - Băng", "V12Arch" + biome, new Vector2(originX + 5.6f, baseY + 1.55f), new Vector2(10.8f, 3.1f), -9);

            // Tạo hộp Gió và hộp Băng tách riêng cho nhánh phụ
            var windBox = SpawnSideRuneBox(Rune.Storm, new Vector2(originX + 1.1f, baseY + 0.62f));
            var iceBox = SpawnSideRuneBox(Rune.Frost, new Vector2(originX + 4.4f, baseY + 0.62f));

            // Làm sàn trượt băng ma sát thấp ở nửa sau bệ giải đố
            var iceTrack = Draw("Đường trượt băng phụ", "V10Edge" + biome, new Vector2(originX + 7.4f, baseY + 0.08f), new Vector2(5.2f, 0.18f), 3, new Color(0.72f, 0.94f, 1f, 0.95f), true);
            var iceCol = iceTrack.gameObject.AddComponent<BoxCollider2D>();
            iceCol.size = new Vector2(5.2f, 0.18f);
            iceCol.usedByEffector = true;
            var iceEff = iceTrack.gameObject.AddComponent<PlatformEffector2D>();
            iceEff.useOneWay = true;
            iceEff.surfaceArc = 180f;
            iceCol.sharedMaterial = new PhysicsMaterial2D("Level07IceSlide") { friction = 0.03f, bounciness = 0f };

            // Ấn kích hoạt luồng gió (Bước 1) & Ấn nhận hộp Băng (Bước 2)
            var windPadPos = new Vector2(originX + 2.85f, baseY + 0.18f);
            var icePadPos = new Vector2(originX + 9.85f, baseY + 0.18f);
            var windPad = Draw("Ấn Gió phụ", "DSealStorm", windPadPos, new Vector2(1.25f, 0.30f), 3);
            var icePad = Draw("Ấn Băng phụ", "DSealFrost", icePadPos, new Vector2(1.25f, 0.30f), 3);
            Draw("Biểu tượng Gió phụ", "DIconStorm", windPadPos + new Vector2(0f, 1.55f), Vector2.one * 0.48f, -2);
            Draw("Biểu tượng Băng phụ", "DIconFrost", icePadPos + new Vector2(0f, 1.55f), Vector2.one * 0.48f, -2);

            // Vùng luồng gió đẩy hộp Băng trượt qua rãnh về phía Ấn Băng
            var windGlow = Draw("Luồng khí đẩy băng", "V09Light", new Vector2(originX + 6.9f, baseY + 0.85f), new Vector2(4.4f, 1.4f), 2, new Color(0.55f, 0.92f, 1f, 0.08f));

            // --- 2. THỬ THÁCH NHẢY ĐÔI KẾT HỢP ĐỊA HÌNH DI CHUYỂN ---
            float platStartX = originX + 12.6f;
            var movingHoriz = CreateMovingPlatform("Bệ trượt ngang Đền Chìm", new Vector2(platStartX, baseY + 0.25f), new Vector2(2.1f, 0.24f), new Vector2(3.1f, 0f), 1.45f, false);
            var movingVert = CreateMovingPlatform("Bệ nâng nhảy đôi Đền Chìm", new Vector2(platStartX + 6.7f, baseY + 0.45f), new Vector2(1.9f, 0.24f), new Vector2(0f, 1.65f), 1.35f, false);

            // Gờ cao giữa 2 bệ đòi hỏi nhảy đôi căn nhịp
            OneWay(platStartX + 4.35f, 1.55f, baseY + 1.45f);

            // Liên kết: giải xong câu đố Gió + Băng sẽ kích hoạt 2 bệ di chuyển
            var puzzleCtrl = Obj("Câu đố Gió - Băng Đền Chìm", Vector2.zero).AddComponent<Level07WindIcePuzzle>();
            puzzleCtrl.Setup(windBox, iceBox, windPad, icePad, windGlow, new Vector2(originX + 6.9f, baseY + 0.65f), movingHoriz, movingVert);

            // --- 3. KHU VỰC BÍ MẬT (ĐIỀU CHỈNH GƯƠNG PHỤ) & 4. RƯƠNG THƯỞNG TÙY CHỌN ---
            float secretX = platStartX + 9.7f;
            float secretY = baseY + 2.05f;
            OneWay(secretX, 7.6f, secretY);
            Draw("Vòm khu bí mật Đền Chìm", "V12Arch" + biome, new Vector2(secretX + 3.8f, secretY + 1.5f), new Vector2(7.2f, 3.0f), -8);

            var mirrorView = Draw("Gương bí mật Đền Chìm", "DMirror", new Vector2(secretX + 1.25f, secretY + 0.85f), new Vector2(0.62f, 0.62f), 7);
            var receiverView = Draw("Bộ thu ánh sáng bí mật", "DReceiver", new Vector2(secretX + 3.45f, secretY + 2.05f), new Vector2(0.62f, 0.62f), 7);
            var rayView = Draw("Tia sáng gương bí mật", "Solid", mirrorView.transform.position, new Vector2(2.4f, 0.08f), 6, new Color(0.62f, 0.96f, 1f, 0.85f));

            // Tường chắn khu bí mật (tự mở khi chỉnh gương khớp bộ thu)
            var secretWall = Draw("Cổng khu bí mật", "DGate", new Vector2(secretX + 4.15f, secretY + 1.35f), new Vector2(0.55f, 2.7f), 6, new Color(0.62f, 0.88f, 1f, 0.95f));
            var wallCol = secretWall.gameObject.AddComponent<BoxCollider2D>();
            wallCol.size = new Vector2(0.48f, 2.7f);

            // 4. Rương thưởng tùy chọn + Tinh thể Hộ Giáp Băng tùy chọn
            var chestView = Draw("Rương thưởng bí mật Đền Chìm", "V11ChestLegend", new Vector2(secretX + 5.55f, secretY + 0.56f), new Vector2(0.95f, 0.86f), 4);
            var bonusChest = chestView.gameObject.AddComponent<DungeonBonusChest>();
            bonusChest.Setup(run, 75, room);
            run.BonusChests.Add(bonusChest);

            var relicView = Draw("Tinh thể Hộ Giáp Băng (Thưởng tùy chọn)", "V10Gift", new Vector2(secretX + 6.55f, secretY + 0.72f), Vector2.one * 0.52f, 8, new Color(0.55f, 0.95f, 1f, 1f));
            var relic = relicView.gameObject.AddComponent<Level07OptionalRelic>();
            relic.Setup();

            var secretCtrl = Obj("Bộ điều khiển gương bí mật", Vector2.zero).AddComponent<Level07SecretMirror>();
            secretCtrl.Setup(mirrorView, receiverView, rayView, secretWall, wallCol);
        }

        private DungeonRuneBox SpawnSideRuneBox(Rune rune, Vector2 pos)
        {
            var actor = SceneFactory.CreateActor(SceneFactory.EnergyPrefab, root);
            actor.transform.position = pos;
            var rb = actor.GetComponent<Rigidbody2D>();
            if (rb != null) rb.position = pos;
            var box = actor.AddComponent<DungeonRuneBox>();
            box.Setup(run, rune, pos);
            run.Crates.Add(box);
            return box;
        }

        private Level07MovingPlatform CreateMovingPlatform(string name, Vector2 startPos, Vector2 size, Vector2 offset, float speed, bool activeAtStart)
        {
            var view = Draw(name, "V10Tile" + biome, startPos, size, 3, new Color(0.76f, 0.95f, 1f, 1f), true);
            var col = view.gameObject.AddComponent<BoxCollider2D>();
            col.size = size;
            col.usedByEffector = true;
            var eff = view.gameObject.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 180f;

            var rb = view.gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var platform = view.gameObject.AddComponent<Level07MovingPlatform>();
            platform.Setup(rb, startPos, startPos + offset, speed, activeAtStart);
            return platform;
        }

        private void BuildLevel07IceQueenArena(Camera cam, DungeonRoom bossRoom)
        {
            DungeonEnemy boss = null;
            if (bossRoom != null && bossRoom.Enemies != null)
            {
                float maxX = float.MinValue;
                foreach (var foe in bossRoom.Enemies)
                {
                    if (foe == null) continue;
                    string n = foe.gameObject.name;
                    if (n.IndexOf("Guardian", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        n.IndexOf("Boss", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        n.IndexOf("Queen", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        boss = foe;
                        break;
                    }
                    if (foe.transform.position.x > maxX)
                    {
                        maxX = foe.transform.position.x;
                        boss = foe;
                    }
                }
            }

            if (boss == null) return;

            float bossX = boss.transform.position.x;
            float arenaCenterX = bossX - 4.2f;

            // Hai bệ cao trong đấu trường phục vụ Thử thách phụ (phá Tinh thể Cộng Hưởng)
            OneWay(arenaCenterX - 4.6f, 2.2f, 2.05f);
            OneWay(arenaCenterX + 2.4f, 2.2f, 2.05f);

            var enhancer = Obj("Nâng cấp đấu trường Nữ hoàng Băng", Vector2.zero).AddComponent<Level07IceQueenEnhancer>();
            enhancer.Setup(
                boss,
                cam,
                root,
                arenaCenterX,
                new Vector2(arenaCenterX - 3.5f, 2.65f),
                new Vector2(arenaCenterX + 3.5f, 2.65f)
            );
        }
    }

    // ==================== HẠNG MỤC 1: CÂU ĐỐ GIÓ + BĂNG ====================
    public sealed class Level07WindIcePuzzle : MonoBehaviour
    {
        private DungeonRuneBox windBox;
        private DungeonRuneBox iceBox;
        private SpriteRenderer windPad;
        private SpriteRenderer icePad;
        private SpriteRenderer windGlow;
        private Vector2 windCenter;
        private Level07MovingPlatform platA;
        private Level07MovingPlatform platB;
        private bool windActive;
        private bool solved;

        public void Setup(DungeonRuneBox wBox, DungeonRuneBox iBox, SpriteRenderer wPad, SpriteRenderer iPad, SpriteRenderer wGlow, Vector2 wCenter, Level07MovingPlatform a, Level07MovingPlatform b)
        {
            windBox = wBox;
            iceBox = iBox;
            windPad = wPad;
            icePad = iPad;
            windGlow = wGlow;
            windCenter = wCenter;
            platA = a;
            platB = b;
        }

        private void FixedUpdate()
        {
            if (windBox == null || iceBox == null) return;

            windActive = Vector2.Distance(windBox.transform.position, windPad.transform.position) < 0.95f;
            if (windPad != null) windPad.color = windActive ? new Color(0.45f, 1f, 0.92f, 1f) : Color.white;
            if (windGlow != null)
            {
                float pulse = windActive ? (0.30f + Mathf.PingPong(Time.time * 0.9f, 0.25f)) : 0.06f;
                windGlow.color = new Color(0.55f, 0.92f, 1f, pulse);
            }

            // Khi hộp Gió đã vào ấn, luồng gió đẩy hộp Băng trượt mạnh sang Ấn Băng
            if (windActive && !solved)
            {
                var icePos = (Vector2)iceBox.transform.position;
                if (Mathf.Abs(icePos.x - windCenter.x) < 3.4f && Mathf.Abs(icePos.y - windCenter.y) < 1.3f)
                {
                    var rb = iceBox.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.AddForce(new Vector2(18f, 0f), ForceMode2D.Force);
                }
            }

            if (!solved && Vector2.Distance(iceBox.transform.position, icePad.transform.position) < 0.95f)
            {
                solved = true;
                if (icePad != null) icePad.color = new Color(0.45f, 0.92f, 1f, 1f);
                if (platA != null) platA.Activate();
                if (platB != null) platB.Activate();
                Level07ToastUI.Show("Cơ quan Gió - Băng đã mở! Bệ di chuyển đã kích hoạt.");
            }
        }
    }

    // ==================== HẠNG MỤC 2: ĐỊA HÌNH DI CHUYỂN ====================
    public sealed class Level07MovingPlatform : MonoBehaviour
    {
        private Rigidbody2D rb;
        private Vector2 pointA;
        private Vector2 pointB;
        private float speed;
        private bool active;
        private float phase;

        public void Setup(Rigidbody2D body, Vector2 a, Vector2 b, float moveSpeed, bool startActive)
        {
            rb = body;
            pointA = a;
            pointB = b;
            speed = moveSpeed;
            active = startActive;
        }

        public void Activate() => active = true;

        private void FixedUpdate()
        {
            if (!active || rb == null) return;
            phase += Time.fixedDeltaTime * speed;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(phase, 1f));
            rb.MovePosition(Vector2.Lerp(pointA, pointB, t));
        }
    }

    // ==================== HẠNG MỤC 3: GƯƠNG BÍ MẬT MỞ TƯỜNG ẨN ====================
    public sealed class Level07SecretMirror : MonoBehaviour
    {
        private SpriteRenderer mirror;
        private SpriteRenderer receiver;
        private SpriteRenderer ray;
        private SpriteRenderer wall;
        private BoxCollider2D wallCollider;
        private Player hero;
        private int angleStep; // 0, 1, 2 -> bước 2 khớp đúng góc vào bộ thu
        private float cooldown;
        private bool unlocked;

        public void Setup(SpriteRenderer m, SpriteRenderer r, SpriteRenderer beam, SpriteRenderer gate, BoxCollider2D col)
        {
            mirror = m;
            receiver = r;
            ray = beam;
            wall = gate;
            wallCollider = col;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            ApplyBeamVisual();
        }

        private void Update()
        {
            if (unlocked || mirror == null) return;
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero == null) return;

            if (cooldown > 0f) cooldown -= Time.deltaTime;

            // Đứng chạm gương sẽ tự xoay 1 nấc (tránh lỗi xung đột giữa Input System cũ/mới)
            if (cooldown <= 0f && Vector2.Distance(hero.transform.position, mirror.transform.position) < 0.85f)
            {
                cooldown = 0.85f;
                angleStep = (angleStep + 1) % 3;
                ApplyBeamVisual();

                if (angleStep == 2)
                {
                    unlocked = true;
                    if (receiver != null) receiver.color = new Color(0.45f, 1f, 0.72f, 1f);
                    if (wallCollider != null) wallCollider.enabled = false;
                    if (wall != null) wall.color = new Color(0.62f, 0.88f, 1f, 0.14f);
                    Level07ToastUI.Show("Khu vực bí mật Đền Chìm đã mở! Kho báu tùy chọn đang chờ.");
                }
            }
        }

        private void ApplyBeamVisual()
        {
            if (mirror == null || ray == null || receiver == null) return;
            Vector2 start = mirror.transform.position;
            Vector2 target = angleStep == 2
                ? (Vector2)receiver.transform.position
                : start + (angleStep == 0 ? new Vector2(1.9f, -0.55f) : new Vector2(2.1f, 0.25f));

            Vector2 dir = target - start;
            float dist = dir.magnitude;
            float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            mirror.transform.rotation = Quaternion.Euler(0f, 0f, deg * 0.5f);
            ray.transform.position = start + dir * 0.5f;
            ray.transform.rotation = Quaternion.Euler(0f, 0f, deg);
            ray.transform.localScale = new Vector3(dist, 0.08f, 1f);
        }
    }

    // ==================== HẠNG MỤC 4: VẬT PHẨM THƯỞNG TÙY CHỌN ====================
    public sealed class Level07OptionalRelic : MonoBehaviour
    {
        private Player hero;
        private bool collected;
        private Vector3 basePos;

        public void Setup()
        {
            basePos = transform.position;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();
        }

        private void Update()
        {
            if (collected) return;
            transform.position = basePos + new Vector3(0f, Mathf.Sin(Time.time * 3.2f) * 0.12f, 0f);
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero != null && Vector2.Distance(hero.transform.position, transform.position) < 0.85f)
            {
                collected = true;
                // Gắn hào quang Hộ Giáp Băng quanh người chơi như vật phẩm thưởng tùy chọn
                var aura = new GameObject("Hào quang Hộ Giáp Băng");
                aura.transform.SetParent(hero.transform, false);
                var sr = DemoArt.Paint(aura, "V09Light", new Vector2(1.65f, 1.65f), 8, new Color(0.45f, 0.92f, 1f, 0.32f));
                sr.gameObject.AddComponent<DungeonGlow>().Setup(0.32f);

                Level07ToastUI.Show("Nhận vật phẩm thưởng: Tinh thể Hộ Giáp Băng!");
                gameObject.SetActive(false);
            }
        }
    }

    // ==================== HẠNG MỤC 5, 6, 7: NỮ HOÀNG BĂNG (PHA, VÙNG NGUY HIỂM, THỬ THÁCH PHỤ) ====================
    public sealed class Level07IceQueenEnhancer : MonoBehaviour
    {
        private DungeonEnemy boss;
        private Camera cam;
        private Transform root;
        private float arenaCenterX;
        private Vector2 crystalPosLeft;
        private Vector2 crystalPosRight;
        private int currentPhase = 1;
        private float maxHpDetected = -1f;
        private float dangerTimer = 3.2f;
        private float dangerPauseUntil;
        private int crystalsBroken;
        private bool crystalsSpawned;

        public void Setup(DungeonEnemy guardian, Camera mainCam, Transform parentRoot, float centerX, Vector2 leftCrystal, Vector2 rightCrystal)
        {
            boss = guardian;
            cam = mainCam;
            root = parentRoot;
            arenaCenterX = centerX;
            crystalPosLeft = leftCrystal;
            crystalPosRight = rightCrystal;
        }

        private void Update()
        {
            if (boss == null || !boss.gameObject.activeInHierarchy) return;

            float ratio = ReadHpRatioSafe(boss);

            // Hạng mục 5: Tín hiệu chuyển pha (65% -> Pha II, 30% -> Pha III)
            if (currentPhase == 1 && ratio <= 0.65f)
            {
                currentPhase = 2;
                StartCoroutine(PlayPhaseTransition("Nữ hoàng Băng giải phóng Hàn Khí — PHA II", new Color(0.45f, 0.88f, 1f, 0.9f)));
                SpawnArenaSideChallenge(); // Hạng mục 7: Thử thách phụ
            }
            else if (currentPhase == 2 && ratio <= 0.30f)
            {
                currentPhase = 3;
                StartCoroutine(PlayPhaseTransition("Nữ hoàng Băng cuồng nộ — PHA III", new Color(1f, 0.38f, 0.55f, 0.95f)));
            }

            // Hạng mục 6: Cảnh báo vùng nguy hiểm định kỳ trong đấu trường từ Pha II trở đi
            if (currentPhase >= 2 && Time.time >= dangerPauseUntil)
            {
                dangerTimer -= Time.deltaTime;
                if (dangerTimer <= 0f)
                {
                    dangerTimer = currentPhase == 3 ? 2.6f : 3.8f;
                    float x = arenaCenterX + UnityEngine.Random.Range(-4.8f, 4.8f);
                    StartCoroutine(SpawnDangerZone(new Vector2(x, 0.14f)));
                }
            }
        }

        private IEnumerator PlayPhaseTransition(string bannerText, Color ringColor)
        {
            Level07ToastUI.Show(bannerText);

            // Vòng sóng băng mở rộng báo hiệu đổi pha (Order in Layer = 12)
            var wave = new GameObject("Sóng chuyển pha Nữ hoàng Băng");
            wave.transform.SetParent(root, false);
            wave.transform.position = boss.transform.position;
            var sr = DemoArt.Paint(wave, "V09Light", Vector2.one * 1.4f, 12, ringColor);

            // Hit-stop nhẹ bằng realtime để tạo cảm giác nặng tay
            float oldScale = Time.timeScale;
            Time.timeScale = 0.25f;
            yield return new WaitForSecondsRealtime(0.18f);
            Time.timeScale = oldScale;

            // Rung nhẹ camera + mở rộng vòng sóng
            Vector3 camBase = cam != null ? cam.transform.position : Vector3.zero;
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.deltaTime;
                float p = elapsed / 0.45f;
                if (sr != null)
                {
                    float s = Mathf.Lerp(1.4f, 6.2f, p);
                    wave.transform.localScale = new Vector3(s, s, 1f);
                    sr.color = new Color(ringColor.r, ringColor.g, ringColor.b, 1f - p);
                }
                if (cam != null)
                {
                    cam.transform.position += new Vector3(UnityEngine.Random.Range(-0.12f, 0.12f), UnityEngine.Random.Range(-0.08f, 0.08f), 0f);
                }
                yield return null;
            }
            if (wave != null) UnityEngine.Object.Destroy(wave);
        }

        private IEnumerator SpawnDangerZone(Vector2 pos)
        {
            // Khung cảnh báo đỏ san hô nổi bật trên nền băng xanh (Order in Layer = 9)
            var zone = new GameObject("Cảnh báo vùng nguy hiểm");
            zone.transform.SetParent(root, false);
            zone.transform.position = pos;

            var customPrefab = Resources.Load<GameObject>("Level07_08_FX/FX_DangerZone");
            GameObject customFx = customPrefab != null ? UnityEngine.Object.Instantiate(customPrefab, zone.transform) : null;

            var border = DemoArt.Paint(zone, "Solid", new Vector2(2.3f, 0.24f), 9, new Color(1f, 0.30f, 0.43f, 0.38f));
            var fillObj = new GameObject("Lõi nạp cảnh báo");
            fillObj.transform.SetParent(zone.transform, false);
            var fill = DemoArt.Paint(fillObj, "Solid", new Vector2(2.3f, 0.20f), 10, new Color(1f, 0.48f, 0.24f, 0.85f));

            var markObj = new GameObject("Biểu tượng cảnh báo");
            markObj.transform.SetParent(zone.transform, false);
            markObj.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            DemoArt.Paint(markObj, "V09Light", Vector2.one * 0.85f, 11, new Color(1f, 0.28f, 0.38f, 0.9f));

            float telegraph = 0.85f;
            float t = 0f;
            while (t < telegraph)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / telegraph);
                if (fillObj != null) fillObj.transform.localScale = new Vector3(p, 1f, 1f);
                yield return null;
            }

            // Kích hoạt bùng nổ gai băng sau khi hết thời gian báo trước
            if (border != null) border.color = new Color(0.55f, 0.95f, 1f, 0.95f);
            var spikeObj = new GameObject("Gai băng đấu trường");
            spikeObj.transform.SetParent(zone.transform, false);
            spikeObj.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            DemoArt.Paint(spikeObj, "DHazardIce", new Vector2(2.1f, 1.15f), 11, new Color(0.75f, 0.98f, 1f, 1f));

            // Đẩy nhẹ người chơi nếu đứng ngay trong vùng lúc nổ (không làm lỗi điều kiện thắng)
            var hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero != null && Mathf.Abs(hero.transform.position.x - pos.x) < 1.15f && hero.transform.position.y < pos.y + 1.2f)
            {
                var rb = hero.GetComponent<Rigidbody2D>();
                if (rb != null) rb.AddForce(new Vector2(hero.transform.position.x < pos.x ? -220f : 220f, 160f));
            }

            yield return new WaitForSeconds(0.45f);
            if (customFx != null) UnityEngine.Object.Destroy(customFx);
            if (zone != null) UnityEngine.Object.Destroy(zone);
        }

        private void SpawnArenaSideChallenge()
        {
            if (crystalsSpawned) return;
            crystalsSpawned = true;
            CreateArenaCrystal("Tinh thể Cộng Hưởng Trái", crystalPosLeft);
            CreateArenaCrystal("Tinh thể Cộng Hưởng Phải", crystalPosRight);
        }

        private void CreateArenaCrystal(string name, Vector2 pos)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(root, false);
            obj.transform.position = pos;
            DemoArt.Paint(obj, "V10Gift", new Vector2(0.78f, 0.78f), 9, new Color(0.35f, 0.95f, 1f, 1f));
            var crystal = obj.AddComponent<Level07ArenaCrystal>();
            crystal.Setup(OnArenaCrystalBroken);
        }

        private void OnArenaCrystalBroken()
        {
            crystalsBroken++;
            if (crystalsBroken == 1)
            {
                Level07ToastUI.Show("Đã phá 1/2 Tinh thể Cộng Hưởng đấu trường!");
            }
            else if (crystalsBroken >= 2)
            {
                dangerPauseUntil = Time.time + 10f;
                Level07ToastUI.Show("Hoàn thành thử thách phụ! Tạm ngưng vùng nguy hiểm 10 giây.");
            }
        }

        // Đọc tỉ lệ máu boss an toàn bằng Reflection để không lỗi biên dịch dù tên biến khác nhau
        private float ReadHpRatioSafe(DungeonEnemy target)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = target.GetType();
            float hp = -1f;
            float maxHp = -1f;

            foreach (var f in type.GetFields(flags))
            {
                if (f.FieldType != typeof(float) && f.FieldType != typeof(int)) continue;
                string n = f.Name.ToLowerInvariant();
                float val = Convert.ToSingle(f.GetValue(target));
                if ((n == "hp" || n == "health" || n == "currenthp") && hp < 0f) hp = val;
                if ((n == "maxhp" || n == "maxhealth") && maxHp < 0f) maxHp = val;
            }
            if (hp < 0f) return 1f;
            if (maxHp <= 0f)
            {
                if (maxHpDetected < hp) maxHpDetected = hp;
                maxHp = Mathf.Max(1f, maxHpDetected);
            }
            return Mathf.Clamp01(hp / maxHp);
        }
    }

    public sealed class Level07ArenaCrystal : MonoBehaviour
    {
        private Action onBroken;
        private Player hero;
        private bool broken;
        private Vector3 startPos;

        public void Setup(Action callback)
        {
            onBroken = callback;
            startPos = transform.position;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();
        }

        private void Update()
        {
            if (broken) return;
            transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * 4f) * 0.1f, 0f);
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero != null && Vector2.Distance(hero.transform.position, transform.position) < 0.95f)
            {
                broken = true;
                onBroken?.Invoke();
                gameObject.SetActive(false);
            }
        }
    }

    // ==================== HIỂN THỊ THÔNG BÁO PHA BOSS & THỬ THÁCH ====================
    public sealed class Level07ToastUI : MonoBehaviour
    {
        private static Level07ToastUI instance;
        private string currentMessage;
        private float hideAt;

        public static void Show(string message, float duration = 2.6f)
        {
            if (instance == null)
            {
                var go = new GameObject("Level07ToastUI");
                instance = go.AddComponent<Level07ToastUI>();
            }
            instance.currentMessage = message;
            instance.hideAt = Time.unscaledTime + duration;
        }

        private void OnGUI()
        {
            if (string.IsNullOrEmpty(currentMessage) || Time.unscaledTime > hideAt) return;
            var style = new GUIStyle(GUI.skin.box)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = new Color(0.86f, 0.97f, 1f, 1f);
            float w = Mathf.Min(Screen.width - 40f, 640f);
            GUI.Box(new Rect((Screen.width - w) * 0.5f, 24f, w, 42f), currentMessage, style);
        }
    }
}