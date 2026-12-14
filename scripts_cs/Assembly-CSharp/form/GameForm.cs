using System;
using UnityStandardAssets.ImageEffects;
using data;
using ext.util;
using game;
using java.util;
using kairo.unity.form;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class GameForm : MyFormBase
{
	private delegate bool UpdateMethod();

	private delegate void DrawMethod(Graphics g);

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_BUILD_ROAD = 2;

	public const int STATE_DESTRUCT = 3;

	public const int STATE_CATCH = 4;

	public const int STATE_EXPAND = 5;

	public const int STATE_PLATFORM = 6;

	public const int STATE_REPLACE = 7;

	public const int STATE_CHIP_SELECT = 8;

	public const int STATE_CAPTURE = 9;

	public int state_;

	private static readonly int[][] softLabels_;

	private const int DLGID_TESTLIMIT = 100;

	private const int DLGID_GET_TIME_FAILED = 99;

	private const int DLGID_STOCK_DOWN = 98;

	private const int DLGID_SITE_BANNER = 97;

	private const int DLGID_ADD_PLATFORM = 96;

	private const int DLGID_EXPAND_PLATFORM = 95;

	private const int DLGID_EXPAND_FLOOR_AREA = 94;

	private const int DLGID_BUILD_COIN = 93;

	private const int DLGID_EXPAND_SPEED_UP = 92;

	private const int DLGID_MISSION_SUSPEND = 91;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	private int buildNo_;

	private int[][] buildPerFloor_;

	private bool[][] buildPermissions_;

	private int[][] buildPerInfo_;

	private int buildDir_;

	private int buildBlinkWait_;

	private bool[][] buildAreaPermissions_;

	public int buildEffectX_;

	public int buildEffectY_;

	public int buildEffectWait_;

	private int buildTouchFrame_;

	private int buildRoadStartFloor_;

	private int buildRoadStartX_;

	private int buildRoadStartY_;

	private Building replaceBuilding_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	private bool isPinch_;

	private int pinchScaleFrame_;

	private const int PinchScaleHideFrame = 40;

	private static Offscreen offscreen_;

	private bool isUpdateStaticRender_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	public int touchOffsetXi_;

	public int touchOffsetYi_;

	public const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	public int cursorHideWait_;

	public Human focus_;

	public bool trackingFocus_;

	public bool trackingObjChipFocus_;

	private int focusWait_;

	private int focusObjChipWait_;

	public Human catchHuman_;

	public MapChip catchMapChip_;

	private int catchFrame_;

	private int catchStartCursorX_;

	private int catchStartCursorY_;

	public bool catchHumanEnable_;

	public const int EXPAND_MODE_EXPAND = 0;

	public const int EXPAND_MODE_ADD_AREA = 1;

	private int expandMode_;

	private int platformDir_;

	private Area platformArea_;

	private bool platformAddFloor_;

	private ItemData item_;

	private Vector<object[]> touchQueue_;

	private const int MONTHLY_REPORT_FRAME_LENGTH = 100;

	private const int MONTHLY_REPORT_STEP_BALANCE = 0;

	private const int MONTHLY_REPORT_STEP_SEASON = 1;

	private const int MONTHLY_REPORT_INCOME = 0;

	private const int MONTHLY_REPORT_EXPENSE = 1;

	private const int MONTHLY_REPORT_MOVE_NUM = 2;

	private const int MONTHLY_REPORT_END = 3;

	private int monthlyReportFrame_;

	private int monthlyReportStep_;

	private int[] monthlyReports_;

	private Vector<Character> seasonTargets_;

	private const int BUILDING_INFO_FRAME_LENGTH = 240;

	private int buildingInfoFrame_;

	private const int KEY_BUILDING_MOVE_BUTTON = 33554432;

	private const int KEY_BUILDING_INFO_BUTTON = 67108864;

	private const int KEY_GAME_SPEED_BUTTON = 134217728;

	private const int KEYID_BUILDING_MOVE_BUTTON = 25;

	private const int KEYID_BUILDING_INFO_BUTTON = 26;

	public const int KEYID_GAME_SPEED_BUTTON = 27;

	public const int TIME_ZONE_COLOR_MAP = 0;

	public const int TIME_ZONE_COLOR_BG = 1;

	public const int TIME_ZONE_COLOR_END = 2;

	private readonly int[][][] TIME_ZONE_COLORS;

	public int[] timeZoneColors_;

	private int camX_;

	private int camY_;

	private const int VISIBLE_FLOOR_BUTTON_Y = 83;

	private const int VISIBLE_FLOOR_BUTTON_STEP = 14;

	public bool[] visibleFloor_;

	private bool captured_;

	private int qualityBackup_;

	private int drawWallBackup_;

	private int adBackup_;

	public bool autoSave_;

	public int loopCounter_;

	private int frame_;

	private int frame2_;

	public int wait_;

	private int errFunc_;

	private int errLine_;

	public UnityStandardAssets.ImageEffects.Blur blur_;

	private Vector<FormBase> delayForms_;

	private BarGraph barGraph_;

	private Vector<UpdateMethod> updateMethods_;

	private Vector<DrawMethod> drawMethods_;

	private MapChip selectedMapChip_;

	private MapChip touchedChip_;

	public int lightAlpha_;

	public bool skipFrame_;

	private bool isFrontCut_;

	private Vector<MapChip> viewMapChips_;

	private Vector<MapChip> dynamicMapChips_;

	private Vector<MapChip> staticMapChips_;

	private int oldWidth_;

	private int oldHeight_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal Vector<int[]> touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private int[] getScaleRange_tmp;

	private int[] getCurCellLocation_tmp;

	private int[] getCellLocation_tmp;

	internal int[][] CHECK;

	private int[] getBuildRoadLastLocation_result;

	private static Vector<int[]> buildRoadLocations_tmp;

	private const int MINI_MENU_W = 50;

	private const int MINI_MENU_FRAME_LENGTH = 5;

	private Vector miniMenuList_;

	private int miniMenuSelect_;

	private int miniMenuFrame_;

	private int miniMenuOffsetX_;

	private bool hideMiniMenu_;

	private long nextTime_;

	private int fpsCount_;

	private int skipFps_;

	private int fpsAveFocus_;

	private int[] fpsAve_;

	private bool frameSkip_;

	private int aveFps_;

	private int skipCount_;

	private int frameSkipCount_;

	private int[] frameSkipList_;

	public GameForm()
		: base(0)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private void UpdateDrawMapChips()
	{
	}

	public void SetCursor(int x, int y)
	{
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	private void CheckPlatformDir()
	{
	}

	private bool UpdateMain(int frameCount)
	{
		return false;
	}

	private bool UpdateChipSelect()
	{
		return false;
	}

	private bool Build(MapChip sel, int currency)
	{
		return false;
	}

	private bool BuildRoad(MapChip sel, int currency)
	{
		return false;
	}

	private bool CheckBuild(MapChip sel, ChipModel model, int[] area)
	{
		return false;
	}

	private void Build(MapChip sel, ChipModel model, bool skip, bool update = true)
	{
	}

	private void Replace(MapChip sel)
	{
	}

	private bool Destruct(MapChip sel)
	{
		return false;
	}

	private SubForm MakeExpandPlatformDialog(Platform platform, MapChip chip)
	{
		return null;
	}

	private SubForm MakeExpandFloorAreaDialog(ExpandableArea floorArea, MapChip chip)
	{
		return null;
	}

	public bool MoveCursor()
	{
		return false;
	}

	public bool MoveCursor(bool key)
	{
		return false;
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	private void UpdateTimeZoneColor()
	{
	}

	public bool IsBackColorChangeTimeZone()
	{
		return false;
	}

	public void PlayBgm()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void DrawOffscreen(Graphics g)
	{
	}

	private void DrawTopBar(Graphics g)
	{
	}

	private int GetFloorButtonScale()
	{
		return 0;
	}

	private void DrawVisibleFloorButtons(Graphics g)
	{
	}

	private void DrawVisibleFloorToggleButton(Graphics g, int floor, int x, int y)
	{
	}

	private void DrawBuildModeButtons(Graphics g)
	{
	}

	private void DrawPopup(Graphics g)
	{
	}

	public void DrawMissionFrame(Graphics g)
	{
	}

	private void DrawTutorialFrame(Graphics g)
	{
	}

	private void DrawCustomerLevelUp(Graphics g)
	{
	}

	private void DrawFareUpPopup(Graphics g)
	{
	}

	public void DrawFeverGauge(Graphics g)
	{
	}

	public void DrawFeverButton(Graphics g)
	{
	}

	public void DrawFeverMeter(Graphics g)
	{
	}

	public void DrawParticles(Graphics g)
	{
	}

	public void DrawCaptureButton(Graphics g)
	{
	}

	private void DrawVipButton(Graphics g)
	{
	}

	private void DrawFrontCutButton(Graphics g)
	{
	}

	private void DrawPinchScaleForDebug(Graphics g)
	{
	}

	private void DrawTouchedPosForDebug(Graphics g)
	{
	}

	public void UpdateStaticRender()
	{
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool DrawBuildChipModel(Graphics g, MapChip selChip, ChipModel buildModel, int offX, int offY, int h, int frame)
	{
		return false;
	}

	private void DrawBallLine(Graphics g, int sx, int sy, int ex, int ey, int offX, int offY, int frame)
	{
	}

	private int[] GetBuildArea(MapChip chip, ChipModel model, bool isUpFloor = false)
	{
		return null;
	}

	private void DrawSelectFramesInArea(Graphics g, int[] area, int floor, int selectFrame, int offX, int offY)
	{
	}

	private void DrawSelectFrame(Graphics g, int floor, int xi, int yi, int selectFrame, int offX, int offY)
	{
	}

	private void DrawBackground(Graphics g, Offscreen offscreen)
	{
	}

	private void DrawSelectFrame(Graphics g, int floor, int xi, int yi, int width, int height, bool drawsSelectFrame, int offX, int offY)
	{
	}

	private void DrawSelectFrame(Graphics g, MapChip selChip, bool drawsSelectFrame, int offX, int offY)
	{
	}

	private void DrawFingerCursor(Graphics g, MapChip selChip, int offX, int offY)
	{
	}

	private void DrawPresentPopup(Graphics g, int offX, int offY)
	{
	}

	private void DrawOverlayTopAlpha(Graphics g)
	{
	}

	private void DrawFloorLabel(Graphics g, int floor, int x, int y)
	{
	}

	private void DrawBuildingButtons(Graphics g, MapChip selChip, bool isBuildPossible, int offX, int offY)
	{
	}

	private void DrawRouteSelectionMessage(Graphics g, int offX, int offY)
	{
	}

	private void DrawExpandableAreas(Graphics g, int offX, int offY)
	{
	}

	private void DrawPlatformExpandableAreas(Graphics g, int offX, int offY)
	{
	}

	private void DrawFloorExpandableAreas(Graphics g, int offX, int offY)
	{
	}

	private void DrawExpandConstructGauge(Graphics g, int offX, int offY)
	{
	}

	private void DrawPlatformDirSelection(Graphics g, int offX, int offY)
	{
	}

	private void DrawDebugInfo(Graphics g)
	{
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void AddTouch(Graphics g, int id, int x, int y, int w, int h, int value)
	{
	}

	private void AddTouch(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption option)
	{
	}

	private void DrawElevatorCars(Map map, int offX, int offY)
	{
	}

	private void DrawHumans(Map map, int offX, int offY)
	{
	}

	private void DrawTrains(int offX, int offY)
	{
	}

	private void DrawBuildingChipsInfo(Graphics g, int offX, int offY)
	{
	}

	public void MakeZObjects(Graphics g)
	{
	}

	public void MakeZObjects(Graphics g, Map map)
	{
	}

	public void MakeZMapChips(Graphics g, Map map, bool dynamic)
	{
	}

	private void DrawBuildingChipInfo(Graphics g, MapChip chip, int x, int y, int frame, int depth)
	{
	}

	private void DrawEventCornerChara(MapChip chip, int x, int y, int frame, int depth)
	{
	}

	private void DrawWantedGauge(MapChip chip, int x, int y)
	{
	}

	private void DrawPresent(Graphics g, MapChip chip, int x, int y)
	{
	}

	private void DrawBadLocationMark(MapChip chip, int x, int y)
	{
	}

	private void DrawNarrowMark(MapChip chip, int x, int y)
	{
	}

	private void DrawWicketBoard(MapChip chip, int x, int y)
	{
	}

	private void DrawUpperFloorBackChips(MapChip chip, Vector<MapChip> viewMapChips)
	{
	}

	private bool IsInScreen(MapChip chip)
	{
		return false;
	}

	private void DrawVisitorList(Graphics g, int x, int y, MapChip chip)
	{
	}

	private void DrawItemLabel(MapChip chip, int x, int y)
	{
	}

	private void DrawRewardGauge(MapChip chip, int x, int y)
	{
	}

	private bool CheckPlatformFence(MapChip neighborChip)
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void DisposeOffscreen()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public void ResetOffscreen()
	{
	}

	public void InitOffscreen()
	{
	}

	public void StartCatch(Human human)
	{
	}

	public void StartCatch2(MapChip mc)
	{
	}

	private MapChip GetCursorChip(bool ignoreViewFlag = false)
	{
		return null;
	}

	private MapChip GetChip(int x, int y, bool ignoreViewFlag = false)
	{
		return null;
	}

	public void AppearPassenger()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public bool IsVisible(int floor)
	{
		return false;
	}

	public void ChangeFloorVisible(int floor, bool auto = true)
	{
	}

	private void SetVisible(int floor, bool visible, bool auto)
	{
	}

	public void SetVisibleOnlyOne(int floor)
	{
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private void SetScale(int scale)
	{
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	internal Human GetHuman()
	{
		return null;
	}

	internal Human GetHuman(int x, int y)
	{
		return null;
	}

	internal Human GetHuman(int x, int y, int px, int py)
	{
		return null;
	}

	private int[] GetCurCellLocation()
	{
		return null;
	}

	private int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public bool BuildMode(int no)
	{
		return false;
	}

	public bool DestructMode()
	{
		return false;
	}

	public void ExpandMode(int mode)
	{
	}

	public void PlatformMode(int areaId, int floor, bool addFloor)
	{
	}

	public bool ReplaceMode(MapChip chip)
	{
		return false;
	}

	public void ChipSelectMode(ItemData item)
	{
	}

	private bool IsOverlapStairFront(MapChip chip)
	{
		return false;
	}

	private bool[] IsBuildElevatorPossible(int floor, int[] area)
	{
		return null;
	}

	private bool IsBuildPossible(int modelId, int floor, int[] area, bool isUpperFloor = false)
	{
		return false;
	}

	private bool IsBuildPossibleOn(MapChip chip, int buildModelId, int[] area = null, int buildDir = -1, bool isUpperFloor = false)
	{
		return false;
	}

	private bool CheckMapChips(int floor, int xi, int yi, int width, int height, Func<MapChip, bool> predicate)
	{
		return false;
	}

	private bool CheckMapChipsAny(int floor, int xi, int yi, int width, int height, Func<MapChip, bool> predicate)
	{
		return false;
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public MapChip GetBuildRoadLast()
	{
		return null;
	}

	public int[][] GetBuildRoadLastLocation()
	{
		return null;
	}

	private Vector<int[]> GetBuildRoadLocations(MapChip selChip)
	{
		return null;
	}

	private Vector<int[]> GetBuildRoadLocations(int floor, int startX, int startY, int endX, int endY, int chipModelId)
	{
		return null;
	}

	private bool CheckTouchCell(int floor, int xi, int yi, int tx, int ty)
	{
		return false;
	}

	private void UpdateMiniMenu()
	{
	}

	private void DrawMiniMenu(Graphics g)
	{
	}

	private void DrawMailIcon(Graphics g)
	{
	}

	public void StartMonthlyReport(int month)
	{
	}

	private bool UpdateMonthlyReport()
	{
		return false;
	}

	private void DrawMonthlyReport(Graphics g)
	{
	}

	private void DrawStationProfitsBox(Graphics g, int x, int y)
	{
	}

	private void ShowBuildingInfo(MapChip chip)
	{
	}

	public void ShowBuildingInfo()
	{
	}

	private bool UpdateBuildingInfo()
	{
		return false;
	}

	private void DrawBuildingInfo(Graphics g)
	{
	}

	public int GetBuildingInfoOffsetY()
	{
		return 0;
	}

	public bool IsBuildingInfoShow()
	{
		return false;
	}

	private void DrawBalanceGraph(Graphics g, int x, int y)
	{
	}

	private bool IsSelectable(MapChip chip)
	{
		return false;
	}

	private void PickUpPresent(Building building)
	{
	}

	public void CaptureMode()
	{
	}

	private void Capture()
	{
	}

	private void FinishCapture()
	{
	}

	public void InitFpsBoost()
	{
	}

	public int GetFpsSkipNum()
	{
		return 0;
	}

	public bool CheckFpsBoost()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
