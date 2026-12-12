using Newtonsoft.Json.Linq;

namespace DLS.Description;

public static class UnsavedChangeDetector
{
	public static bool IsEquivalentJson(string jsonA, string jsonB)
	{
		return false;
	}

	private static bool IsEquivalentToken(JToken tokenA, JToken tokenB)
	{
		return false;
	}

	private static bool IsEquivalentArray(JArray arrayA, JArray arrayB)
	{
		return false;
	}

	private static bool IsEquivalentObject(JObject objA, JObject objB)
	{
		return false;
	}
}
