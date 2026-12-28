using System.Collections.Generic;
using EFT.Quests;
using SPTushonka.SeasonBackport.Gps;

namespace EFT;

public sealed class QuestGpsPointProvider(PlayerGpsController controller) : PlayerGpsPointProvider(controller)
{
    public override EGpsPointCategory Category => EGpsPointCategory.Quest;

    public override List<IGpsPointData> GetPoints()
    {
        List<IGpsPointData> points = [];
        var quests = Controller.Player.QuestController?.Quests;
        if (quests == null)
        {
            return points;
        }

        foreach (var quest in quests)
        {
            if (!IsEligible(quest))
            {
                continue;
            }

            foreach (var info in GpsData.GetQuestPoints(quest))
            {
                if (info.LocationId == Controller.LocationId)
                {
                    points.Add(new GpsQuestPointData(Controller.Player, info, Controller.SelectPoint));
                }
            }
        }

        return points;
    }

    private static bool IsEligible(Quest quest)
    {
        return quest.IsVisible
            && quest.QuestStatus is EQuestStatus.Started or EQuestStatus.AvailableForFinish or EQuestStatus.MarkedAsFailed;
    }
}
