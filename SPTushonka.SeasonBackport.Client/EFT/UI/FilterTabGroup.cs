using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.GameClasses;

namespace EFT.UI;

/// <summary>
///     Tab group whose first tab is chosen again by a second click on the chosen tab
/// </summary>
[GameClass]
public sealed partial class FilterTabGroup : TabGroup
{
    public partial FilterTabGroup(Il2CppReferenceArray<Tab> tabs, Tab initialTab, bool setAsLastSibling);

    /// <summary>
    ///     Handle a click on a tab that is shown as chosen
    /// </summary>
    /// <param name="tab">Chosen tab or a parent of it</param>
    public void SelectedTabClickHandler(Tab tab)
    {
        if (tab == _selectedTab)
        {
            tab = _initialTab;
        }

        if (tab != _selectedTab)
        {
            SelectionChangedHandler(tab, true);
        }
    }
}
