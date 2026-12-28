using System;

namespace SPTushonka.SeasonBackport.MagazineCharge;

/// <summary>
///     Lets the loading by hand use the magazine and the stack that it locked for everything else
/// </summary>
internal sealed class ItemsLockBypass : IDisposable
{
    private static int _depth;

    public ItemsLockBypass()
    {
        _depth++;
    }

    public static bool IsActive => _depth > 0;

    public void Dispose()
    {
        _depth--;
    }
}
