using System.Text.Json;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Values;

internal static class JsonValues
{
    extension(JsonElement value)
    {
        public Vector2 ToVector()
        {
            return new Vector2(value[0].GetSingle(), value[1].GetSingle());
        }

        public RectOffset ToPadding()
        {
            return new RectOffset(value[0].GetInt32(), value[1].GetInt32(), value[2].GetInt32(), value[3].GetInt32());
        }

        public Color ToColor()
        {
            return new Color(value[0].GetSingle(), value[1].GetSingle(), value[2].GetSingle(), value[3].GetSingle());
        }
    }
}
