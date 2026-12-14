using System.Collections.Generic;
using UnityEngine;
using java.util;
using kairo.unity.ad;
using kairo.unity.surface;
using kairo.unity.util;

namespace kairo.unity.ui;

public class Canvas
{
	private const int KEYID_0 = 0;

	private const int KEYID_1 = 1;

	private const int KEYID_2 = 2;

	private const int KEYID_3 = 3;

	private const int KEYID_4 = 4;

	private const int KEYID_5 = 5;

	private const int KEYID_6 = 6;

	private const int KEYID_7 = 7;

	private const int KEYID_8 = 8;

	private const int KEYID_9 = 9;

	private const int KEYID_ASTERISK = 10;

	private const int KEYID_POUND = 11;

	private const int KEYID_LEFT = 16;

	private const int KEYID_UP = 17;

	private const int KEYID_RIGHT = 18;

	private const int KEYID_DOWN = 19;

	private const int KEYID_SELECT = 20;

	private const int KEYID_SOFT1 = 21;

	private const int KEYID_SOFT2 = 22;

	private const int KEYID_SOFT3 = 23;

	private const int KEYID_SOFT4 = 24;

	private const int KEYID_USER1 = 25;

	private const int KEYID_USER2 = 26;

	private const int KEYID_USER3 = 27;

	private const int KEYID_USER4 = 28;

	private const int KEYID_USER5 = 29;

	private const int KEYID_USER6 = 30;

	private const int KEYID_B_BACK = 31;

	private static KeyCode[][] VALID_KEYS;

	private static bool[] onValidKeys_;

	private const int AXIS_0_UP = 0;

	private const int AXIS_0_RIGHT = 1;

	private const int AXIS_0_DOWN = 2;

	private const int AXIS_0_LEFT = 3;

	private const int AXIS_SUB_UP = 4;

	private const int AXIS_SUB_RIGHT = 5;

	private const int AXIS_SUB_DOWN = 6;

	private const int AXIS_SUB_LEFT = 7;

	private const int AXIS_MAX = 8;

	private static bool[] onAxisKeys_;

	public const int KEY_LEFT = 65536;

	public const int KEY_RIGHT = 262144;

	public const int KEY_UP = 131072;

	public const int KEY_DOWN = 524288;

	public const int KEY_SELECT = 1048576;

	public const int KEY_0 = 1;

	public const int KEY_1 = 2;

	public const int KEY_2 = 4;

	public const int KEY_3 = 8;

	public const int KEY_4 = 16;

	public const int KEY_5 = 32;

	public const int KEY_6 = 64;

	public const int KEY_7 = 128;

	public const int KEY_8 = 256;

	public const int KEY_9 = 512;

	public const int KEY_POUND = 2048;

	public const int KEY_ASTERISK = 1024;

	public const int KEY_SOFT1 = 2097152;

	public const int KEY_SOFT2 = 4194304;

	public const int KEY_SOFT3 = 8388608;

	public const int KEY_SOFT4 = 16777216;

	public const int KEY_USER1 = 33554432;

	public const int KEY_USER2 = 67108864;

	public const int KEY_USER3 = 134217728;

	public const int KEY_USER4 = 268435456;

	public const int KEY_USER5 = 536870912;

	public const int KEY_USER6 = 1073741824;

	public const int KEY_B_BACK = int.MinValue;

	public const int KEY_BACK = 32769;

	public const int OP_REPL = 0;

	public const int OP_ADD = 1;

	public const int OP_SUB = 2;

	public const int SOFT_KEY_1 = 0;

	public const int SOFT_KEY_2 = 1;

	public const int SOFT_KEY_3 = 2;

	public const int SOFT_KEY_4 = 3;

	public const int TIMER_EXPIRED_EVENT = 0;

	public const int RESUME_VM_EVENT = 1;

	public const int KEY_RELEASED_EVENT = 2;

	public const int KEY_PRESSED_EVENT = 3;

	protected static Canvas instance_;

	protected Graphics graphics_;

	protected int background_;

	internal Font defaultFont_;

	protected SurfaceManagerBase surfaceManager_;

	protected int statusBar_;

	protected int statusBarPosition_;

	protected AdMobView admobView_;

	protected int disableKeyBits_;

	protected Dictionary<int, float[]> onTouchPointer_;

	protected bool onTouchPinch_;

	protected bool invalidTouch_;

	protected int onMouseButton_;

	protected Vector3 onMousePosition_;

	protected Vector3 onMouseBeginPosition_;

	protected bool onMouseRight_;

	protected bool onMousePinch_;

	protected float[] onMousePinchPointer_;

	private long onMousePinchTime_;

	private bool joystickKeyReverse_;

	private float joystickPointerAsobi_;

	protected float[] joystickPointer_;

	private Vector<int[]> joystickButtonDraw_;

	protected string[] softLabel_;

	protected string[] showSoftLabel_;

	protected Keypad keypad_;

	protected Keypad currentKeypad_;

	protected int defaultKeyRepeatInterval_;

	protected int defaultKeyDoubleInterval_;

	private const int CONTROLLER_TYPE_JOYSTICK = 0;

	private const int CONTROLLER_TYPE_REMOTECONTROLLER = 1;

	private const int CONTROLLER_TYPE_SCREENCURSOR = 2;

	private const int CONTROLLER_TYPE_MAX = 3;

	private static readonly string[] CONTROLLER_TYPE_NAMES;

	private static readonly int[] CONTROLLER_TABLE;

	private int controllerIndex_;

	private float[] screenPointer_;

	private float[] screenCursor_;

	private float[] screenCursorPrev_;

	private readonly int[] screenCursorSpeedC_;

	private const int SCREENCURSOR_SPEED = 16;

	private const int SCREENCURSOR_HIDE_COUNT = 100;

	private const int SCREENCURSOR_RESUME_MAX = 12;

	private int screenCurosorClick_;

	private int screenCursorFrame_;

	private int screenCursorStopFrame_;

	private int screenCursorResumptionFrame_;

	private int screenCursorDrawFrame_;

	private const int SIDE_LIMIT = 8;

	public const int JOYSTICK_INDEX_A = 0;

	public const int JOYSTICK_INDEX_B = 1;

	public const int JOYSTICK_INDEX_X = 2;

	public const int JOYSTICK_INDEX_Y = 3;

	public const int JOYSTICK_INDEX_StickL = 4;

	public const int JOYSTICK_INDEX_StickR = 5;

	public const int JOYSTICK_INDEX_L = 6;

	public const int JOYSTICK_INDEX_R = 7;

	public const int JOYSTICK_INDEX_ZL = 8;

	public const int JOYSTICK_INDEX_ZR = 9;

	public const int JOYSTICK_INDEX_Plus = 10;

	public const int JOYSTICK_INDEX_Minus = 11;

	public const int JOYSTICK_INDEX_Left = 12;

	public const int JOYSTICK_INDEX_Up = 13;

	public const int JOYSTICK_INDEX_Right = 14;

	public const int JOYSTICK_INDEX_Down = 15;

	private const int JOYSTICK_INDEX_StickLLeft = 16;

	private const int JOYSTICK_INDEX_StickLUp = 17;

	private const int JOYSTICK_INDEX_StickLRight = 18;

	private const int JOYSTICK_INDEX_StickLDown = 19;

	private const int JOYSTICK_INDEX_StickRLeft = 20;

	private const int JOYSTICK_INDEX_StickRUp = 21;

	private const int JOYSTICK_INDEX_StickRRight = 22;

	private const int JOYSTICK_INDEX_StickRDown = 23;

	private const int JOYSTICK_INDEX_LeftSL = 24;

	private const int JOYSTICK_INDEX_LeftSR = 25;

	private const int JOYSTICK_INDEX_RightSL = 26;

	private const int JOYSTICK_INDEX_RightSR = 27;

	private const int JOYSTICK_INDEX_MAX = 28;

	private const int JOYSTICK_BUTTONDRAW_BUTTON = 0;

	private const int JOYSTICK_BUTTONDRAW_REGISTER = 1;

	private const int JOYSTICK_BUTTONDRAW_DISP = 2;

	private const int JOYSTICK_BUTTONDRAW_X = 3;

	private const int JOYSTICK_BUTTONDRAW_Y = 4;

	private const int JOYSTICK_BUTTONDRAW_LIFE = 5;

	private const int JOYSTICK_BUTTONDRAW_MAX = 6;

	private const int JOYSTICK_BUTTON_DRAWLIFE_MAX = 4;

	private const string MOUSE_SCROLLWHEEL = "Mouse ScrollWheel";

	protected bool fullscreen_;

	protected bool fullscreenChanging_;

	protected int linearFilterQuality_;

	private static DisplayMetrics displayMetrics_;

	private List<string> backSoftLabels_;

	private List<string> menuSoftLabels_;

	private float aspectRatio_;

	internal static int lastOpenBrowserFrame_;

	internal bool isAlterStaticRendering_;

	internal bool touchCancel_;

	private static Graphics graphicsBuffer_;

	private bool updateAdMobViewRun_;

	public Keypad CurrentKeypad
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void ChangeControllerType()
	{
	}

	private bool IsJoystick()
	{
		return false;
	}

	private bool IsRemocon()
	{
		return false;
	}

	public bool IsScreenCursor()
	{
		return false;
	}

	private bool IsPointingMode()
	{
		return false;
	}

	private void InitScreenCursor()
	{
	}

	private void SetScreenPointer(float pointerX, float pointerY)
	{
	}

	private void SetScreenCursor(float cursorX, float cursorY)
	{
	}

	public void JumpScreenCursor(float cursorX, float cursorY)
	{
	}

	public float[] GetScreenCursor()
	{
		return null;
	}

	private KeyCode GetJoystick2Keycode(int index)
	{
		return KeyCode.None;
	}

	private void InitJoystick()
	{
	}

	public void SetJoystickButtonDraw(int button, int x, int y, int registerID = -1)
	{
	}

	public void ResetJoystickButtonDraw()
	{
	}

	public void RaiseJoystickButtonDraw()
	{
	}

	private Canvas()
	{
	}

	private void Init()
	{
	}

	public static Canvas GetInstance()
	{
		return null;
	}

	public static Canvas GetInstance(bool make)
	{
		return null;
	}

	public void SetDisplayCurrent(IApplication app)
	{
	}

	public Graphics GetGraphicsInstance()
	{
		return null;
	}

	public Graphics BeginPaint()
	{
		return null;
	}

	internal Graphics BeginPaint(Graphics g, int meshId = -1)
	{
		return null;
	}

	internal Graphics BeginAlterStaticRender(Graphics g, int meshId = -1)
	{
		return null;
	}

	public void LockAndUnlock()
	{
	}

	public void EndPaint()
	{
	}

	internal void EndPaint(Graphics g, int meshId = -1)
	{
	}

	internal void EndAlterStaticRender(Graphics g, int meshId = -1)
	{
	}

	public void Paint(object arg0)
	{
	}

	public void SetSoftLabel(string sk1, string sk2, string sk3 = null, string sk4 = null)
	{
	}

	public void SetSoftLabel(int type, string label)
	{
	}

	public string GetSoftLabelL()
	{
		return null;
	}

	public string GetSoftLabelR()
	{
		return null;
	}

	public string GetSoftLabel(int id)
	{
		return null;
	}

	public void UpdateSoftLabel()
	{
	}

	public void SetKeyRepeatInterval(int frame)
	{
	}

	public int GetKeyRepeatInterval()
	{
		return 0;
	}

	public void SetKeyDoubleInterval(int frame)
	{
	}

	public int GetKeyDoubleInterval()
	{
		return 0;
	}

	public void OnInputUpdate()
	{
	}

	public void DecideKeyState()
	{
	}

	public int GetKeyState()
	{
		return 0;
	}

	public bool CheckKeyState(int key)
	{
		return false;
	}

	public bool CheckKeyPulse(int key)
	{
		return false;
	}

	public bool GetKeyPulse(int key)
	{
		return false;
	}

	public bool CheckKeyRepeat(int key)
	{
		return false;
	}

	public bool CheckKeyRepeat(int key, int interval)
	{
		return false;
	}

	public bool CheckKeyDouble(int key)
	{
		return false;
	}

	public bool CheckKeyDouble(int key, int interval)
	{
		return false;
	}

	public int GetKeypadState()
	{
		return 0;
	}

	public void ClearKeyBuffer()
	{
	}

	public bool OnKeyDown(KeyCode keyCode, KeyEvent evt, List<Keypad> keypads = null)
	{
		return false;
	}

	public bool OnKeyUp(KeyCode keyCode, KeyEvent evt, List<Keypad> keypads = null)
	{
		return false;
	}

	public void KeyDown(Keys key, bool pulse = true)
	{
	}

	public void KeyDown(int key, bool pulse = true)
	{
	}

	public void KeyUp(Keys key)
	{
	}

	public void KeyUp(int key)
	{
	}

	public void KeyClick(Keys key)
	{
	}

	public void KeyClick(int key)
	{
	}

	public void KeyClickImmediate(Keys key)
	{
	}

	public void KeyClickImmediate(int key)
	{
	}

	protected int GetKeyID(KeyCode keyCode)
	{
		return 0;
	}

	public static void Vibrator(bool flag)
	{
	}

	public static void Vibrator(long ms)
	{
	}

	public static void Vibrator(long[] pattern)
	{
	}

	public static void BackLight(bool on)
	{
	}

	public static bool OpenBrowser(string url)
	{
		return false;
	}

	public static bool JumpStore(long ID)
	{
		return false;
	}

	public static bool JumpStore(string ID)
	{
		return false;
	}

	public static bool JumpStoreKairosoft()
	{
		return false;
	}

	public static void VersionUp(string url)
	{
	}

	public string ImeOnBlock(string text, int displayMode, int inputMode)
	{
		return null;
	}

	public void SetBackground(int c)
	{
	}

	public void SetBackColor(int c)
	{
	}

	public int GetBackColor()
	{
		return 0;
	}

	public int GetSyncMillSecound(int framerate)
	{
		return 0;
	}

	public void Fullscreen(bool enable)
	{
	}

	public bool IsFullscreen()
	{
		return false;
	}

	public void SetSurfaceManager(SurfaceManagerBase surfaceManager)
	{
	}

	public SurfaceManagerBase GetSurfaceManager()
	{
		return null;
	}

	public void RemoveView()
	{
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

	public int GetStatusBarHeight()
	{
		return 0;
	}

	public bool IsGetStatusBarHeight()
	{
		return false;
	}

	public bool OnTouchEvent(MotionEvent evt)
	{
		return false;
	}

	public bool OnTrackballEvent(MotionEvent evt)
	{
		return false;
	}

	public void SetLinearFilterEnable(bool enable)
	{
	}

	public bool IsLinearFilterEnable()
	{
		return false;
	}

	public int GetStatusBarPosition()
	{
		return 0;
	}

	public bool IsGetStatusBarPosition()
	{
		return false;
	}

	public bool UpdateAdMobView()
	{
		return false;
	}

	public AdMobView GetAdMobView()
	{
		return null;
	}

	public void SetDisableKeyBits(int keyBits)
	{
	}

	public void RegistBackSoftLabel(string label)
	{
	}

	public void UnregistBackSoftLabel(string label)
	{
	}

	public void RegistMenuSoftLabel(string label)
	{
	}

	public void UnregistMenuSoftLabel(string label)
	{
	}

	public void SetAspectRatio(int width, int height)
	{
	}

	public void SetAspectRatio()
	{
	}

	public float[] GetJoystickPointer()
	{
		return null;
	}

	public void SetJoystickAsobi(float asobi)
	{
	}

	public void SetJoystickKeyReverse(bool r)
	{
	}

	public void DrawScreenCursor(Graphics g)
	{
	}

	public void DrawDebugInfo(Graphics g)
	{
	}

	public void DrawStringBG(Graphics g, string text, int x, int y, int fontSize, int textColor, int bgColor, int anchor)
	{
	}
}
