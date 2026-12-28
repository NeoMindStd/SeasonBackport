using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Prefabs;

/// <summary>
///     Holds the references of a bundled prefab that the classes of this client have no field for
/// </summary>
public class PrefabLinks(IntPtr pointer) : MonoBehaviour(pointer)
{
    public Il2CppReferenceField<Il2CppStringArray> Keys;
    public Il2CppReferenceField<Il2CppReferenceArray<UnityEngine.Object>> Targets;

    /// <summary>
    ///     Finds the object a prefab field pointed at
    /// </summary>
    /// <param name="key">Path below the prefab root, class and field, such as <c>Path/To/Child|ClassName._field</c></param>
    /// <typeparam name="T">Type of the object</typeparam>
    /// <returns>The object, or null when the key is unknown or the object has another type</returns>
    public T Find<T>(string key)
        where T : UnityEngine.Object
    {
        var keys = Keys.Value;
        for (var i = 0; i < keys.Length; i++)
        {
            if (keys[i] == key)
            {
                return Targets.Value[i]?.TryCast<T>();
            }
        }

        return null;
    }

    /// <summary>
    ///     Finds the object a field of a component inside a bundled prefab pointed at
    /// </summary>
    /// <param name="owner">Component inside the prefab</param>
    /// <param name="field">Name of the field</param>
    /// <typeparam name="T">Type of the object</typeparam>
    /// <returns>The object, or null when the component is not part of a bundled prefab or the field is unknown</returns>
    public static T Find<T>(Component owner, string field)
        where T : UnityEngine.Object
    {
        var links = owner.GetComponentInParent<PrefabLinks>(true);
        if (links == null)
        {
            return null;
        }

        var path = string.Empty;
        for (var current = owner.transform; current != links.transform; current = current.parent)
        {
            path = path.Length == 0 ? current.name : $"{current.name}/{path}";
        }

        return links.Find<T>($"{path}|{owner.GetIl2CppType().Name}.{field}");
    }
}
