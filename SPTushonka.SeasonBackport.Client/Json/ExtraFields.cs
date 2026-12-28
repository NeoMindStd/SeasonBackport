using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace SPTushonka.SeasonBackport.Json;

/// <summary>
///     Fields of the server's answers that the game's own classes lack
/// </summary>
public static class ExtraFields
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
    private static readonly List<WatchedType> WatchedTypes = [];
    private static readonly Dictionary<IntPtr, ExtraFieldSet> Sets = [];

    internal static void Enable()
    {
        new ObjectContractPatch().Enable();
    }

    /// <summary>
    ///     Keep fields of a class, call this before the game reads its first answer
    /// </summary>
    /// <param name="names">Names of the fields in the JSON</param>
    /// <typeparam name="T">Class of the game, classes that derive from it are included</typeparam>
    public static void Watch<T>(params string[] names)
        where T : Il2CppObjectBase
    {
        WatchedTypes.Add(new WatchedType(Il2CppType.Of<T>(), [.. names]));
    }

    /// <summary>
    ///     Read a field that the server sent for an object
    /// </summary>
    /// <param name="owner">Object that the game read from the answer</param>
    /// <param name="name">Name of the field in the JSON</param>
    /// <typeparam name="T">Type to read the field as</typeparam>
    /// <returns>Value of the field, or the default value when the server did not send it</returns>
    public static T Read<T>(Il2CppObjectBase owner, string name)
    {
        string json;
        lock (Sets)
        {
            if (!Sets.TryGetValue(owner.Pointer, out var set) || !set.IsFor(owner) || !set.Fields.TryGetValue(name, out json))
            {
                return default;
            }
        }

        return JsonSerializer.Deserialize<T>(json, Options);
    }

    internal static void Watch(Il2CppSystem.Type type, JsonObjectContract contract)
    {
        HashSet<string> names = [];
        foreach (var watched in WatchedTypes)
        {
            if (watched.Type.IsAssignableFrom(type))
            {
                names.UnionWith(watched.Names);
            }
        }

        if (names.Count == 0)
        {
            return;
        }

        contract.ExtensionDataValueType = Il2CppType.Of<JToken>();
        contract.ExtensionDataSetter =
            (Action<Il2CppSystem.Object, string, Il2CppSystem.Object>)(
                (owner, name, value) =>
                {
                    if (names.Contains(name))
                    {
                        Keep(owner, name, JsonConvert.SerializeObject(value));
                    }
                }
            );
    }

    private static void Keep(Il2CppSystem.Object owner, string name, string json)
    {
        lock (Sets)
        {
            if (!Sets.TryGetValue(owner.Pointer, out var set) || !set.IsFor(owner))
            {
                set?.Release();
                set = new ExtraFieldSet(owner);
                Sets[owner.Pointer] = set;
            }

            set.Fields[name] = json;
        }
    }

    private sealed record WatchedType(Il2CppSystem.Type Type, HashSet<string> Names);

    private sealed class ExtraFieldSet(Il2CppObjectBase owner)
    {
        private readonly IntPtr _owner = IL2CPP.il2cpp_gchandle_new_weakref(owner.Pointer, false);

        public Dictionary<string, string> Fields { get; } = [];

        // The game can put another object at the same address once the owner is gone
        public bool IsFor(Il2CppObjectBase other)
        {
            return IL2CPP.il2cpp_gchandle_get_target(_owner) == other.Pointer;
        }

        public void Release()
        {
            IL2CPP.il2cpp_gchandle_free(_owner);
        }
    }
}
