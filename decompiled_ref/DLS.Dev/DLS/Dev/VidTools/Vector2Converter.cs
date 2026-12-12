using System;
using Newtonsoft.Json;
using UnityEngine;

namespace DLS.Dev.VidTools;

internal class Vector2Converter : JsonConverter<Vector2>
{
	public override void WriteJson(JsonWriter writer, Vector2 value, JsonSerializer serializer)
	{
	}

	public override Vector2 ReadJson(JsonReader reader, Type objectType, Vector2 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
