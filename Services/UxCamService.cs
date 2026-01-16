namespace HelloMaui.Services;

using Com.UXCam;
#if ANDROID
using Org.Json;
#endif
#if IOS
using Foundation;
#endif

public static class UxCamService
{
	public static void TagScreen(string name) => UXCam.TagScreenName(name);

	public static void LogEvent(string name, IDictionary<string, object?>? properties = null)
	{
		if (properties is null)
		{
			UXCam.LogEvent(name);
		}
		else
		{
#if ANDROID
			var json = new JSONObject();
			foreach (var kv in properties)
				json.Put(kv.Key, kv.Value?.ToString() ?? string.Empty);
			UXCam.LogEvent(name, json);
#elif IOS
			var dict = new NSMutableDictionary();
			foreach (var kv in properties)
				dict.Add(new NSString(kv.Key), new NSString(kv.Value?.ToString() ?? string.Empty));
			UXCam.LogEvent(name, dict);
#endif
		}
	}

	public static void IdentifyUser(string userId, IDictionary<string, object?>? properties = null)
	{
		UXCam.SetUserIdentity(userId);
		if (properties != null)
		{
			foreach (var kv in properties)
				UXCam.SetUserProperty(kv.Key, kv.Value?.ToString() ?? string.Empty);
		}
	}

	public static void BeginSensitiveMode()
	{
		try { UXCam.OccludeSensitiveScreen(true); } catch { }
	}

	public static void EndSensitiveMode()
	{
		try { UXCam.OccludeSensitiveScreen(false); } catch { }
	}
}
