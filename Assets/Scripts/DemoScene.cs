using System;
using UnityEngine;

namespace BoxPusher
{
    [DefaultExecutionOrder(-100)]
    public sealed class DemoScene : MonoBehaviour
    {
        [SerializeField] private int levelIndex = -1;
        [SerializeField] private bool baked;

        public void Configure(int index, bool containsContent)
        {
            levelIndex = index;
            baked = containsContent;
        }

        private void Awake()
        {
            if (!baked)
                new DungeonFactory(transform, levelIndex).Build();
        }

        public void Assemble(Func<string, Transform, GameObject> instantiatePrefab)
        {
            var factory = new SceneFactory(transform, instantiatePrefab);
            if (levelIndex < 0)
                factory.CreateMenu();
            else
                factory.CreateLevel(levelIndex);
        }
    }
}
