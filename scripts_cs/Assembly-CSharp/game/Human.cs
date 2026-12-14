using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Human
{
	public const int FLAG_STAIR = 1;

	public const int FLAG_EXIT = 2;

	public const int FLAG_RIDE_TO_TRAIN = 4;

	public const int FLAG_INVISIBLE = 8;

	public const int FLAG_ENTER = 16;

	public const int FLAG_TRAIN_RETURN = 32;

	public const int FLAG_EXIT_WICKET = 64;

	public const int FLAG_SATISFIED = 128;

	public const int FLAG_EXTRA = 256;

	public const int FLAG_SEASON_EVENT = 512;

	public const int FLAG_TIME_OUT = 1024;

	public const int FLAG_SLOW = 2048;

	public const int FLAG_STAIR_UP = 4096;

	public const int FLAG_STAIR_DOWN = 8192;

	public const int FLAG_ESCALATOR = 16384;

	public const int FLAG_DRAW_CUT = 32768;

	public const int SATISFACTION_ADD_VALUE = 0;

	public const int SATISFACTION_ADD_NOW = 1;

	public const int SATISFACTION_ADD_FRAME = 2;

	private static readonly int[] WAITING_TRAIN_FUKIDASHI_LIST;

	public const float BASE_SPEED = 2.23f;

	public const float DEFAULT_SPEED = 2.23f;

	public const int HUMAN_MOVE_OFFSET = 7;

	public const int STATE_NORMAL = 0;

	public const int STATE_VISIT = 1;

	public const int STATE_WAITING_TRAIN = 2;

	public const int STATE_WAITING_ELEVATOR = 3;

	public const int STATE_ON_ELEVATOR = 4;

	public const int STATE_NO_WAY = 5;

	private const int VISIT_STEP = 1;

	private const int VISIT_CURRENT_LINE = 2;

	private const int VISIT_FRAME = 3;

	private const int VISIT_STEP_START = 0;

	private const int VISIT_STEP_MOVE_TO_NODE = 1;

	private const int VISIT_STEP_MOVE_TO_VISIT = 2;

	private const int VISIT_STEP_ARRIVED = 3;

	private const int VISIT_STEP_ACTION = 4;

	private const int VISIT_STEP_EXIT = 5;

	private const int VISIT_STEP_RETURN = 6;

	private const int VISIT_ACITON_RESULT_REMOVE = 0;

	private const int VISIT_ACITON_RESULT_CONTINUE = 1;

	private const int VISIT_ACITON_RESULT_BREAK = 2;

	public const int QUEUETYPE_HOME = 0;

	public const int QUEUETYPE_WAIT_TRAIN = 1;

	public const int QUEUETYPE_VISIT = 2;

	public const int QUEUETYPE_ELEVATOR = 3;

	public const int TARGETTYPE_MODEL = 0;

	public const int TARGETTYPE_POINT = 1;

	public static int NUM_MAX;

	private static AppData apdat_;

	public int id_;

	public int characterIndex_;

	public int type_;

	public int state_;

	public float x_;

	public float y_;

	public int floor_;

	public float vx_;

	public float vy_;

	public float oldVx_;

	public float oldVy_;

	public int keepMoveFrame_;

	public int dir_;

	public int frame_;

	public int seb_;

	public int overwriteSeb_;

	public int flag_;

	private int money_;

	public int hp_;

	public int satisfaction_;

	public Vector<int[]> satisfactionAddBuffer_;

	public bool satisfied_;

	public Vector<int> visitedFacilities_;

	public Stair stair_;

	public Vector<StairNode> stairRoute_;

	public MapChip home_;

	public int platformNo_;

	public int loopCount_;

	public int visitPointIndex_;

	public int targetType_;

	public int targetFloor_;

	public int targetXi_;

	public int targetYi_;

	public ChipModel targetModel_;

	public int queueModelId_;

	public int queueType_;

	public int queueFloor_;

	public int queueXi_;

	public int queueYi_;

	public int queueDirection_;

	public int queueIndex_;

	public bool queueing_;

	public Map map_;

	public int drawX_;

	public int drawY_;

	public int depth_;

	public int alpha_;

	public int color_;

	public int oldXi_;

	public int oldYi_;

	public int hpCost_;

	private int[] moveStart_tmp;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_STEP = 1;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_MOVE_ACL = 3;

	public const int SCR_ROTATE = 4;

	public const int SCR_STATE = 5;

	public const int SCR_REMOVE = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_GO_UPPER_FLOOR = 8;

	public const int SCR_GO_DOWN_FLOOR = 9;

	public const int SCR_FLOOR_CHANGE = 10;

	public const int SCR_ACTION = 11;

	public const int SCR_FUKIDASHI = 12;

	public const int SCR_QUEUE = 13;

	public const int SCR_FLAG_ON = 14;

	public const int SCR_VISIT_ACITON = 15;

	public const int SCR_GO_UP_MINI_STAIR = 16;

	public const int SCR_GO_DOWN_MINI_STAIR = 17;

	public const int SCR_LAUNCH = 18;

	public const int SCR_GO_UP_ESCALATOR = 19;

	public const int SCR_GO_DOWN_ESCALATOR = 20;

	public const int SCR_GO_UP_ELEVATOR = 21;

	public const int SCR_GO_DOWN_ELEVATOR = 22;

	public const int SCR_RETURN = 23;

	public const int RETURN_REASON_TIME_OUT = 0;

	public const int RETURN_REASON_HP = 1;

	public const int RETURN_REASON_MONEY = 2;

	public const int RETURN_REASON_FACILITY = 3;

	public const int RETURN_REASON_GO_HOME = 4;

	public const int RETURN_REASON_UNKNOWN = 5;

	public int escalatorStepX_;

	public int escalatorStepY_;

	public int escalatorEndX_;

	public int escalatorEndY_;

	public Vector<int[]> scripts_;

	private int insertScriptIndex_;

	static Human()
	{
	}

	public Human(Map map)
	{
	}

	public Human(Map map, int id, int charaIndex)
	{
	}

	private void Init(Map map, int id, int charaIndex)
	{
	}

	public void RaiseMoney(int rate)
	{
	}

	public void RaiseHp(int rate)
	{
	}

	public void SetPosition(float x, float y, int dir)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void Control()
	{
	}

	private void FlyAway()
	{
	}

	private bool GoToEnterWicket(MapChip ticketMachineChip)
	{
		return false;
	}

	public bool GoToExitWicket(MapChip currentChip)
	{
		return false;
	}

	private bool GoToPlatform()
	{
		return false;
	}

	private bool GoToTownExitChip(MapChip currentChip)
	{
		return false;
	}

	private bool GoToFacility(MapChip currentChip, Building lastFacility)
	{
		return false;
	}

	public void GoToNextFacility(MapChip currentChip, Building lastFacility)
	{
	}

	private void GoToMapChip(MapChip chip)
	{
	}

	public void DecideReturnPlatform(MapChip currentChip, bool ignoreBusinessHour = false)
	{
	}

	public bool Action()
	{
		return false;
	}

	private int VisitAction(int[] scr)
	{
		return 0;
	}

	private bool VisitScript(MapChip chip, int[] scr)
	{
		return false;
	}

	private MapChip GetVisitChip()
	{
		return null;
	}

	public void ClearTarget()
	{
	}

	public void SetTarget(Map map, int floor, int xi, int yi, int type)
	{
	}

	public bool CheckTarget()
	{
		return false;
	}

	public bool IsTargetLand()
	{
		return false;
	}

	public bool MoveTarget()
	{
		return false;
	}

	public void SetQueue(int type, int xi, int yi, int offset, int waitTime)
	{
	}

	public void SetQueue(int type, int xi, int yi, int offset, int waitTime, int startXi, int startYi)
	{
	}

	private int GetWicketDir(MapChip chip)
	{
		return 0;
	}

	public void ClearQueue()
	{
	}

	private void ReturnQueue(bool timeout)
	{
	}

	private bool OnArrivedAtQueue()
	{
		return false;
	}

	public float GetMoveSpeed()
	{
		return 0f;
	}

	public bool Move(int[] pos, float rapid)
	{
		return false;
	}

	public bool Move(float x, float y, float rapid)
	{
		return false;
	}

	public bool MoveBase(float x, float y, float rapid)
	{
		return false;
	}

	public int GetLastQueueIndex(int xi, int yi, int type)
	{
		return 0;
	}

	public int[] MoveStart(int x, int y, int rapid, int offset)
	{
		return null;
	}

	public void ReturnExit(bool clearScript = true, bool clearQueue = true)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetHeight()
	{
		return 0;
	}

	private int GetEscalatorHeight(int dir, int upDown, ChipModel model)
	{
		return 0;
	}

	public int[] GetBoundingRect()
	{
		return null;
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY)
	{
	}

	public bool Visible()
	{
		return false;
	}

	public bool Check(int bit)
	{
		return false;
	}

	public void BitOn(int bit)
	{
	}

	public void BitOff(int bit)
	{
	}

	public Character GetCharacter()
	{
		return null;
	}

	public int GetDestState()
	{
		return 0;
	}

	private bool IsSatisfy(int value)
	{
		return false;
	}

	public void AddSatisfaction(int value)
	{
	}

	private void UpdateSatisfaction()
	{
	}

	public int GetSatisfactionRate()
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	private void InitScript()
	{
	}

	private int[] StartScript()
	{
		return null;
	}

	private void EndScript()
	{
	}

	public void ClearScript()
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	private void AddCommand(int[] command)
	{
	}

	public void RemoveCommand(int scr)
	{
	}

	public void AddCommandMove(int x, int y, int rapid = 0)
	{
	}

	public void InsertCommandMove(int x, int y, int rapid = 0)
	{
	}

	public void AddCommandMoveRoute(int x, int y)
	{
	}

	public void AddCommandMoveRoute(int x, int y, int rapid, int offset)
	{
	}

	public void AddCommandMoveRoute(int[] pos)
	{
	}

	public void AddCommandMoveRoute(int[] pos, int rapid, int offset)
	{
	}

	private void InsertCommandMoveRoute(int[] pos, int index)
	{
	}

	public void AddCommandGoUpperFloor(int x, int y, int floor)
	{
	}

	public void AddCommandGoDownFloor(int x, int y, int floor)
	{
	}

	public void AddCommandGoUpMiniStair()
	{
	}

	public void AddCommandGoDownMiniStair()
	{
	}

	public void AddCommandGoUpEscalator(int x, int y, int floor)
	{
	}

	public void AddCommandGoDownEscalator(int x, int y, int floor)
	{
	}

	public void AddCommandGoUpElevator(int x, int y, int floor)
	{
	}

	public void AddCommandGoDownElevator(int x, int y, int floor)
	{
	}

	public void AddCommandRemove()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation)
	{
	}

	public void InsertCommandWait(int wait, bool stopAnimation)
	{
	}

	public void AddCommandRotate(int dir)
	{
	}

	public void InsertCommandRotate(int dir)
	{
	}

	public void AddCommandFukidashi(int imgId)
	{
	}

	public void AddCommandVisitAction()
	{
	}

	private void AddCommandLaunch()
	{
	}

	public void AddCommandAction()
	{
	}

	public void AddMoveCommand(int x1, int y1, int x2, int y2, int rapid, bool side)
	{
	}

	public void AddCommandFloorChange(int floor)
	{
	}

	public void InsertCommandFloorChange(int floor)
	{
	}

	public void AddCommandQueue(int time)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandReturn(int reason)
	{
	}

	private bool ScrMoveRoute(int[] scr)
	{
		return false;
	}

	private bool ScrMove(int[] scr)
	{
		return false;
	}

	private bool ScrMoveStep(int[] scr)
	{
		return false;
	}

	private bool ScrGoUpperFloor(int[] scr)
	{
		return false;
	}

	private bool ScrGoDownFloor(int[] scr)
	{
		return false;
	}

	private bool ScrChangeFloor(int[] scr)
	{
		return false;
	}

	private bool ScrChangeState(int[] scr)
	{
		return false;
	}

	private bool ScrWait(int[] scr)
	{
		return false;
	}

	private bool ScrRotate(int[] scr)
	{
		return false;
	}

	private bool ScrAction(int[] scr)
	{
		return false;
	}

	private bool ScrFukidashi(int[] scr)
	{
		return false;
	}

	private bool ScrFlagOn(int[] scr)
	{
		return false;
	}

	private bool ScrQueue(int[] scr)
	{
		return false;
	}

	private bool ScrVisitAction(int[] scr)
	{
		return false;
	}

	private int GetReturnReason()
	{
		return 0;
	}

	public void Return(MapChip currentChip, int reason)
	{
	}

	private void ShowReturnReasonFukidashi(int reason)
	{
	}

	private void giveupGoStair()
	{
	}

	private bool ScrGoUpMiniStair(int[] scr)
	{
		return false;
	}

	private bool ScrGoDownMiniStair(int[] scr)
	{
		return false;
	}

	private bool ScrLaunch(int[] scr)
	{
		return false;
	}

	private bool ScrGoUpEscalator(int[] scr)
	{
		return false;
	}

	private bool ScrGoDownEscalator(int[] scr)
	{
		return false;
	}

	private bool ScrGoUpElevator(int[] scr)
	{
		return false;
	}

	private bool ScrGoDownElevator(int[] scr)
	{
		return false;
	}

	private bool ScrReturn(int[] scr)
	{
		return false;
	}

	private bool Script()
	{
		return false;
	}
}
