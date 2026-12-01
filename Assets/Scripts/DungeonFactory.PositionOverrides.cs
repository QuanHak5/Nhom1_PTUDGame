using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    public sealed partial class DungeonFactory
    {
        private readonly DungeonLevelOverrides levelOverrides;
#if UNITY_EDITOR
        private Dictionary<Transform, DungeonPositionAnchor> previewAnchors;

        public IReadOnlyDictionary<Transform, DungeonPositionAnchor> CollectPreviewAnchors()
        {
            previewAnchors ??= new Dictionary<Transform, DungeonPositionAnchor>();
            return previewAnchors;
        }
#endif

        private Vector2 PlaceAnchor(Transform actor, DungeonPositionId id, Vector2 original, float minX, float maxX)
        {
            if (id == DungeonPositionId.None)
                return original;

            var anchor = new DungeonPositionAnchor(level, id, original, minX, maxX);
#if UNITY_EDITOR
            previewAnchors?.Add(actor, anchor);
#endif
            return levelOverrides ? levelOverrides.Resolve(anchor) : original;
        }
    }
}
