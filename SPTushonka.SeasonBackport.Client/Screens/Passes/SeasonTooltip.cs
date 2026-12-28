using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class SeasonTooltip
{
    private static readonly Color32 BackColor = new(15, 17, 19, 255);

    private static SimpleTooltip_SeasonBattlePass _tooltip;

    public static SimpleTooltip_SeasonBattlePass Get()
    {
        if (_tooltip == null)
        {
            _tooltip = Create(ItemUiContext.Instance._simpleTooltip);
        }

        return _tooltip;
    }

    public static void Close()
    {
        if (_tooltip != null && _tooltip.isActiveAndEnabled)
        {
            _tooltip.Close();
        }
    }

    private static SimpleTooltip_SeasonBattlePass Create(SimpleTooltip original)
    {
        var copy = Object.Instantiate(original, original.transform.parent, false);
        var root = copy.gameObject;
        root.name = nameof(SimpleTooltip_SeasonBattlePass);
        root.SetActive(false);
        root.transform.Find("Background").GetComponent<Image>().color = BackColor;

        var tooltip = root.AddComponent<SimpleTooltip_SeasonBattlePass>();
        tooltip._mainTransform = copy._mainTransform;
        tooltip._boundsTransform = copy._boundsTransform;
        tooltip._label = copy._label;
        Object.DestroyImmediate(copy);
        return tooltip;
    }
}
