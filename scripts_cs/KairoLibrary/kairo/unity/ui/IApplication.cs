using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using java.lang;
using kairo.unity.form;
using kairo.unity.util;

namespace kairo.unity.ui;

public abstract class IApplication : MonoBehaviour
{
	public delegate object UIMethod();

	private class MethodTask
	{
		public UIMethod method1;

		public ThreadStart method2;

		public Exception error;

		public bool finished;

		public object result;

		public MethodTask(UIMethod method)
		{
		}

		public MethodTask(ThreadStart method)
		{
		}
	}

	public delegate bool WaitMethod();

	public enum Seb
	{
		ButtonLanguage = 0,
		ConnectingBg = 1,
		ConnectingAnim = 2,
		Balloon = 3,
		ButtonCancel = 4
	}

	private static IApplication instance_;

	protected static string platform_;

	protected bool termination_;

	protected bool visible_;

	private DisplayMetrics metrics_;

	private ScreenOrientation defaultOrientation_;

	private bool isFocus_;

	private bool isPause_;

	internal Handler handler_;

	private List<MethodTask> uiMethodTasks_;

	private List<MethodTask> updateMethodTasks_;

	private JThread uiThread_;

	private int totalFrames_;

	private static Assembly entryAssembly_;

	private const int COMMON_FRAME_MAX = 3;

	private static int commonFrames_;

	public static bool commonFramesUpdate_;

	private int viewportWidth_;

	private int viewportHeight_;

	private object lockUITask_;

	private string lastPermitPermissionName_;

	private string lastNotPermitPermissionName_;

	private bool permissionReboot_;

	private string advertisingId_;

	private bool updateAdvertisingId_;

	[CompilerGenerated]
	private EventHandler m_Updated;

	private string dataPath_;

	private bool rendering_;

	private bool update_;

	private float fixedScaleRatio_;

	private long renderBeginTime_;

	private long renderTime_;

	private long updateTime_;

	private long lastUpdateDisplayMetrics_;

	private bool created_;

	private float resolutionScaleRatio_;

	private bool changeResolution_;

	private int changeResolutionWidth_;

	private int changeResolutionHeight_;

	private float changeResolutionScaleRatio_;

	private int resolutionChangedWait_;

	private float resolutionScaleMax_;

	private int delayQuitFrames_;

	private bool isWaiting_;

	private long measureCPUTime_;

	private int lastScreenHeight_;

	internal bool openBrowsing_;

	private string[] launchArguments_;

	private JThread ExecuteAsyncConnectThread_;

	private static int isTabletResult_;

	private static int getSystemBarHeightResult_;

	private static int[] GetViewport_result;

	private static bool readyAd_;

	private string ret_;

	public const float TIMEOUT_SEC = 10f;

	internal bool TouchOffset { get; private set; }

	public event EventHandler Updated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	protected void Init(IApplication app)
	{
	}

	public static IApplication GetCurrentApp()
	{
		return null;
	}

	public string GetSourceURL()
	{
		return null;
	}

	protected virtual void OnAwake()
	{
	}

	private void Awake()
	{
	}

	private static void CopyDirectory(string src, string dst)
	{
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnPreRender()
	{
	}

	private void OnGUI()
	{
	}

	private void RemoveDuplicateEvents(EventHandler eventHandler)
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	internal void StartAsyncConnectThread()
	{
	}

	private void ExecuteAsyncConnectMethod()
	{
	}

	private void OnApplicationFocus(bool focusStatus)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private bool TerminateCheck()
	{
		return false;
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnRestart()
	{
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnResume()
	{
	}

	protected virtual void OnSuspend()
	{
	}

	protected abstract void OnUpdate();

	protected abstract void OnDraw();

	protected virtual void OnRender()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public void Terminate()
	{
	}

	public static string GetProperty(string key)
	{
		return null;
	}

	public float GetScaleRatio(bool forceAuto = false)
	{
		return 0f;
	}

	public void SetScaleRatio(float scaleRatio = float.NaN)
	{
	}

	public int GetBattery()
	{
		return 0;
	}

	public bool IsBatteryCharging()
	{
		return false;
	}

	public bool IsTermination()
	{
		return false;
	}

	public bool Visibe()
	{
		return false;
	}

	public bool IsSide()
	{
		return false;
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public int GetWidth2()
	{
		return 0;
	}

	public int GetHeight2()
	{
		return 0;
	}

	public int GetOrientation()
	{
		return 0;
	}

	public void SetOrientation(int orientation)
	{
	}

	public bool IsAutoOrientation()
	{
		return false;
	}

	public void ResetOrientation()
	{
	}

	public static void Sleep(int ms)
	{
	}

	public bool Wait(WaitMethod wait, long interval = 1L, long timeout = 0L)
	{
		return false;
	}

	internal bool IsWaiting()
	{
		return false;
	}

	public bool Focus()
	{
		return false;
	}

	public bool HasWindowFocus()
	{
		return false;
	}

	public virtual FormManagerBase GetFormManager()
	{
		return null;
	}

	public bool GetRotateCheck()
	{
		return false;
	}

	public void SetRotateCheck(bool flag)
	{
	}

	public bool IsTablet()
	{
		return false;
	}

	public int GetSystemBarHeight()
	{
		return 0;
	}

	public string GetPackageName()
	{
		return null;
	}

	public Handler GetHandler()
	{
		return null;
	}

	public bool RunOnUpdate(ThreadStart start)
	{
		return false;
	}

	public void RunOnUiThread(ThreadStart start, bool wait = false)
	{
	}

	public object RunOnUiThread(UIMethod start, bool wait = false)
	{
		return null;
	}

	public bool CheckUiThread()
	{
		return false;
	}

	private int ExecuteUIMethods()
	{
		return 0;
	}

	private int ExecuteUpdateMethods()
	{
		return 0;
	}

	private void Error(Exception e)
	{
	}

	public int GetTotalFrames()
	{
		return 0;
	}

	public string GetDataPath()
	{
		return null;
	}

	public bool IsRendering()
	{
		return false;
	}

	public void SetViewport(int width, int height)
	{
	}

	public int[] GetViewport()
	{
		return null;
	}

	public long GetRenderTime()
	{
		return 0L;
	}

	public long GetUpdateTime()
	{
		return 0L;
	}

	public void SetResolutionScaleRatio(float scaleRatio)
	{
	}

	public float GetResolutionScaleRatio()
	{
		return 0f;
	}

	private void UpdateResolution()
	{
	}

	public float GetHalfResolutionScaleRatio()
	{
		return 0f;
	}

	protected void OnPermit(string permissionName)
	{
	}

	protected void OnNotPermit(string permissionName)
	{
	}

	public void PermissionChangeReboot(bool reboot)
	{
	}

	public string GetLastPermitPermissionName()
	{
		return null;
	}

	public string GetLastNotPermitPermissionName()
	{
		return null;
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public static void SetReadyAd(bool ready)
	{
	}

	public static bool GetReadyAd()
	{
		return false;
	}

	internal void Deactivate()
	{
	}

	public static Assembly GetEntryAssembly()
	{
		return null;
	}

	public IEnumerator DoProcOnSrv(string url, string[] keys)
	{
		return null;
	}

	public static string GetRetOfSrvProc()
	{
		return null;
	}

	private IEnumerator CheckTimeOut(WWW www, float timeout)
	{
		return null;
	}

	public bool IsEndGUI()
	{
		return false;
	}

	public string GetAdvertisingId()
	{
		return null;
	}

	public string[] GetLaunchArguments()
	{
		return null;
	}
}
