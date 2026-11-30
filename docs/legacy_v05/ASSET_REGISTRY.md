# Asset registry v0.5
Tài nguyên v0.4 được bảo toàn. tools/generate_v05_assets.py tạo mới/cải biên sprite gốc của dự án và SFX tổng hợp, không trích xuất từ game khác. Không có ảnh Shutterstock watermark trong các asset mới.
- DHeroW[Weapon]0..5, DHeroP[Weapon]0..5: thường/tuyệt chiêu 6 vũ khí.
- DHeroCarry0..3, DHeroCast[Flame/Frost/Storm]0..3: nâng và phép riêng.
- DFoe[Type]Wind/Hurt/Attack0..2: trạng thái chiến đấu, chết dùng fade/scale.
- DWFXSword/Spear/Saber/Axe, DCoin, DKey, DCage, DMirror, DReceiver, DLiftMark, DChain, DArrow, DWarning.
- W[Weapon], P[Weapon], BossStrike, FoeSwing, FoeDeath, KeyPickup, ChestReveal, CageOpen, MirrorTurn, CastFlame/Frost/Storm: WAV do script tổng hợp.
- BGM v0.4 giữ nguyên, 5 bản nhạc. Unity sprite metadata và GUID duy nhất, xem STATIC_VALIDATION.txt.
