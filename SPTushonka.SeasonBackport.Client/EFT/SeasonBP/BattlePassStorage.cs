using System;
using System.Collections.Generic;
using SPTushonka.SeasonBackport.Screens.Passes;

namespace EFT.SeasonBP;

internal sealed class BattlePassStorage(PassSession session)
{
    private readonly Dictionary<string, BattlePassInfo> _battlePassesById = [];
    private readonly List<BattlePassInfo> _battlePasses = [];

    public event Action OnChanged;

    public IReadOnlyList<BattlePassInfo> BattlePasses
    {
        get { return _battlePasses; }
    }

    public string SelectedId { get; private set; }

    public void Init()
    {
        RefreshList();
        ApplySelected(session.Get(SelectedId));
    }

    public bool TryGet(string id, out BattlePassInfo info)
    {
        info = null;
        return id != null && _battlePassesById.TryGetValue(id, out info);
    }

    public void RefreshList()
    {
        ApplyList(session.GetList());
    }

    public bool Select(string id)
    {
        var response = session.Activate(id);
        if (response == null)
        {
            RefreshList();
            return false;
        }

        ApplySelected(response);
        SelectedId = id;
        OnChanged?.Invoke();
        return true;
    }

    private void ApplySelected(BattlePassActivateResponse response)
    {
        session.Profile.SelectBattlePass(response);
        session.ProfileOfPet?.SelectBattlePass(response);
    }

    private void ApplyList(BattlePassListResponse response)
    {
        _battlePasses.Clear();
        foreach (var data in response.BattlePasses)
        {
            if (_battlePassesById.TryGetValue(data.Id, out var info))
            {
                info.Update(data);
            }
            else
            {
                info = new BattlePassInfo(data);
                _battlePassesById.Add(data.Id, info);
            }

            _battlePasses.Add(info);
        }

        SelectedId = response.SelectedBattlePassId;
        OnChanged?.Invoke();
    }
}
