using System;
using System.Threading;

namespace EFT.InventoryLogic;

internal sealed class MagazineProcessOwner
{
    public CancellationToken Token { get; init; }

    public Action<float> RoundTimeChanged { get; init; }

    public Action<bool> RoundStarted { get; set; }
}
