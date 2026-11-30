using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    // Explicit values are persisted in Unity assets. Never reuse a retired value.
    public enum DungeonPositionId
    {
        None = 0,
        PlayerStart = 1,
        BonusWoodCrate = 2,
        UpperReward = 3,
        CellarReward = 4
    }

    public readonly struct DungeonPositionAnchor
    {
        public readonly int Level;
        public readonly DungeonPositionId Id;
        public readonly Vector2 Authored;
        public readonly float MinX;
        public readonly float MaxX;

        public DungeonPositionAnchor(int level, DungeonPositionId id, Vector2 authored, float minX, float maxX)
        {
            Level = level;
            Id = id;
            Authored = authored;
            MinX = minX;
            MaxX = maxX;
        }

        public bool Accepts(float x) => x >= MinX && x <= MaxX;

        public bool SameAuthoring(Vector2 source, float minX, float maxX) =>
            Authored.Equals(source) && MinX.Equals(minX) && MaxX.Equals(maxX);
    }

    public sealed class DungeonLevelOverrides : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public DungeonPositionId Id;
            public float X;
            public Vector2 Authored;
            public float MinX;
            public float MaxX;
        }

        [SerializeField] private int levelIndex;
        [SerializeField] private List<Entry> positions = new();

        public const string Folder = "LevelOverrides";

        public static DungeonLevelOverrides Load(int level)
        {
            if (level < 0 || level >= DungeonDesign.Count)
                return null;

            var asset = Resources.Load<DungeonLevelOverrides>(Folder + "/" + DungeonDesign.Scene(level));
            return asset && asset.levelIndex == level ? asset : null;
        }

        public Vector2 Resolve(DungeonPositionAnchor anchor)
        {
            if (anchor.Level == levelIndex)
            {
                foreach (Entry entry in positions)
                {
                    if (entry.Id == anchor.Id && anchor.Accepts(entry.X)
                        && anchor.SameAuthoring(entry.Authored, entry.MinX, entry.MaxX))
                        return new Vector2(entry.X, anchor.Authored.y);
                }
            }
            return anchor.Authored;
        }

#if UNITY_EDITOR
        public bool HasEntry(DungeonPositionId id) => positions.Exists(entry => entry.Id == id);

        public bool SetPosition(DungeonPositionAnchor anchor, float? x)
        {
            if (anchor.Level != levelIndex || anchor.Id == DungeonPositionId.None
                || (x.HasValue && !anchor.Accepts(x.Value)))
                return false;

            if (x.HasValue && Mathf.Abs(x.Value - anchor.Authored.x) <= .0005f)
                x = null;

            int index = positions.FindIndex(entry => entry.Id == anchor.Id);
            if (!x.HasValue)
            {
                if (index >= 0)
                    positions.RemoveAt(index);
                return index >= 0;
            }

            var updated = new Entry
            {
                Id = anchor.Id, X = x.Value, Authored = anchor.Authored,
                MinX = anchor.MinX, MaxX = anchor.MaxX
            };
            if (index >= 0)
                positions[index] = updated;
            else
                positions.Add(updated);
            positions.Sort((left, right) => left.Id.CompareTo(right.Id));
            return true;
        }
#endif
    }
}
