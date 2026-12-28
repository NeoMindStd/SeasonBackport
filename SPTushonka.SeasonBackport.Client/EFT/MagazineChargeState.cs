namespace EFT;

/// <summary>
///     What the hands of a player show while he loads or unloads magazines
/// </summary>
/// <param name="MagazineId">Item id of the magazine in the hands</param>
/// <param name="IsUnload">True while the magazine is emptied</param>
/// <param name="Active">True while rounds are moving</param>
/// <param name="Break">True when the loading was stopped early</param>
/// <param name="RoundTime">Seconds for one round</param>
public readonly record struct MagazineChargeState(string MagazineId, bool IsUnload, bool Active, bool Break, float RoundTime);
