#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BoxPusher
{
    public sealed class SmokeDriver : MonoBehaviour
    {
        private readonly WaitForFixedUpdate tick = new();
        private GameManager game;
        private Player player;
        private Rigidbody2D playerBody;

        public void Begin(Action<Exception> report) => StartCoroutine(ReportRoutine(PlayDemo(), report));

        private IEnumerator ReportRoutine(IEnumerator scenario, Action<Exception> report)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(scenario);
            while (stack.Count > 0)
            {
                IEnumerator pending = stack.Peek();
                object yielded = null;
                Exception failure = null;
                bool advanced = false;
                try
                {
                    advanced = pending.MoveNext();
                    if (advanced)
                        yielded = pending.Current;
                }
                catch (Exception exception)
                {
                    failure = exception;
                }

                if (failure != null)
                {
                    report(failure);
                    yield break;
                }

                if (!advanced)
                    stack.Pop();
                else if (yielded is IEnumerator nested)
                    stack.Push(nested);
                else
                    yield return yielded;
            }

            report(null);
        }

        private IEnumerator PlayDemo()
        {
            yield return BindGame(-1);
            game.LoadLevel(0);

            for (int index = 0; index < 6; index++)
            {
                yield return BindGame(index);
                if (index == 0)
                {
                    GameManager beforeRetry = game;
                    yield return WalkTo(2.95f);
                    game.Retry();
                    yield return Until(() => beforeRetry == null, "Retry replaces the current instance");
                    yield return BindGame(index);
                    Check(Mathf.Abs(playerBody.position.x - LevelCatalog.Levels[index].Spawn.x) < 0.15f,
                        "Retry restores the player's spawn");
                }

                yield return Solve(index);
                yield return Until(() => game.Completed, "Victory trigger for " + LevelCatalog.SceneName(index));
                Debug.Log("Box Pusher smoke passed " + LevelCatalog.SceneName(index));
                if (index == 5) game.LoadMenu(); else game.Advance();
            }

            yield return BindGame(-1);
        }

        private IEnumerator BindGame(int index)
        {
            yield return Until(() =>
            {
                game = FindAnyObjectByType<GameManager>();
                return game && game.LevelIndex == index;
            }, "load " + (index < 0 ? "MainMenu" : LevelCatalog.SceneName(index)));

            if (index < 0)
                yield break;

            player = game.CurrentPlayer;
            Check(player, "Scene contains a player");
            playerBody = player.GetComponent<Rigidbody2D>();
            player.ExternalInput = true;
            InputMove(0);
            yield return Until(() => player.Grounded, "Player settles on the floor");
        }

        private IEnumerator Solve(int index)
        {
            LevelDefinition data = LevelCatalog.Levels[index];
            Box[] boxes = FindObjectsByType<Box>().OrderBy(x => x.transform.position.x).ToArray();
            PressureSwitch[] plates = FindObjectsByType<PressureSwitch>()
                .OrderBy(x => x.transform.position.x).ToArray();
            Door door = FindAnyObjectByType<Door>();
            Check(boxes.Length == data.Crates.Length && plates.Length == data.Plates.Length, "Level actors match catalog");
            Check(!door || !door.IsOpen, "Door starts locked");

            switch (index)
            {
                case 0:
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x);
                    yield return Until(() => plates[0].IsPressed && door.IsOpen, "Crate powers gate");
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x - 1.2f);
                    yield return Until(() => !plates[0].IsPressed && !door.IsOpen, "The released gate closes");
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x);
                    yield return CrossCrate(boxes[0]);
                    break;
                case 1:
                    yield return MoveCrate(boxes[0], 1, 10.50f);
                    yield return JumpTo(10.48f, CrateClearance(boxes[0]));
                    Check(playerBody.position.y > 1.32f, "Player reached the crate top");
                    yield return JumpTo(11.60f, data.Platforms[0].yMax + 0.59f);
                    Check(playerBody.position.y > 2.30f, "Player reached the tall ledge");
                    break;
                case 2:
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x);
                    yield return Until(() => plates[0].IsPressed, "First circuit responds");
                    Check(!door.IsOpen, "One circuit cannot open the gate");
                    yield return CrossCrate(boxes[0]);
                    yield return MoveCrate(boxes[1], 1, plates[1].transform.position.x);
                    yield return Until(() => plates[0].IsPressed && plates[1].IsPressed && door.IsOpen,
                        "Both circuits open the gate");
                    yield return CrossCrate(boxes[1]);
                    break;
                case 3:
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x);
                    yield return Until(() => plates[0].IsPressed && !door.IsOpen, "Pulled crate latches the left plate");
                    yield return MoveCrate(boxes[0], 1, plates[1].transform.position.x);
                    yield return Until(() => plates[0].IsPressed && !plates[0].Occupant && door.IsOpen,
                        "Pushed crate opens the return gate while the first plate stays latched");
                    break;
                case 4:
                    Check(!plates[0].Accepts(boxes[0]) && plates[0].Accepts(boxes[1]), "Steel plate checks mass");
                    yield return WalkTo(BodyX(boxes[0]) - 0.93f);
                    yield return CrossCrate(boxes[0]);
                    yield return MoveCrate(boxes[1], 1, plates[0].transform.position.x);
                    yield return Until(() => plates[0].Occupant == boxes[1] && door.IsOpen, "Steel crate opens gate");
                    yield return CrossCrate(boxes[1]);
                    break;
                case 5:
                    MovingPlatform lift = FindAnyObjectByType<MovingPlatform>();
                    Check(lift && !lift.Powered, "Lift starts unpowered");
                    yield return MoveCrate(boxes[0], 1, plates[0].transform.position.x);
                    yield return Until(() => lift.Powered, "Plate powers lift");
                    yield return CrossCrate(boxes[0]);
                    yield return WalkTo(10.8f);
                    yield return Until(() => lift.transform.position.y <= 0.13f, "Lift returns to boarding height");
                    yield return WalkTo(12.55f);
                    yield return Until(() => playerBody.position.y >= 4.03f && player.Grounded, "Lift carries player");
                    yield return JumpTo(14.95f);
                    Check(playerBody.position.y >= 4.0f, "Player reaches upper exit landing");
                    break;
            }

            yield return WalkTo(data.Exit.x);
        }

        private IEnumerator MoveCrate(Box box, int approach, float goal)
        {
            yield return WalkTo(BodyX(box) - approach * 0.91f);
            InputMove(0, grab: true);
            yield return Until(() => player.HeldBox == box, "Grab " + box.name);
            yield return Until(() =>
            {
                float distance = goal - BodyX(box);
                InputMove(Direction(distance, 0.09f), grab: true);
                return Mathf.Abs(distance) <= 0.09f;
            }, "Move " + box.name + " to x=" + goal, 600);
            InputMove(0);
            yield return Until(() => player.HeldBox == null, "Release crate");
        }

        private IEnumerator JumpTo(float target, float moveAbove = float.NegativeInfinity)
        {
            yield return Until(() => player.Grounded, "Grounded before jump");
            bool move = playerBody.position.y >= moveAbove;
            InputMove(move ? Direction(target - playerBody.position.x, 0.08f) : 0f, jump: true);
            yield return Until(() => !player.Grounded, "Jump launches");
            yield return Until(() =>
            {
                move |= playerBody.position.y >= moveAbove;
                InputMove(move ? Direction(target - playerBody.position.x, 0.08f) : 0f);
                return player.Grounded;
            }, "Land after jump to x=" + target);
            InputMove(0);
            Check(Mathf.Abs(target - playerBody.position.x) < 0.36f,
                "Jump reaches x=" + target + " (actual " + playerBody.position.x + ")");
        }

        private IEnumerator CrossCrate(Box box)
        {
            float center = BodyX(box);
            yield return JumpTo(center, CrateClearance(box));
            yield return WalkTo(center + 1.35f);
            yield return Until(() => player.Grounded && playerBody.position.y < 0.75f, "Clear the crate");
        }

        private IEnumerator WalkTo(float target)
        {
            yield return Until(() =>
            {
                if (game.Completed)
                    return true;

                float difference = target - playerBody.position.x;
                InputMove(Direction(difference, 0.08f));
                return Mathf.Abs(difference) <= 0.08f;
            }, "Walk to x=" + target);

            InputMove(0);
        }

        private IEnumerator Until(Func<bool> check, string label, int maxTicks = 430)
        {
            for (int frame = 0; frame < maxTicks; frame++)
            {
                if (check())
                    yield break;
                yield return tick;
            }

            string position = playerBody ? playerBody.position.ToString("F2") : "no player";
            throw new InvalidOperationException(label + " timed out at " + position);
        }

        private void InputMove(float direction, bool jump = false, bool grab = false)
            => player.SetInput(direction, jump, grab);

        private static float Direction(float distance, float tolerance)
            => Mathf.Abs(distance) <= tolerance ? 0f : Mathf.Sign(distance);

        private static float BodyX(Box box) => box.GetComponent<Rigidbody2D>().position.x;

        private static float CrateClearance(Box box) => box.GetComponent<Collider2D>().bounds.max.y + 0.59f;

        private static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
#endif
