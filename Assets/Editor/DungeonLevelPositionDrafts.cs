using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BoxPusher.Editor
{
    internal sealed class DungeonLevelPositionDrafts : ScriptableObject
    {
        [Serializable]
        private struct Draft
        {
            public int Level;
            public DungeonPositionId Id;
            public float X;
        }

        [SerializeField] private List<Draft> entries = new();

        public float? Get(DungeonPositionAnchor anchor)
        {
            int index = Index(anchor);
            return index < 0 ? null : entries[index].X;
        }

        public void Set(DungeonPositionAnchor anchor, float? x, bool undo = true)
        {
            int index = Index(anchor);
            if (!x.HasValue && index < 0)
                return;
            if (x.HasValue && index >= 0 && entries[index].X.Equals(x.Value))
                return;

            if (undo)
                Undo.RecordObject(this, x.HasValue ? "Move level position draft" : "Revert level position draft");
            if (!x.HasValue)
                entries.RemoveAt(index);
            else if (index >= 0)
                entries[index] = new Draft { Level = anchor.Level, Id = anchor.Id, X = x.Value };
            else
                entries.Add(new Draft { Level = anchor.Level, Id = anchor.Id, X = x.Value });
        }

        private int Index(DungeonPositionAnchor anchor) =>
            entries.FindIndex(entry => entry.Level == anchor.Level && entry.Id == anchor.Id);
    }
}
