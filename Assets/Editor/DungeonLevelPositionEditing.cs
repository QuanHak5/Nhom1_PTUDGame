using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BoxPusher.Editor
{
    [InitializeOnLoad]
    internal static class DungeonLevelPositionEditing
    {
        private static readonly HashSet<DungeonLevelOverrides> edited = new();

        static DungeonLevelPositionEditing()
        {
            Undo.undoRedoPerformed += () => EditorApplication.delayCall += SaveUndoChanges;
        }

        public static string Validate(DungeonLevelPreviewData data, DungeonLevelPreviewData.Item item, float x)
        {
            if (item == null || !item.Anchor.HasValue)
                return "Đối tượng này chỉ đọc.";

            DungeonPositionAnchor anchor = item.Anchor.Value;
            if (!anchor.Accepts(x))
                return $"X phải nằm trong [{anchor.MinX:0.00}, {anchor.MaxX:0.00}].";

            Bounds moved = item.Bounds;
            moved.center += Vector3.right * (x - item.Position.x);
            var supports = new List<Bounds>();
            foreach (var other in data.Items)
            {
                if (other == item || !other.HasCollider)
                    continue;

                float overlapX = Mathf.Min(moved.max.x, other.Bounds.max.x) - Mathf.Max(moved.min.x, other.Bounds.min.x);
                if (overlapX <= .01f)
                    continue;

                float overlapY = Mathf.Min(moved.max.y, other.Bounds.max.y) - Mathf.Max(moved.min.y, other.Bounds.min.y);
                if (other.ColliderEnabled && overlapY > .025f)
                    return "Vị trí chạm collider của " + other.Name + ".";

                bool platform = other.Layer == PreviewLayer.Terrain
                    || (item.Layer == PreviewLayer.Reward && other.Layer == PreviewLayer.Route);
                float clearance = moved.min.y - other.Bounds.max.y;
                if (platform && (other.ColliderEnabled || item.Layer == PreviewLayer.Reward)
                    && clearance >= -.025f && clearance <= .26f)
                    supports.Add(other.Bounds);
            }
            supports.Sort((left, right) => left.min.x.CompareTo(right.min.x));
            float covered = moved.min.x + .04f;
            foreach (Bounds surface in supports)
            {
                if (surface.min.x > covered + .005f)
                    break;
                covered = Mathf.Max(covered, surface.max.x);
                if (covered >= moved.max.x - .04f)
                    return null;
            }
            return "Cần một mặt đỡ cùng tầng dưới toàn bộ đối tượng.";
        }

        // A null X deliberately removes the entry and returns control to the authored position.
        public static bool TryWrite(int level, DungeonLevelPreviewData data, DungeonLevelPreviewData.Item item,
            float? x, out string error)
        {
            error = null;
            if (EditorApplication.isPlayingOrWillChangePlaymode || item == null || !item.Anchor.HasValue
                || item.Anchor.Value.Level != level)
            {
                error = "Chỉ sửa đối tượng được hỗ trợ trong Edit Mode.";
                return false;
            }

            if (x.HasValue)
            {
                error = Validate(data, item, x.Value);
                if (error != null)
                    return false;
            }

            var asset = DungeonLevelOverrides.Load(level);
            if (!asset)
            {
                error = "Thiếu asset LevelOverrides của màn.";
                return false;
            }

            DungeonPositionAnchor anchor = item.Anchor.Value;
            if (!asset.Resolve(anchor).Equals(item.Position))
            {
                error = "Cấu hình đã thay đổi. Tạo lại Preview trước khi lưu.";
                return false;
            }

            if ((!x.HasValue && !asset.HasEntry(anchor.Id)) ||
                (x.HasValue && Mathf.Abs(x.Value - item.Position.x) <= .0005f && asset.HasEntry(anchor.Id)))
                return true;

            string operation = x.HasValue ? "Apply level position" : "Restore authored level position";
            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(asset, operation);
            if (!asset.SetPosition(anchor, x))
                return true;

            edited.Add(asset);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
            Undo.IncrementCurrentGroup();
            return true;
        }

        private static void SaveUndoChanges()
        {
            foreach (DungeonLevelOverrides asset in edited)
                if (asset)
                    AssetDatabase.SaveAssetIfDirty(asset);
        }
    }
}
