using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace DLS.Description;

public static class Serializer
{
	private class Vector2Converter : JsonConverter<Vector2>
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

	private class ColorConverter : JsonConverter<Color>
	{
		public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
		{
		}

		public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public class DateTimeConverter : JsonConverter<DateTime>
	{
		public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
		{
		}

		public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return default;
		}
	}

	private class CustomJsonTextWriter : JsonTextWriter
	{
		private int arrayDepth;

		public CustomJsonTextWriter(TextWriter textWriter)
			: base(null)
		{
		}

		public override void WriteStartArray()
		{
		}

		public override void WriteEndArray()
		{
		}

		protected override void WriteIndent()
		{
		}

		protected override void WriteIndentSpace()
		{
		}
	}

	public static string SerializeAppSettings(AppSettings settings)
	{
		return null;
	}

	public static string SerializeChipDescription(ChipDescription description)
	{
		return null;
	}

	public static string SerializeProjectDescription(ProjectDescription description)
	{
		return null;
	}

	public static AppSettings DeserializeAppSettings(string settingsString)
	{
		return default;
	}

	public static ChipDescription DeserializeChipDescription(string serializedDescription)
	{
		return null;
	}

	public static ProjectDescription DeserializeProjectDescription(string serializedDescription)
	{
		return default;
	}

	private static JsonSerializerSettings CreateSerializationSettings()
	{
		return null;
	}

	private static string Serialize(object obj)
	{
		return null;
	}

	private static T Deserialize<T>(string s)
	{
		return default;
	}
}
