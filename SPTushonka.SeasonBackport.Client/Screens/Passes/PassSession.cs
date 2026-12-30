using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.SeasonBP;
using SPTushonka.Common.Http;
using SPTushonka.SeasonBackport.Json;
using DocumentLimits = Il2CppSystem.Collections.Generic.Dictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;
using PageCollection = Il2CppSystem.Collections.Generic.IReadOnlyCollection<EFT.SeasonBP.BattlePassPageData>;
using PassCollection = Il2CppSystem.Collections.Generic.IReadOnlyCollection<EFT.SeasonBP.BattlePassData>;
using RewardCollection = Il2CppSystem.Collections.Generic.IReadOnlyCollection<EFT.SeasonBP.BattlePassRewardData>;

namespace SPTushonka.SeasonBackport.Screens.Passes;

// The server only has a route for the selected pass
internal sealed class PassSession
{
    private const string SelectedKey = "SeasonBackport/SelectedBattlePass";
    private const string StatusField = "status";

    private readonly DocumentLimits _limits;
    private readonly List<BattlePassData> _passes = [];
    private readonly Dictionary<string, BattlePassProgressData> _progress = [];

    public PassSession(Profile profile, Profile profileOfPet)
    {
        Profile = profile;
        ProfileOfPet = profileOfPet;
        _limits = profile.BattlePassDocumentLimits?.TryCast<DocumentLimits>();

        var passes = Singleton<GlobalConfiguration>.Instance.BattlePassSettings.BattlePasses;
        var count = passes.Cast<PassCollection>().Count;
        for (var i = 0; i < count; i++)
        {
            _passes.Add(passes[i]);
        }
    }

    public Profile Profile { get; }

    public Profile ProfileOfPet { get; }

    public static void WatchFields()
    {
        ExtraFields.Watch<BattlePassData>(StatusField);
    }

    public BattlePassListResponse GetList()
    {
        UpdateProgress();
        var cards = new BattlePassCardData[_passes.Count];
        for (var i = 0; i < cards.Length; i++)
        {
            var pass = _passes[i];
            cards[i] = new BattlePassCardData
            {
                Id = pass.Id.ToString(),
                Status = GetStatus(pass),
                Completed = CountObtained(pass),
                Total = CountRewards(pass),
            };
        }

        return new BattlePassListResponse { SelectedBattlePassId = FindSelected(), BattlePasses = cards };
    }

    public BattlePassActivateResponse Get(string id)
    {
        UpdateProgress();
        var pass = Find(id);
        if (pass == null)
        {
            return null;
        }

        var limits = new DocumentLimits();
        if (_limits != null && _limits.ContainsKey(pass.Id))
        {
            limits.Add(pass.Id, _limits[pass.Id]);
        }

        return new BattlePassActivateResponse
        {
            Id = id,
            Status = GetStatus(pass),
            Completed = CountObtained(pass),
            Total = CountRewards(pass),
            BattlePass = pass,
            ObtainedRewardIds = GetObtained(id),
            DocumentLimits = limits,
        };
    }

    public BattlePassActivateResponse Activate(string id)
    {
        var response = Get(id);
        if (response != null)
        {
            PrefsUtils.SetStringForProfile(SelectedKey, id);
            SendSelected(id);
        }

        return response;
    }

    public static void SendSelected(string id)
    {
        _ = RequestHandler.PostJsonAsync($"/client/battle-pass/{id}/activate", "{}");
    }

    private void UpdateProgress()
    {
        foreach (var progress in Profile.BattlePass.ToDescriptor())
        {
            _progress[progress.BattlePassId.ToString()] = progress;
        }
    }

    private string FindSelected()
    {
        var saved = PrefsUtils.GetStringForProfile(SelectedKey, string.Empty);
        if (Find(saved) != null)
        {
            return saved;
        }

        foreach (var pass in _passes)
        {
            if (GetStatus(pass) == EBattlePassStatus.Active)
            {
                return pass.Id.ToString();
            }
        }

        return null;
    }

    private BattlePassData Find(string id)
    {
        foreach (var pass in _passes)
        {
            if (pass.Id.ToString() == id)
            {
                return pass;
            }
        }

        return null;
    }

    private MongoID[] GetObtained(string id)
    {
        return _progress.TryGetValue(id, out var progress) ? progress.ObtainedRewards.ToArray() : [];
    }

    private int CountObtained(BattlePassData pass)
    {
        if (!_progress.TryGetValue(pass.Id.ToString(), out var progress))
        {
            return 0;
        }

        var count = 0;
        var pages = pass.Pages.Cast<PageCollection>().Count;
        for (var i = 0; i < pages; i++)
        {
            var rewards = pass.Pages[i].Rewards;
            var rewardCount = rewards.Cast<RewardCollection>().Count;
            for (var j = 0; j < rewardCount; j++)
            {
                if (progress.ObtainedRewards.Contains(rewards[j].Id))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int CountRewards(BattlePassData pass)
    {
        var count = 0;
        var pages = pass.Pages.Cast<PageCollection>().Count;
        for (var i = 0; i < pages; i++)
        {
            count += pass.Pages[i].Rewards.Cast<RewardCollection>().Count;
        }

        return count;
    }

    private static EBattlePassStatus GetStatus(BattlePassData pass)
    {
        return ExtraFields.Read<string>(pass, StatusField) switch
        {
            "active" => EBattlePassStatus.Active,
            "archived" => EBattlePassStatus.Archived,
            _ => EBattlePassStatus.Unknown,
        };
    }
}
