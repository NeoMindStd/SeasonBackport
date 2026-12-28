using System;
using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;

namespace SPTushonka.SeasonBackport.Json;

internal static class EnumNames
{
    public static void Inject<T>(Dictionary<T, string> names)
        where T : struct, Enum
    {
        Dictionary<string, object> values = [];
        foreach (var (value, name) in names)
        {
            values[name] = Convert.ToInt32(value);
        }

        EnumInjector.InjectEnumValues<T>(values);
    }

    // The game fills these tables before the plugins load
    public static void Refresh<T>(Dictionary<T, string> names)
        where T : struct, Enum
    {
        EnumHelper<T>._nameValueMap = null;
        EnumHelper<T>._valueNameMap = null;
        EnumHelper<T>._serializationNames = null;
        EnumHelper<T>._localizationKeys = null;
        EnumHelper<T>.ByteLength = 0;
        EnumHelper<T>._minValue = 0;
        Il2CppType.From(typeof(EnumHelper<T>)).TypeInitializer.Invoke(null, null);

        foreach (var converter in EftJsonConverters.Converters)
        {
            var values = converter.TryCast<EnumConverter<T>>();
            if (values == null)
            {
                continue;
            }

            foreach (var (value, name) in names)
            {
                values._table[values._caseSensitive ? name : name.ToLowerInvariant()] = value;
                values._table[Convert.ToInt32(value).ToString()] = value;
                values._backwardsTable[value] = name;
            }
        }
    }
}
