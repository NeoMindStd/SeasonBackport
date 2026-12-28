using EFT;
using EFT.SeasonBP;
using DocumentLimits = Il2CppSystem.Collections.Generic.Dictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;
using DocumentLimitsView = Il2CppSystem.Collections.Generic.IReadOnlyDictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class ProfilePasses
{
    public static BattlePass GetFirst(this BattlePassController controller)
    {
        return controller._battlePasses.Count > 0 ? controller._battlePasses[0] : null;
    }

    public static void SelectBattlePass(this Profile profile, BattlePassActivateResponse response)
    {
        if (response == null)
        {
            profile.BattlePassDocumentLimits = new DocumentLimits().Cast<DocumentLimitsView>();
            profile.BattlePass.DisposeBattlePasses();
            return;
        }

        profile.BattlePassDocumentLimits = response.DocumentLimits.Cast<DocumentLimitsView>();
        var progress = new BattlePassProgressData(response.BattlePass.Id);
        foreach (var reward in response.ObtainedRewardIds)
        {
            progress.ObtainedRewards.Add(reward);
        }

        var limit = response.DocumentLimits.ContainsKey(response.BattlePass.Id)
            ? response.DocumentLimits[response.BattlePass.Id]
            : new Profile.BattlePassDocumentLimitData();
        profile.BattlePass.Select(response.BattlePass, progress, limit);
    }

    private static void Select(
        this BattlePassController controller,
        BattlePassData data,
        BattlePassProgressData progress,
        Profile.BattlePassDocumentLimitData limit
    )
    {
        controller.DisposeBattlePasses();
        controller._battlePasses.Add(new BattlePass(data, progress, limit));
    }

    private static void DisposeBattlePasses(this BattlePassController controller)
    {
        foreach (var pass in controller._battlePasses)
        {
            pass.Dispose();
        }

        controller._battlePasses.Clear();
    }
}
