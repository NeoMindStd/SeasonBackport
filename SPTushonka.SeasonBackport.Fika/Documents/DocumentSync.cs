using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using SPTushonka.SeasonBackport.Screens.Passes;
using static Fika.Core.Networking.Packets.World.RequestSubPackets;

namespace SPTushonka.SeasonBackport.Fika.Documents;

/// <summary>
///     Lets the host roll the documents of a player from the pass that he has chosen
/// </summary>
internal static class DocumentSync
{
    // The choice of a client can arrive before his player exists
    private static readonly Dictionary<int, DocumentChoicePacket> Waiting = [];

    // Filled on the host only, by profile id
    private static readonly Dictionary<string, List<string>> ClientTemplateIds = [];

    /// <summary>
    ///     Documents of the pass that the player on the host has chosen, null without a choice
    /// </summary>
    public static List<string> HostTemplateIds { get; private set; }

    public static void Enable()
    {
        RaidDocuments.PassSelected += OnPassSelected;
        FikaPlayer.OnPlayerSpawned += OnPlayerSpawned;
    }

    public static void Reset()
    {
        HostTemplateIds = null;
        ClientTemplateIds.Clear();
        Waiting.Clear();
        DocumentRoll.Reset();
    }

    public static bool IsInChosenPass(string profileId, Item document)
    {
        return !ClientTemplateIds.TryGetValue(profileId, out var templateIds) || templateIds.Contains(document.TemplateId.ToString());
    }

    public static void Receive(DocumentChoicePacket packet)
    {
        Waiting[packet.NetId] = packet;
        var player = PacketHandlers.FindPlayer(packet.NetId);
        if (player != null)
        {
            OnPlayerSpawned(player);
        }
    }

    private static void OnPassSelected(Player player, BattlePass pass)
    {
        if (FikaGlobals.NetworkManager == null || player is not FikaPlayer fikaPlayer)
        {
            return;
        }

        var templateIds = RaidDocuments.GetTemplateIds(pass);
        if (FikaBackendUtils.IsServer)
        {
            HostTemplateIds = templateIds;
            return;
        }

        var packet = new DocumentChoicePacket
        {
            NetId = fikaPlayer.NetId,
            PassId = pass.Id.ToString(),
            TemplateIds = templateIds,
            Remaining = player.Profile.GetBattlePassDocumentLimitRemainingForRaid(),
        };
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }

    private static void OnPlayerSpawned(FikaPlayer player)
    {
        if (!Waiting.Remove(player.NetId, out var choice))
        {
            return;
        }

        ClientTemplateIds[player.ProfileId] = choice.TemplateIds;
        RaidDocuments.KeepLimit(player.Profile, new MongoID(choice.PassId));

        // Fika answers a client with the documents that are stored here
        var stored = Singleton<FikaServer>.Instance.BattlePassDocuments;
        if (!stored.ContainsKey(player.NetId))
        {
            stored.Add(player.NetId, Spawn(player, choice));
        }
    }

    private static BattlePassDocumentsRequest Spawn(FikaPlayer player, DocumentChoicePacket choice)
    {
        var documents = new BattlePassDocumentsRequest
        {
            NetId = player.NetId,
            Indices = [],
            Items = [],
        };

        var world = Singleton<GameWorld>.Instance;
        var count = Math.Min(choice.Remaining, player.Profile.GetBattlePassDocumentLimitRemainingForRaid());
        foreach (var index in DocumentRoll.Select(world, choice.TemplateIds, count))
        {
            var lootItem = world._battlePassDocumentLootItems[index];
            var item = lootItem.Item.CloneItem(null);
            world.SpawnBattlePassDocument(lootItem, item, player.ProfileId);
            documents.Indices.Add(index);
            documents.Items.Add(item);
        }

        return documents;
    }
}
