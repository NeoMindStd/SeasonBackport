using EFT;
using EFT.BodyHitReactions;
using SPTushonka.SeasonBackport.BodyHitReactions;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr.Suite;

internal abstract class SuiteBot(BotOwner bot, Vector3 hidePoint)
{
    public BotOwner Bot { get; } = bot;
    public BotZone Zone { get; } = bot.SpawnBotZone;
    public Vector3 HidePoint { get; } = hidePoint;
    public float LastTeleport { get; private set; } = float.NegativeInfinity;
    public bool IsWithBoss { get; private set; }

    public bool IsReady
    {
        get { return Bot != null && !Bot.IsDead && Bot.BotState == EBotState.Active; }
    }

    public bool IsActive
    {
        get { return IsWithBoss && IsReady; }
    }

    public void Join()
    {
        IsWithBoss = true;
        OnJoined();
    }

    public void Update()
    {
        if (IsActive)
        {
            ManualUpdate();
        }
    }

    public abstract void SetBrain(BaseBrain brain);

    public virtual void OnGetHit() { }

    public bool TeleportToHide()
    {
        return TryTeleport(HidePoint);
    }

    public bool TeleportToFight(Vector3 position)
    {
        return TryTeleport(position);
    }

    public void PlayDissolve()
    {
        HitReactionsRaid.Current?.Force(Bot.GetPlayer, EBodyHitReactionId.Dissolve, EBodyPartColliderType.RibcageUp, true);
    }

    protected abstract void OnJoined();

    protected abstract void ManualUpdate();

    private bool TryTeleport(Vector3 position)
    {
        if (!Bot.Mover.Teleport(position, true))
        {
            return false;
        }

        LastTeleport = Time.time;
        return true;
    }
}
