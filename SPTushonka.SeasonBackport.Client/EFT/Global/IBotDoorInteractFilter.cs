using EFT;
using EFT.Interactive;

internal interface IBotDoorInteractFilter
{
    bool CanInteractWithDoor(BotOwner bot, Door door, NavMeshDoorLink link, EInteractionType interactionType);
}
