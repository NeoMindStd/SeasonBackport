using System;
using EFT;
using UnityEngine;
using Il2CppGeneric = Il2CppSystem.Collections.Generic;

namespace SPTushonka.SeasonBackport.Povodyr.Brain;

internal static class BotExtensions
{
    extension(EnemyInfo enemy)
    {
        public float UnseenSeconds
        {
            get { return Time.time - enemy.PersonalLastSeenTime; }
        }

        public bool CanBeShot
        {
            get { return enemy.IsVisible && enemy.CanShoot; }
        }

        private bool IsAlive
        {
            get { return enemy.Person != null && enemy.Person.HealthController.IsAlive; }
        }
    }

    extension(GroupPoint point)
    {
        public bool HidesFrom(Il2CppGeneric.HashSet<Vector3> enemies, float minDistance)
        {
            return PointsSearchHelper.CanIHide(point.Position, point.WallDirection, enemies, minDistance * minDistance, true, false);
        }
    }

    extension(BotOwner bot)
    {
        public bool IsIn(CustomNavigationPoint cover)
        {
            return cover != null && bot.Memory.IsInCover && bot.Memory.BotCurrentCoverInfo.CovPoint.GroupPoint.Id == cover.GroupPoint.Id;
        }

        public void CollectEnemyPositions(Il2CppGeneric.HashSet<Vector3> positions)
        {
            positions.Clear();
            foreach (var pair in bot.EnemiesController.EnemyInfos)
            {
                var enemy = pair.Value;
                if (enemy.IsAlive)
                {
                    positions.Add(enemy.CurrPosition);
                }
            }
        }

        public bool TryGetGoalPosition(out Vector3 position)
        {
            var goal = bot.Memory.GoalEnemy;
            var isAlive = goal != null && goal.IsAlive;
            position = isAlive ? goal.Person.Position : default;
            return isAlive;
        }

        public bool TryGetTargetPosition(out Vector3 position)
        {
            if (bot.TryGetGoalPosition(out position))
            {
                return true;
            }

            var closest = float.MaxValue;
            var botPosition = bot.Position;
            foreach (var pair in bot.EnemiesController.EnemyInfos)
            {
                var enemy = pair.Value;
                if (!enemy.IsAlive)
                {
                    continue;
                }

                var enemyPosition = enemy.CurrPosition;
                var distance = (enemyPosition - botPosition).sqrMagnitude;
                if (distance < closest)
                {
                    closest = distance;
                    position = enemyPosition;
                }
            }

            return closest < float.MaxValue;
        }

        public CustomNavigationPoint FindClosestCover(Func<GroupPoint, bool> isGood)
        {
            var cover = bot.Covers.FindClosestPoint(bot.Position, 0f, bot.Position, false, isGood, false);

            // The game returns any free cover when none is good
            return cover != null && isGood(cover.GroupPoint) ? cover : null;
        }
    }
}
