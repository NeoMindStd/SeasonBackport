using System;
using SPTushonka.SeasonBackport.Screens.Stash;

namespace EFT.UI;

/// <summary>
///     Handbook category strip of the trader assortment
/// </summary>
public class TraderHandbookFilterPanel(IntPtr pointer) : HandbookFilterPanel(pointer)
{
    public override void Awake()
    {
        this.IgnoreCategories("5b5f78b786f77447ed5636af", "6a35427afc3f27b15905a876");
        base.Awake();
    }
}
