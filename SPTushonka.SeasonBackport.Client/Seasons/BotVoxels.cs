using System.IO;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class BotVoxels
{
    private const float Width = 10f;
    private const float Height = 5f;

    public static void Replace(AIVoxelesData data, byte[] file)
    {
        using var reader = new BinaryReader(new MemoryStream(file));
        var min = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        data.MaxX = reader.ReadInt32();
        data.MaxY = reader.ReadInt32();
        data.MaxZ = reader.ReadInt32();
        data.MinVoxelesValues = min;
        data.MaxVoxelesValues = new Vector3(data.MaxX, data.MaxY, data.MaxZ);
        var voxels = data.VoxelsList;
        Resize(voxels, min, data.MaxX, data.MaxY, data.MaxZ);
        for (var i = reader.ReadInt32(); i > 0; i--)
        {
            var voxel = voxels[reader.ReadInt32()];
            voxel._closetsPointId = reader.ReadInt32();
            voxel.HaveNavMesh = reader.ReadBoolean();
            Fill(voxel.PointsIds, reader);
            Fill(voxel.EntrancesIds, reader);
            Fill(voxel.DoorLinksIds, reader);
            Fill(voxel.LootPointsIds, reader);
            Fill(voxel.ExfiltrationPointsIds, reader);
        }
    }

    private static void Resize(List<NavGraphVoxelSimple> voxels, Vector3 min, int sizeX, int sizeY, int sizeZ)
    {
        var id = 0;
        for (var x = 0; x < sizeX; x++)
        {
            for (var z = 0; z < sizeZ; z++)
            {
                for (var y = 0; y < sizeY; y++, id++)
                {
                    var position = min + new Vector3(x * Width, y * Height, z * Width);
                    if (id == voxels.Count)
                    {
                        voxels.Add(new NavGraphVoxelSimple(position, x, y, z, id));
                        continue;
                    }

                    var voxel = voxels[id];
                    if (voxel.HaveNavMesh || voxel._closetsPointId != 0 || voxel.PointsIds.Count > 0 || voxel.DoorLinksIds.Count > 0)
                    {
                        voxels[id] = new NavGraphVoxelSimple(position, x, y, z, id);
                        continue;
                    }

                    voxel.Position = position;
                    voxel.IndexX = (ushort)x;
                    voxel.IndexY = (ushort)y;
                    voxel.IndexZ = (ushort)z;
                    voxel.Id = (ushort)id;
                }
            }
        }

        voxels.RemoveRange(id, voxels.Count - id);
    }

    private static void Fill(List<int> ids, BinaryReader reader)
    {
        for (var i = reader.ReadInt32(); i > 0; i--)
        {
            ids.Add(reader.ReadInt32());
        }
    }
}
