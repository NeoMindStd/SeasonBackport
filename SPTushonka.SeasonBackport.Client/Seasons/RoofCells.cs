using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class RoofCells
{
    // The cells name objects by their numbers in this file of Lighthouse
    public const int FileSize = 698_939_699;

    private const int BoundsSize = 40;

    public static Il2CppStructArray<byte> Load(FileInfo file)
    {
        var cells = ReadCells();
        List<int> starts = [];
        for (var start = 0; start < cells.Length; start += BoundsSize + sizeof(int) + BitConverter.ToInt32(cells, start + BoundsSize))
        {
            starts.Add(start);
        }

        var result = new Il2CppStructArray<byte>(FileSize + cells.Length + starts.Count * sizeof(int));
        var data = result.AsSpan();
        using (var stream = file.OpenRead())
        {
            stream.ReadExactly(data[..FileSize]);
        }

        // The file ends with the place of every cell and their number
        var count = BitConverter.ToInt32(data[(FileSize - sizeof(int))..]);
        var places = FileSize - sizeof(int) * (count + 1);
        data[places..(FileSize - sizeof(int))].CopyTo(data[(places + cells.Length)..]);
        cells.CopyTo(data[places..]);
        var end = data[^(sizeof(int) * (starts.Count + 1))..];
        foreach (var start in starts)
        {
            BitConverter.TryWriteBytes(end, places + start);
            end = end[sizeof(int)..];
        }

        BitConverter.TryWriteBytes(end, count + starts.Count);
        return result;
    }

    private static byte[] ReadCells()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Seasons.lighthouse_cells.bin");
        var cells = new byte[stream.Length];
        stream.ReadExactly(cells);
        return cells;
    }
}
