namespace HelloMaui.Services;

using Com.UXCam;
#if ANDROID
using Org.Json;
using Android.Runtime;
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

	/// <summary>
	/// Reports a handled exception to UXCam for analytics.
	/// </summary>
	public static void ReportException(Exception exception, IDictionary<string, object?>? properties = null)
	{
#if ANDROID
		try
		{
			// The method exists in Java SDK but isn't exposed in C# binding
			// Call it via Java reflection
			var uxcamClass = Java.Lang.Class.ForName("com.uxcam.UXCam");
			var throwable = new Java.Lang.Throwable(exception.Message, new Java.Lang.Throwable(exception.StackTrace ?? ""));

			// Use varargs Invoke which accepts params object[]
			if (properties is null)
			{
				var method = uxcamClass.GetMethod("reportExceptionEvent", Java.Lang.Class.FromType(typeof(Java.Lang.Throwable)));
				method?.Invoke(null, throwable.JavaCast<Java.Lang.Object>());
			}
			else
			{
				var map = new Java.Util.HashMap();
				foreach (var kv in properties)
					map.Put(kv.Key, kv.Value?.ToString() ?? string.Empty);
				var method = uxcamClass.GetMethod("reportExceptionEvent",
					Java.Lang.Class.FromType(typeof(Java.Lang.Throwable)),
					Java.Lang.Class.FromType(typeof(Java.Util.Map)));
				method?.Invoke(null, throwable.JavaCast<Java.Lang.Object>(), map.JavaCast<Java.Lang.Object>());
			}
		}
		catch (Java.Lang.Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"UXCam ReportException failed: {ex.Message}");
		}
#elif IOS
		var nsException = new Foundation.NSException(
			exception.GetType().Name,
			exception.Message,
			new Foundation.NSDictionary("StackTrace", exception.StackTrace ?? ""));
		if (properties is null)
		{
			UXCam.ReportExceptionEvent(nsException, null);
		}
		else
		{
			var dict = new Foundation.NSMutableDictionary();
			foreach (var kv in properties)
				dict.Add(new Foundation.NSString(kv.Key), new Foundation.NSString(kv.Value?.ToString() ?? string.Empty));
			UXCam.ReportExceptionEvent(nsException, dict);
		}
#endif
	}
}
