using EFT;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.PassPages;

internal static class PassShop
{
    private const string Field = "BatlePassesURLParts";

    public static string PassId { get; set; }

    public static void Init()
    {
        ExtraFields.Watch<ExtensionsSettings>(Field);
    }

    public static string GetBattlePassUrl(ExtensionsSettings settings)
    {
        foreach (var part in ExtraFields.Read<BattlePassUrlPart[]>(settings, Field) ?? [])
        {
            if (part.BattlePassId == PassId && !string.IsNullOrEmpty(part.UrlPart))
            {
                return part.UrlPart;
            }
        }

        return settings.BattlePassUrl;
    }
}
