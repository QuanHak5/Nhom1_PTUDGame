using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    internal sealed class DungeonEarlyGuidance
    {
        private readonly List<(Transform Anchor, float Radius, string Text, Func<bool> Visible)> lessons = new();

        public void Add(Transform anchor, float radius, string text, Func<bool> visible = null)
            => lessons.Add((anchor, radius, text, visible));

        public string At(Vector2 hero)
        {
            string result = null;
            float nearest = float.PositiveInfinity;
            foreach (var lesson in lessons)
            {
                if (!lesson.Anchor || (lesson.Visible != null && !lesson.Visible()))
                    continue;
                float distance = ((Vector2)lesson.Anchor.position - hero).sqrMagnitude;
                if (distance >= nearest || distance > lesson.Radius * lesson.Radius)
                    continue;
                nearest = distance;
                result = lesson.Text;
            }
            return result;
        }
    }
}
