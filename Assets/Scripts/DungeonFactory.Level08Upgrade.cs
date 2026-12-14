using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        // Chỉnh nhanh vị trí hành lang tối trên cao nếu bị chạm địa hình gốc của Level 08
        private const float L8GalleryOffsetX = 4.2f;
        private const float L8GalleryBaseY = 4.75f;

        private void BuildLevel08RedCryptUpgrade(Camera cam)
        {
            if (run == null || run.Rooms == null || run.Rooms.Count == 0) return;

            var firstRoom = run.Rooms[0];
            var bossRoom = run.Rooms[run.Rooms.Count - 1];
            var hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            float startX = (hero != null ? hero.transform.position.x : 1.7f) + L8GalleryOffsetX;

            // Hạng mục 1, 2, 3, 4: Khu vực tối -> Hộp Ánh sáng + Gương -> Chuỗi 3 công tắc phụ thuộc -> Phòng bí mật
            BuildLevel08DarkCryptRoute(firstRoom, startX, L8GalleryBaseY);

            // Hạng mục 5, 6, 7: Kỵ sĩ Bóng tối (tín hiệu cảnh báo, đổi môi trường theo pha, cân bằng thời gian phản ứng)
            BuildLevel08DarkKnightArena(cam, bossRoom);
        }

        private void BuildLevel08DarkCryptRoute(DungeonRoom room, float originX, float baseY)
        {
            // Thang leo từ sảnh chính lên khu vực tối phía trên (không chặn chuỗi giải đố chính)
            float ladderX = originX - 0.85f;
            run.LaddersV12.Add(new Vector3(ladderX, 0.55f, baseY + 0.65f));
            Draw("Thang lên Hầm Tối Đỏ", "RC2Vine", new Vector2(ladderX, (0.55f + baseY + 0.65f) * 0.5f), new Vector2(0.42f, baseY + 0.3f), -1, null, true);

            // Mặt sàn hành lang tối + khu chuỗi công tắc + phòng bí mật
            OneWay(originX, 24.5f, baseY);
            Draw("Vòm Hầm Tối I", "V12Arch" + biome, new Vector2(originX + 4.8f, baseY + 1.55f), new Vector2(9.2f, 3.1f), -9);
            Draw("Vòm Hầm Tối II", "V12Arch" + biome, new Vector2(originX + 14.0f, baseY + 1.55f), new Vector2(8.8f, 3.1f), -9);
            Draw("Vòm Phòng Bí Mật Đỏ", "V12Arch" + biome, new Vector2(originX + 21.6f, baseY + 1.55f), new Vector2(5.4f, 3.1f), -8);

            // --- 1. KHU VỰC TỐI ĐỘC LẬP + HỘP ÁNH SÁNG PHỤ ---
            Rune lightRune = ResolveLightRune(room);
            var lightBox = SpawnSideRuneBox(lightRune, new Vector2(originX + 1.15f, baseY + 0.62f));

            // Gắn hào quang phát sáng trên hộp Ánh sáng (Order = 14) để luôn thấy rõ trong bóng tối
            var boxHaloObj = new GameObject("Hào quang Hộp Ánh Sáng");
            boxHaloObj.transform.SetParent(lightBox.transform, false);
            var boxHalo = DemoArt.Paint(boxHaloObj, "V09Light", new Vector2(3.8f, 3.8f), 14, new Color(1f, 0.90f, 0.55f, 0.42f));
            boxHalo.gameObject.AddComponent<DungeonGlow>().Setup(0.42f);

            // Màn tối che phủ khu vực giải đố (tự tan dần khi hộp Ánh sáng hoặc tia gương chiếu vào)
            var darkOverlay = Draw("Màn tối Hầm Mộ Đỏ", "Solid", new Vector2(originX + 9.2f, baseY + 1.65f), new Vector2(18.2f, 3.5f), 13, new Color(0.05f, 0.01f, 0.03f, 0.84f));
            var lanternA = Draw("Đuốc cộng hưởng I", "V09Light", new Vector2(originX + 4.6f, baseY + 1.6f), new Vector2(4.6f, 4.6f), 14, new Color(1f, 0.84f, 0.48f, 0.04f));
            var lanternB = Draw("Đuốc cộng hưởng II", "V09Light", new Vector2(originX + 12.2f, baseY + 1.6f), new Vector2(5.0f, 5.0f), 14, new Color(1f, 0.72f, 0.42f, 0.04f));

            var darkZone = Obj("Bộ chiếu sáng khu vực tối", Vector2.zero).AddComponent<Level08DarknessZone>();
            darkZone.Setup(darkOverlay, lightBox.transform, new Vector2(originX + 9.2f, baseY + 1.4f), 9.4f, lanternA, lanternB);

            // --- 2. CÂU ĐỐ PHỐI HỢP HỘP ÁNH SÁNG VÀ GƯƠNG ---
            var pedestalPos = new Vector2(originX + 3.45f, baseY + 0.18f);
            var pedestal = Draw("Bệ tụ sáng Hầm Đỏ", "DSeal" + lightRune, pedestalPos, new Vector2(1.25f, 0.30f), 3);
            Draw("Biểu tượng Hộp Ánh Sáng", "DIcon" + lightRune, pedestalPos + new Vector2(0f, 1.55f), Vector2.one * 0.48f, -2);

            var mirrorA = Draw("Gương phản chiếu Hầm Đỏ", "DMirror", new Vector2(originX + 5.75f, baseY + 0.92f), new Vector2(0.64f, 0.64f), 7);
            var receiver = Draw("Tinh thể thu sáng Hầm Đỏ", "DReceiver", new Vector2(originX + 8.35f, baseY + 2.15f), new Vector2(0.64f, 0.64f), 7);
            var raySourceToMirror = Draw("Tia sáng nguồn -> gương", "Solid", pedestalPos, new Vector2(1f, 0.09f), 14, new Color(1f, 0.88f, 0.45f, 0f));
            var rayMirrorToTarget = Draw("Tia sáng gương -> thu", "Solid", mirrorA.transform.position, new Vector2(1f, 0.09f), 14, new Color(1f, 0.92f, 0.52f, 0f));

            // --- 3. CHUỖI GIẢI ĐỐ 3 CÔNG TẮC PHỤ THUỘC (I -> II -> III) ---
            // Đặt công tắc II trên gờ cao nhẹ để kết hợp di chuyển vượt địa hình
            OneWay(originX + 12.2f, 2.5f, baseY + 1.35f);

            var sw1 = Draw("Huyết Ấn Công Tắc I", "DIcon" + lightRune, new Vector2(originX + 10.4f, baseY + 0.62f), Vector2.one * 0.56f, 7, new Color(0.45f, 0.45f, 0.48f, 1f));
            var sw2 = Draw("Huyết Ấn Công Tắc II", "DIcon" + lightRune, new Vector2(originX + 13.45f, baseY + 1.92f), Vector2.one * 0.56f, 7, new Color(0.45f, 0.45f, 0.48f, 1f));
            var sw3 = Draw("Huyết Ấn Công Tắc III", "DIcon" + lightRune, new Vector2(originX + 16.4f, baseY + 0.62f), Vector2.one * 0.56f, 7, new Color(0.45f, 0.45f, 0.48f, 1f));

            // --- 4. PHÒNG BÍ MẬT CHỨA VẬT PHẨM HIẾM ---
            var secretGate = Draw("Cổng Phòng Bí Mật Hầm Đỏ", "DGate", new Vector2(originX + 18.8f, baseY + 1.45f), new Vector2(0.58f, 2.9f), 6, new Color(0.95f, 0.35f, 0.42f, 0.95f));
            var gateCol = secretGate.gameObject.AddComponent<BoxCollider2D>();
            gateCol.size = new Vector2(0.50f, 2.9f);

            var rareChestView = Draw("Rương Cổ Vật Hầm Mộ Đỏ", "V11ChestLegend", new Vector2(originX + 20.9f, baseY + 0.56f), new Vector2(0.98f, 0.88f), 4);
            var rareChest = rareChestView.gameObject.AddComponent<DungeonBonusChest>();
            rareChest.Setup(run, 100, room);
            run.BonusChests.Add(rareChest);

            var rareItemView = Draw("Vật phẩm hiếm: Lõi Huyết Quang", "V10Gift", new Vector2(originX + 22.5f, baseY + 0.78f), Vector2.one * 0.58f, 8, new Color(1f, 0.82f, 0.38f, 1f));
            rareItemView.gameObject.AddComponent<Level08RareRelic>().Setup();

            // Khởi tạo bộ điều khiển chuỗi công tắc phụ thuộc
            var switchChain = Obj("Chuỗi công tắc phụ thuộc Hầm Đỏ", Vector2.zero).AddComponent<Level08SwitchChain>();
            switchChain.Setup(new[] { sw1, sw2, sw3 }, secretGate, gateCol, darkZone);

            // Khởi tạo câu đố hộp Ánh sáng + gương và liên kết mở khóa Công tắc I
            var lightPuzzle = Obj("Câu đố Ánh sáng + Gương", Vector2.zero).AddComponent<Level08LightMirrorPuzzle>();
            lightPuzzle.Setup(lightBox, pedestal, mirrorA, receiver, raySourceToMirror, rayMirrorToTarget, darkZone, switchChain);
        }

        private Rune ResolveLightRune(DungeonRoom room)
        {
            string[] preferred = { "Light", "Solar", "Sun", "Radiant", "Holy", "Arcane" };
            if (room != null && room.Seals != null)
            {
                foreach (var seal in room.Seals)
                {
                    if (seal == null) continue;
                    string eName = seal.Element.ToString();
                    foreach (var p in preferred)
                    {
                        if (eName.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0) return seal.Element;
                    }
                }
            }
            foreach (var name in Enum.GetNames(typeof(Rune)))
            {
                foreach (var p in preferred)
                {
                    if (name.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
                        return (Rune)Enum.Parse(typeof(Rune), name);
                }
            }
            if (room != null && room.Seals != null && room.Seals.Count > 0 && room.Seals[0] != null)
                return room.Seals[0].Element;

            return Rune.Flame;
        }

        private void BuildLevel08DarkKnightArena(Camera cam, DungeonRoom bossRoom)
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
                        n.IndexOf("Knight", StringComparison.OrdinalIgnoreCase) >= 0)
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

            float centerX = boss.transform.position.x - 4.2f;

            // Lớp môi trường cộng thêm cho chuyển pha đấu trường (Order = -14, không ảnh hưởng collider/AI gốc)
            var arenaMood = Draw("Khí quyển Huyết Nguyệt đấu trường", "Solid", new Vector2(centerX, 3.2f), new Vector2(22f, 10f), -14, new Color(0.45f, 0.03f, 0.08f, 0f));

            // 2 đài lửa đấu trường sẽ bùng sáng khi chuyển sang Pha II
            var brazierL = Draw("Đài lửa đấu trường Trái", "V09Light", new Vector2(centerX - 5.2f, 2.6f), new Vector2(3.8f, 3.8f), -2, new Color(1f, 0.32f, 0.18f, 0f));
            var brazierR = Draw("Đài lửa đấu trường Phải", "V09Light", new Vector2(centerX + 5.2f, 2.6f), new Vector2(3.8f, 3.8f), -2, new Color(1f, 0.32f, 0.18f, 0f));

            // 2 bệ né một chiều ẩn sẵn, hiện lên từ Pha II để mở rộng không gian phản ứng mà không chắn đường Boss
            var dodgeL = CreatePhaseLedge("Bệ né Pha II Trái", new Vector2(centerX - 3.9f, 2.0f), 2.2f);
            var dodgeR = CreatePhaseLedge("Bệ né Pha II Phải", new Vector2(centerX + 3.9f, 2.0f), 2.2f);

            var enhancer = Obj("Nâng cấp đấu trường Kỵ sĩ Bóng tối", Vector2.zero).AddComponent<Level08DarkKnightEnhancer>();
            enhancer.Setup(boss, cam, root, centerX, arenaMood, brazierL, brazierR, dodgeL, dodgeR);
        }

        private GameObject CreatePhaseLedge(string name, Vector2 center, float width)
        {
            var view = Draw(name, "V10Tile" + biome, center, new Vector2(width, 0.22f), 2, new Color(1f, 0.72f, 0.72f, 0.95f), true);
            var col = view.gameObject.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, 0.22f);
            col.usedByEffector = true;
            var eff = view.gameObject.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 180f;
            view.gameObject.SetActive(false);
            return view.gameObject;
        }
    }

    // ==================== HẠNG MỤC 1: COMPONENT CHIẾU SÁNG KHU VỰC TỐI ĐỘC LẬP ====================
    public sealed class Level08DarknessZone : MonoBehaviour
    {
        private SpriteRenderer shroud;
        private Transform lightSource;
        private Vector2 zoneCenter;
        private float zoneHalfWidth;
        private SpriteRenderer lanternA;
        private SpriteRenderer lanternB;
        private bool permanentlyLit;
        private float currentAlpha = 0.84f;

        public void Setup(SpriteRenderer darkOverlay, Transform lightBoxTransform, Vector2 center, float halfW, SpriteRenderer lA, SpriteRenderer lB)
        {
            shroud = darkOverlay;
            lightSource = lightBoxTransform;
            zoneCenter = center;
            zoneHalfWidth = halfW;
            lanternA = lA;
            lanternB = lB;
        }

        public void SetPermanentlyLit() => permanentlyLit = true;

        private void Update()
        {
            if (shroud == null) return;

            float targetAlpha = 0.84f;
            float lanternAlpha = 0.05f;

            if (permanentlyLit)
            {
                targetAlpha = 0.08f;
                lanternAlpha = 0.36f + Mathf.PingPong(Time.time * 0.22f, 0.10f);
            }
            else if (lightSource != null)
            {
                float dx = Mathf.Abs(lightSource.position.x - zoneCenter.x);
                float dy = Mathf.Abs(lightSource.position.y - zoneCenter.y);
                if (dx <= zoneHalfWidth && dy <= 2.4f)
                {
                    // Càng đưa hộp Ánh sáng vào sâu khu vực tối, màn tối càng giãn ra rõ rệt
                    float proximity = 1f - Mathf.Clamp01(dx / zoneHalfWidth);
                    targetAlpha = Mathf.Lerp(0.56f, 0.26f, proximity);
                    lanternAlpha = Mathf.Lerp(0.14f, 0.28f, proximity);
                }
            }

            currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, Time.deltaTime * 1.1f);
            var c = shroud.color;
            shroud.color = new Color(c.r, c.g, c.b, currentAlpha);

            if (lanternA != null)
            {
                var ca = lanternA.color;
                lanternA.color = new Color(ca.r, ca.g, ca.b, lanternAlpha);
            }
            if (lanternB != null)
            {
                var cb = lanternB.color;
                lanternB.color = new Color(cb.r, cb.g, cb.b, lanternAlpha);
            }
        }
    }

    // ==================== HẠNG MỤC 2: CÂU ĐỐ HỘP ÁNH SÁNG + GƯƠNG ====================
    public sealed class Level08LightMirrorPuzzle : MonoBehaviour
    {
        private DungeonRuneBox lightBox;
        private SpriteRenderer pedestal;
        private SpriteRenderer mirror;
        private SpriteRenderer receiver;
        private SpriteRenderer rayIn;
        private SpriteRenderer rayOut;
        private Level08DarknessZone darkZone;
        private Level08SwitchChain switchChain;
        private Player hero;

        private Vector3 rayInUnitScale;
        private Vector3 rayOutUnitScale;
        private int angleStep; // 0, 1, 2 -> bước 2 khớp đúng bộ thu sáng
        private float touchCooldown;
        private bool powered;
        private bool solved;

        public void Setup(DungeonRuneBox box, SpriteRenderer pad, SpriteRenderer mir, SpriteRenderer rec, SpriteRenderer rIn, SpriteRenderer rOut, Level08DarknessZone dz, Level08SwitchChain chain)
        {
            lightBox = box;
            pedestal = pad;
            mirror = mir;
            receiver = rec;
            rayIn = rIn;
            rayOut = rOut;
            darkZone = dz;
            switchChain = chain;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();

            rayInUnitScale = rayIn != null ? rayIn.transform.localScale : Vector3.one;
            rayOutUnitScale = rayOut != null ? rayOut.transform.localScale : Vector3.one;
        }

        private void Update()
        {
            if (lightBox == null || pedestal == null || mirror == null) return;
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();

            powered = solved || Vector2.Distance(lightBox.transform.position, pedestal.transform.position) < 0.95f;
            pedestal.color = powered ? new Color(1f, 0.92f, 0.45f, 1f) : Color.white;

            if (touchCooldown > 0f) touchCooldown -= Time.deltaTime;

            // Xoay gương khi người chơi chạm vào gương
            if (!solved && hero != null && touchCooldown <= 0f && Vector2.Distance(hero.transform.position, mirror.transform.position) < 0.85f)
            {
                touchCooldown = 0.8f;
                angleStep = (angleStep + 1) % 3;
                if (!powered)
                {
                    Level08BannerUI.Show("Đặt hộp Ánh sáng lên bệ tụ sáng để cấp nguồn cho gương!");
                }
            }

            UpdateBeams();

            if (!solved && powered && angleStep == 2)
            {
                solved = true;
                if (receiver != null) receiver.color = new Color(1f, 0.95f, 0.55f, 1f);
                if (darkZone != null) darkZone.SetPermanentlyLit();
                if (switchChain != null) switchChain.UnlockChain();
                Level08BannerUI.Show("Ánh sáng đã xua tan Hầm Tối! Kích hoạt chuỗi 3 Huyết Ấn (I → II → III).");
            }
        }

        private void UpdateBeams()
        {
            if (rayIn == null || rayOut == null) return;

            if (!powered)
            {
                SetAlpha(rayIn, 0f);
                SetAlpha(rayOut, 0f);
                return;
            }

            Vector2 src = (Vector2)pedestal.transform.position + new Vector2(0f, 0.45f);
            Vector2 mid = mirror.transform.position;
            PositionRay(rayIn, rayInUnitScale, src, mid, 0.85f);

            Vector2 target = angleStep == 2
                ? (Vector2)receiver.transform.position
                : mid + (angleStep == 0 ? new Vector2(2.3f, -0.45f) : new Vector2(2.4f, 0.35f));

            PositionRay(rayOut, rayOutUnitScale, mid, target, 0.90f);
            Vector2 dir = target - mid;
            mirror.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg * 0.5f);
        }

        private static void PositionRay(SpriteRenderer ray, Vector3 unitScale, Vector2 a, Vector2 b, float alpha)
        {
            Vector2 dir = b - a;
            float dist = Mathf.Max(0.05f, dir.magnitude);
            float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            ray.transform.position = a + dir * 0.5f;
            ray.transform.rotation = Quaternion.Euler(0f, 0f, deg);
            ray.transform.localScale = new Vector3(unitScale.x * dist, unitScale.y, unitScale.z);
            SetAlpha(ray, alpha);
        }

        private static void SetAlpha(SpriteRenderer sr, float a)
        {
            var c = sr.color;
            sr.color = new Color(c.r, c.g, c.b, a);
        }
    }

    // ==================== HẠNG MỤC 3: CHUỖI CÔNG TẮC PHỤ THUỘC (I -> II -> III) ====================
    public sealed class Level08SwitchChain : MonoBehaviour
    {
        private SpriteRenderer[] switches;
        private SpriteRenderer secretGate;
        private BoxCollider2D gateCollider;
        private Level08DarknessZone darkZone;
        private Player hero;
        private bool chainUnlocked;
        private int nextIndex;
        private float hintCooldown;

        public void Setup(SpriteRenderer[] swList, SpriteRenderer gate, BoxCollider2D col, Level08DarknessZone dz)
        {
            switches = swList;
            secretGate = gate;
            gateCollider = col;
            darkZone = dz;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();
        }

        public void UnlockChain() => chainUnlocked = true;

        private void Update()
        {
            if (switches == null || nextIndex >= switches.Length) return;
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hintCooldown > 0f) hintCooldown -= Time.deltaTime;

            // Cập nhật màu phản hồi trực quan cho từng công tắc
            for (int i = 0; i < switches.Length; i++)
            {
                if (switches[i] == null) continue;
                if (i < nextIndex)
                {
                    switches[i].color = new Color(0.42f, 1f, 0.70f, 1f); // Đã kích hoạt
                }
                else if (chainUnlocked && i == nextIndex)
                {
                    float p = 0.72f + Mathf.PingPong(Time.time * 1.4f, 0.28f);
                    switches[i].color = new Color(1f, 0.78f * p, 0.28f, 1f); // Công tắc cần bật tiếp theo
                }
                else
                {
                    switches[i].color = new Color(0.42f, 0.42f, 0.48f, 0.85f); // Đang bị khóa phụ thuộc
                }
            }

            if (hero == null) return;

            // Kiểm tra tương tác theo đúng thứ tự phụ thuộc
            for (int i = nextIndex; i < switches.Length; i++)
            {
                if (switches[i] == null) continue;
                if (Vector2.Distance(hero.transform.position, switches[i].transform.position) < 0.85f)
                {
                    if (!chainUnlocked)
                    {
                        if (hintCooldown <= 0f)
                        {
                            hintCooldown = 2.0f;
                            Level08BannerUI.Show("Huyết Ấn bị phong ấn! Hãy giải câu đố Ánh sáng + Gương trước.");
                        }
                        return;
                    }

                    if (i == nextIndex)
                    {
                        nextIndex++;
                        if (nextIndex >= switches.Length)
                        {
                            if (gateCollider != null) gateCollider.enabled = false;
                            if (secretGate != null) secretGate.color = new Color(0.95f, 0.35f, 0.42f, 0.14f);
                            if (darkZone != null) darkZone.SetPermanentlyLit();
                            Level08BannerUI.Show("Chuỗi 3 Huyết Ấn hoàn tất! Phòng bí mật Hầm Mộ Đỏ đã mở.");
                        }
                        else
                        {
                            Level08BannerUI.Show("Đã kích hoạt Huyết Ấn " + nextIndex + "/3! Tìm công tắc kế tiếp.");
                        }
                    }
                    else if (hintCooldown <= 0f)
                    {
                        hintCooldown = 1.8f;
                        Level08BannerUI.Show("Công tắc này đang khóa! Hãy kích hoạt Huyết Ấn số " + (nextIndex + 1) + " trước.");
                    }
                    break;
                }
            }
        }
    }

    // ==================== HẠNG MỤC 4: VẬT PHẨM HIẾM PHÒNG BÍ MẬT ====================
    public sealed class Level08RareRelic : MonoBehaviour
    {
        private Player hero;
        private Vector3 startPos;
        private bool collected;

        public void Setup()
        {
            startPos = transform.position;
            hero = UnityEngine.Object.FindFirstObjectByType<Player>();
        }

        private void Update()
        {
            if (collected) return;
            transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * 3.5f) * 0.13f, 0f);
            if (hero == null) hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero != null && Vector2.Distance(hero.transform.position, transform.position) < 0.85f)
            {
                collected = true;
                var aura = new GameObject("Hào quang Lõi Huyết Quang");
                aura.transform.SetParent(hero.transform, false);
                var sr = DemoArt.Paint(aura, "V09Light", new Vector2(1.9f, 1.9f), 8, new Color(1f, 0.82f, 0.36f, 0.36f));
                sr.gameObject.AddComponent<DungeonGlow>().Setup(0.36f);

                Level08BannerUI.Show("Thu thập vật phẩm hiếm: Lõi Huyết Quang!");
                gameObject.SetActive(false);
            }
        }
    }

    // ==================== HẠNG MỤC 5, 6, 7: KỴ SĨ BÓNG TỐI (CẢNH BÁO, MÔI TRƯỜNG PHA, CÂN BẰNG) ====================
    public sealed class Level08DarkKnightEnhancer : MonoBehaviour
    {
        // Tham số cân bằng thời gian phản ứng (Hạng mục 7)
        private const float Phase2TelegraphDuration = 1.15f;
        private const float Phase3TelegraphDuration = 0.95f;
        private const float Phase2Interval = 4.4f;
        private const float Phase3Interval = 3.4f;

        private DungeonEnemy boss;
        private Camera cam;
        private Transform root;
        private float arenaCenterX;
        private SpriteRenderer arenaMood;
        private SpriteRenderer brazierL;
        private SpriteRenderer brazierR;
        private GameObject dodgeL;
        private GameObject dodgeR;

        private int currentPhase = 1;
        private float maxHpDetected = -1f;
        private float attackTimer = 3.8f;

        public void Setup(DungeonEnemy guardian, Camera mainCam, Transform parentRoot, float centerX, SpriteRenderer mood, SpriteRenderer bL, SpriteRenderer bR, GameObject ledgeL, GameObject ledgeR)
        {
            boss = guardian;
            cam = mainCam;
            root = parentRoot;
            arenaCenterX = centerX;
            arenaMood = mood;
            brazierL = bL;
            brazierR = bR;
            dodgeL = ledgeL;
            dodgeR = ledgeR;
        }

        private void Update()
        {
            if (boss == null || !boss.gameObject.activeInHierarchy) return;

            float ratio = ReadHpRatioSafe(boss);

            // Chuyển Pha II (<= 65% HP): Huyết Nguyệt + Đài lửa + Mở 2 bệ né trên cao
            if (currentPhase == 1 && ratio <= 0.65f)
            {
                currentPhase = 2;
                ApplyPhase2Environment();
                StartCoroutine(PlayPhaseShift("Kỵ sĩ Bóng tối triệu hồi Huyết Nguyệt — PHA II", new Color(1f, 0.25f, 0.32f, 0.92f)));
            }
            // Chuyển Pha III (<= 30% HP): Nhật Thực Đỏ + Nhịp đánh nhanh hơn nhưng vẫn giữ ngưỡng phản ứng 0.95s
            else if (currentPhase == 2 && ratio <= 0.30f)
            {
                currentPhase = 3;
                ApplyPhase3Environment();
                StartCoroutine(PlayPhaseShift("Kỵ sĩ Bóng tối bước vào Nhật Thực Đỏ — PHA III", new Color(0.85f, 0.16f, 0.65f, 0.95f)));
            }

            // Chu kỳ cảnh báo đòn đánh vùng nguy hiểm đã cân bằng thời gian phản ứng
            if (currentPhase >= 2)
            {
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0f)
                {
                    attackTimer = currentPhase == 3 ? Phase3Interval : Phase2Interval;
                    float telegraph = currentPhase == 3 ? Phase3TelegraphDuration : Phase2TelegraphDuration;

                    // Chọn vị trí gần người chơi trong phạm vi đấu trường để buộc di chuyển hợp lý
                    var hero = UnityEngine.Object.FindFirstObjectByType<Player>();
                    float targetX = hero != null
                        ? Mathf.Clamp(hero.transform.position.x, arenaCenterX - 5.0f, arenaCenterX + 5.0f)
                        : arenaCenterX + UnityEngine.Random.Range(-4.2f, 4.2f);

                    StartCoroutine(SpawnCrimsonStrikeTelegraph(new Vector2(targetX, 0.14f), telegraph));
                }
            }
        }

        private void ApplyPhase2Environment()
        {
            // Đổi tông bầu không khí sang Huyết Nguyệt mà không xóa hay đụng chạm collider gốc
            StartCoroutine(FadeSpriteColor(arenaMood, new Color(0.48f, 0.04f, 0.10f, 0.34f), 0.9f));
            StartCoroutine(FadeSpriteColor(brazierL, new Color(1f, 0.36f, 0.18f, 0.42f), 0.8f));
            StartCoroutine(FadeSpriteColor(brazierR, new Color(1f, 0.36f, 0.18f, 0.42f), 0.8f));
            if (dodgeL != null) dodgeL.SetActive(true);
            if (dodgeR != null) dodgeR.SetActive(true);
        }

        private void ApplyPhase3Environment()
        {
            // Chuyển sang Nhật Thực Đỏ đậm hơn + tăng ánh sáng đài lửa để giữ độ tương phản sắc nét
            StartCoroutine(FadeSpriteColor(arenaMood, new Color(0.28f, 0.02f, 0.18f, 0.46f), 0.9f));
            StartCoroutine(FadeSpriteColor(brazierL, new Color(1f, 0.62f, 0.24f, 0.58f), 0.8f));
            StartCoroutine(FadeSpriteColor(brazierR, new Color(1f, 0.62f, 0.24f, 0.58f), 0.8f));
        }

        private IEnumerator FadeSpriteColor(SpriteRenderer sr, Color target, float duration)
        {
            if (sr == null) yield break;
            Color start = sr.color;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                if (sr != null) sr.color = Color.Lerp(start, target, Mathf.Clamp01(t / duration));
                yield return null;
            }
        }

        private IEnumerator PlayPhaseShift(string message, Color ringColor)
        {
            Level08BannerUI.Show(message, 3.0f);

            var wave = new GameObject("Sóng chuyển pha Kỵ sĩ Bóng tối");
            wave.transform.SetParent(root, false);
            wave.transform.position = boss.transform.position;
            var sr = DemoArt.Paint(wave, "V09Light", Vector2.one * 1.5f, 12, ringColor);
            Vector3 baseScale = wave.transform.localScale;

            float oldScale = Time.timeScale;
            Time.timeScale = 0.28f;
            yield return new WaitForSecondsRealtime(0.16f);
            Time.timeScale = oldScale;

            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.deltaTime;
                float p = elapsed / 0.45f;
                if (sr != null)
                {
                    float mult = Mathf.Lerp(1f, 4.4f, p);
                    wave.transform.localScale = baseScale * mult;
                    sr.color = new Color(ringColor.r, ringColor.g, ringColor.b, 1f - p);
                }
                if (cam != null)
                {
                    cam.transform.position += new Vector3(UnityEngine.Random.Range(-0.10f, 0.10f), UnityEngine.Random.Range(-0.07f, 0.07f), 0f);
                }
                yield return null;
            }
            if (wave != null) UnityEngine.Object.Destroy(wave);
        }

        private IEnumerator SpawnCrimsonStrikeTelegraph(Vector2 pos, float telegraphDuration)
        {
            var zone = new GameObject("Cảnh báo Trụ Huyết Ảnh");
            zone.transform.SetParent(root, false);
            zone.transform.position = pos;

            // Khung cảnh báo màu vàng-đỏ tương phản cao trên nền Hầm Mộ Đỏ (Order = 9..11)
            var border = DemoArt.Paint(zone, "Solid", new Vector2(2.0f, 0.24f), 9, new Color(1f, 0.24f, 0.34f, 0.42f));
            var fillObj = new GameObject("Thanh nạp cảnh báo boss");
            fillObj.transform.SetParent(zone.transform, false);
            DemoArt.Paint(fillObj, "Solid", new Vector2(2.0f, 0.20f), 10, new Color(1f, 0.78f, 0.22f, 0.88f));
            Vector3 fillFullScale = fillObj.transform.localScale;

            // Cột sáng báo trước dọc thân đòn để người chơi nhận biết ngay từ xa
            var beamWarnObj = new GameObject("Tia báo trước Trụ Huyết Ảnh");
            beamWarnObj.transform.SetParent(zone.transform, false);
            beamWarnObj.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            var beamWarn = DemoArt.Paint(beamWarnObj, "Solid", new Vector2(0.18f, 2.6f), 10, new Color(1f, 0.75f, 0.25f, 0.35f));

            float t = 0f;
            while (t < telegraphDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / telegraphDuration);
                if (fillObj != null)
                    fillObj.transform.localScale = new Vector3(fillFullScale.x * p, fillFullScale.y, fillFullScale.z);
                if (beamWarn != null)
                    beamWarn.color = new Color(1f, Mathf.Lerp(0.75f, 0.22f, p), 0.25f, Mathf.Lerp(0.25f, 0.75f, p));
                yield return null;
            }

            // Kích hoạt Trụ Huyết Ảnh sau khi hết thời gian báo trước
            if (beamWarnObj != null) UnityEngine.Object.Destroy(beamWarnObj);
            if (border != null) border.color = new Color(1f, 0.20f, 0.30f, 0.95f);

            var pillarObj = new GameObject("Trụ Huyết Ảnh bùng nổ");
            pillarObj.transform.SetParent(zone.transform, false);
            pillarObj.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            DemoArt.Paint(pillarObj, "DHazardBlood", new Vector2(1.85f, 2.0f), 11, new Color(1f, 0.38f, 0.48f, 1f));

            // Đẩy lùi vừa phải nếu người chơi vẫn đứng trong tâm trụ (tránh lỗi đột tử bất công)
            var hero = UnityEngine.Object.FindFirstObjectByType<Player>();
            if (hero != null && Mathf.Abs(hero.transform.position.x - pos.x) < 0.95f && hero.transform.position.y < pos.y + 1.6f)
            {
                var rb = hero.GetComponent<Rigidbody2D>();
                if (rb != null) rb.AddForce(new Vector2(hero.transform.position.x < pos.x ? -200f : 200f, 150f));
            }

            yield return new WaitForSeconds(0.40f);
            if (zone != null) UnityEngine.Object.Destroy(zone);
        }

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

    // ==================== HIỂN THỊ THÔNG BÁO LEVEL 08 ====================
    public sealed class Level08BannerUI : MonoBehaviour
    {
        private static Level08BannerUI instance;
        private string currentMessage;
        private float hideAt;

        public static void Show(string message, float duration = 2.8f)
        {
            if (instance == null)
            {
                var go = new GameObject("Level08BannerUI");
                instance = go.AddComponent<Level08BannerUI>();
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
            style.normal.textColor = new Color(1f, 0.90f, 0.72f, 1f);
            float w = Mathf.Min(Screen.width - 40f, 660f);
            GUI.Box(new Rect((Screen.width - w) * 0.5f, 24f, w, 42f), currentMessage, style);
        }
    }
}