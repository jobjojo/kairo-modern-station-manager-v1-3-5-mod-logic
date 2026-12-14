using System;
using System.Collections.Generic;
using data;
using ext.util;
using java.io;
using java.util;
using kairo.unity.util;
using main;

namespace game;

public class Map
{
	private delegate bool CheckMapChipMethod(MapChip chip);

	private static AppData apdat_;

	public const int STEP_X = 30;

	public const int STEP_Y = 15;

	public const int SIZE_W = 60;

	public const int SIZE_H = 29;

	public static readonly int[][] DIRECT;

	public const int TYPE_STATION = 0;

	public const int TYPE_ENTRANCE = 1;

	public const int TYPE_BACKGROUND = 2;

	public int type_;

	private static readonly int[] MAP_RESOURCES;

	public const int FloorMax = 5;

	public const int FloorStateClose = 0;

	public const int FloorStateExpandable = 1;

	public const int FloorStateOpen = 2;

	public const int EMPTY_CHIP = 0;

	public const int BALLAST_CHIP = 1;

	public const int RAIL_CHIP = 2;

	public const int PLATFORM_CHIP = 3;

	public const int FLOOR_CHIP = 9;

	public const int GROUND_CHIP = 10;

	public const int METRO_PLATFORM_CHIP = 11;

	public const int METRO_RAIL_CHIP = 12;

	public const int RAIL_SPACE_CHIP = 29;

	public const int CROSSING_CHIP = 42;

	public const int ATRIUM_CHIP = 51;

	public const int HELP_WAY_CHIP = 54;

	public const int MINI_CROSSING_GATE_CHIP = 56;

	public const int CROSSING_SIGNAL_CHIP = 57;

	public const int FENCE_2F_CHIP = 58;

	public const int MINI_STAIR_CHIP = 59;

	public const int PLATFORM_NO_CHIP = 60;

	public const int METRO_RAIL_SPACE_CHIP = 61;

	public const int UNDERGROUND_CHIP = 62;

	public const int ENTRANCE_AREA_CHIP = 63;

	public const int MINI_STAIR_FRONT_CHIP = 64;

	public const int ENTER_AUTO_WICKET_CHIP = 109;

	public const int ENTER_WICKET_CHIP = 110;

	public const int TICKET_MACHINE_CHIP = 111;

	public const int TOILET_CHIP = 114;

	public const int WAITING_ROOM_CHIP = 120;

	public const int EVENT_CORNER_CHIP = 172;

	public const int EXIT_WICKET_CHIP = 201;

	public const int EXIT_AUTO_WICKET_CHIP = 204;

	public const int EXPAND_CONSTRUCT_CHIP = 307;

	public const int TENANT_WANTED_4_CHIP = 401;

	public const int TENANT_WANTED_16_CHIP = 402;

	private const int MAP_MARGIN = 27;

	public const int EXPAND_CONSTRUCT_TYPE_ADD = 0;

	public const int EXPAND_CONSTRUCT_TYPE_EXPAND = 1;

	public const int EXPAND_CONSTRUCT_FRAME = 2000;

	public static int floorHeight_;

	public int dataId_;

	public int mapId_;

	public int backgroundLevel_;

	public int[] entranceLevels_;

	public Floor[] floor_;

	private int[] floorStates_;

	public Vector<Building> buildings_;

	public Vector<Human> allHumans_;

	public Vector<Area> expandableAreas_;

	public Vector<ExpandableArea> floorAreas_;

	private Rect stationRect_;

	public MapChip[] linkChips_;

	private int offsetXi_;

	private int offsetYi_;

	private Vector<EntranceInfo> entranceInfos_;

	public Vector<Elevator> elevators_;

	public Vector<ConstructArea> constructAreas_;

	private int[] attributes_;

	public int viewX_;

	public int viewY_;

	public int viewW_;

	public int viewH_;

	private int sortDepth_;

	private bool init_;

	private Astar astar_;

	public Vector<Building> enterWickets_;

	public Vector<Building> exitWickets_;

	public Vector<Building> ticketMachines_;

	public Vector<Building> lowerStairBuildings_;

	public Vector<Building> upperStairBuildings_;

	public Vector<Building> facilities_;

	public Vector<Building> invalidBuildings_;

	public Vector<Land> lands_;

	public Vector<MapChip> stairUpChips_;

	public Vector<MapChip> stairDownChips_;

	public Vector<Stair> stairs_;

	public Vector<MapChip> humanAppearChips_;

	public Vector<MapChip> homeChips_;

	public Vector<MapChip> miniStairChips_;

	private Vector<MapChip> trainAppearChips_;

	private Vector<MapChip> helpWayChips_;

	public Vector<RailLine> railLines_;

	public Vector<Platform> platforms_;

	private Dictionary<int, Vector<Land>> landRouteCache_;

	public Vector<Building> updatesFareRangeBuildings_;

	private Vector<Vector<Vector<Land>>> linkedLandsVectors_;

	private int[] getViewRange_tmp;

	private int[] getCellLocation_tmp;

	private static Vector<Land> landRoute_tmp;

	private static Queue<Land> landQueue_tmp;

	private static FastVector<Land> shuffledLands_tmp;

	private int DEPTH_INTERVAL;

	private int depth;

	private static int[] tmpAreaCenter_;

	private static Vector<Building> aroundBuildings_tmp;

	private static Vector<MapChip> aroundMapChips_tmp;

	static Map()
	{
	}

	public Map()
	{
	}

	public Map(int type, int mapId, int dataId = -1)
	{
	}

	private void _Init()
	{
	}

	public void NewGameInit()
	{
	}

	public void NewGameSetup()
	{
	}

	public static Map Create(int mapDataId)
	{
		return null;
	}

	public static void CombineEntrance(Map map, int entranceIndex, int level, MapChip stationLinkChip, bool destruct = true, bool update = true)
	{
	}

	private static MapGroup GetEntranceGroup(int mapDataId, int index)
	{
		return null;
	}

	private static MapGroup[] GetBackgroundGroups(int mapDataId)
	{
		return null;
	}

	private static Map CreateEntranceMap(MapGroup entranceGroup, int level)
	{
		return null;
	}

	private static Map[] CreateBackgroundMaps(MapGroup[] backgroundGroups, int level)
	{
		return null;
	}

	private static Map Create(int type, int mapId, int mapDataId = -1)
	{
		return null;
	}

	public void Setup()
	{
	}

	private void LinkTicketMachinesToWickets(EntranceInfo info)
	{
	}

	private Vector<Building> SearchBuilding(MapChip[] mapchips, Func<MapChip, bool> predicate)
	{
		return null;
	}

	public Vector<MapChip> MakeMapChipVector(Func<MapChip, bool> predicate)
	{
		return null;
	}

	public void RegisterStair(Building stair)
	{
	}

	public void UnregisterStair(Building stair)
	{
	}

	public void RegisterElevator(int floor, int xi, int yi)
	{
	}

	public void UnregisterElevator(Elevator elevator)
	{
	}

	public void UpdateElevators()
	{
	}

	public void OnElevatorArrived(Elevator elevator)
	{
	}

	public Elevator GetElevator(int floor, int xi, int yi)
	{
		return null;
	}

	public void OnElevatorClosed(Elevator elevator)
	{
	}

	public int GetElevatorFloorMax(Elevator elevator)
	{
		return 0;
	}

	public int GetElevatorFloorMin(Elevator elevator)
	{
		return 0;
	}

	private Vector<Area> SearchAreas(CheckMapChipMethod checkMethod)
	{
		return null;
	}

	public void UpdateLand()
	{
	}

	private void VisitNeighbors(MapChip chip, int floor, int xi, int yi)
	{
	}

	public void UpdateLandLink()
	{
	}

	public void LoadMap(byte[] source)
	{
	}

	public void Combine(Map map, int offXi, int offYi, int excludeModelFlag = 0, bool destruct = false, bool update = true)
	{
	}

	private void ClearCache()
	{
	}

	public void AddSize(int w, int h)
	{
	}

	public void Replace(int srcOffX, int srcOffY, int dstOffX, int dstOffY)
	{
	}

	public void UpdateViewRange()
	{
	}

	private int[] GetViewRange(int l, int t, int r, int b)
	{
		return null;
	}

	public MapChip Build(int buildId, int floor, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip Build(int buildId, int floor, int xi, int yi, bool skipConstruction, int frame, bool replace = false, bool update = true)
	{
		return null;
	}

	public void Destruct(int floor, int xi, int yi, int excludeModelFlag = 0, bool update = true, bool replace = false)
	{
	}

	public void Destruct(int floor, int xi, int yi, int width, int height, int excludeModelFlag = 0, bool update = true)
	{
	}

	public void Destruct(MapChip chip, bool update, bool replace)
	{
	}

	public void Destruct(MapChip chip, bool notEmpty, bool update, bool replace)
	{
	}

	public void DestructStair(MapChip parentChip, bool replace)
	{
	}

	public void DestructElevator(MapChip parentChip)
	{
	}

	public static int[] GetUpFloorStairOffset(ChipModel model, int dir)
	{
		return null;
	}

	public static int GetFloorHeight(int floor)
	{
		return 0;
	}

	public MapChip[][] GetMapChips(int floor)
	{
		return null;
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetWidthNum(int floor)
	{
		return 0;
	}

	public int GetMaxWidthNum()
	{
		return 0;
	}

	public int GetMaxheightNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public int GetHeightNum(int floor)
	{
		return 0;
	}

	public bool CheckLot(int xi, int yi)
	{
		return false;
	}

	public bool CheckLot(int floorNo, int xi, int yi)
	{
		return false;
	}

	public bool CheckDataRange(int floor, int xi, int yi)
	{
		return false;
	}

	public MapChip GetMapChipAt(int floor, int xi, int yi)
	{
		return null;
	}

	public MapChip GetMapChip(int floor, float x, float y)
	{
		return null;
	}

	public MapChip GetMapChip(int floor, float x, float y, bool parent)
	{
		return null;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public Vector<Node> SearchRoute(int floor, int fromXi, int fromYi, int toXi, int toYi)
	{
		return null;
	}

	public Vector<int[]> MoveStart(int floor, int startX, int startY, int goalX, int goalY, int dir, int offset, int chipOfX, int chipOfY)
	{
		return null;
	}

	public Vector<Land> SearchLandRoute(int start, int goal)
	{
		return null;
	}

	public Vector<Land> SearchLandRoute(int start, int goal, bool excludesHelpWay)
	{
		return null;
	}

	public void ClearLandRouteCache()
	{
	}

	public Vector<StairNode> SearchStairRoute(Vector<Land> landRoute)
	{
		return null;
	}

	private void VisitMapChip(MapChip chip)
	{
	}

	public void UpdateMapChipDepth()
	{
	}

	public void UpdateMapChipDepth2()
	{
	}

	public RailLine GetRailLine(int floor, int x, int y)
	{
		return null;
	}

	public RailLine GetRailLine(int floor, int yi)
	{
		return null;
	}

	public RailLine GetRailLine(Platform platform)
	{
		return null;
	}

	public Platform GetPlatformAdjoined(RailLine railLine)
	{
		return null;
	}

	public Platform GetPlatform(MapChip chip)
	{
		return null;
	}

	public Platform GetPlatform(int floor, int xi, int yi)
	{
		return null;
	}

	public Platform GetPlatform(int platformNo)
	{
		return null;
	}

	public Platform GetPlatform(int areaId, int floor)
	{
		return null;
	}

	public Platform GetPlatformByRoute(int route)
	{
		return null;
	}

	public void Resize(int width, int height, bool shouldUpdateLot = true)
	{
	}

	public void ResizeFloor(int floor, int width, int height)
	{
	}

	public void ChangeFloorHeight(int height)
	{
	}

	public void AddFloor(int width, int height)
	{
	}

	public void RemoveFloor(int floor)
	{
	}

	public void ExpandArea(ExpandableArea area, int dir)
	{
	}

	public void ExpandAreaEnd(ConstructArea constructArea)
	{
	}

	public Vector<Building> SearchBuilding(int floor, Func<MapChip, bool> predicate)
	{
		return null;
	}

	public MapChip SearchMapChip(int floor, Func<MapChip, bool> predicate, Rect rect = null)
	{
		return null;
	}

	public RailLine LayRailway(int floor, int yi)
	{
		return null;
	}

	public ConstructArea AddPlatform(int areaId, int floor, int xi, int yi, int width, int height, int dir)
	{
		return null;
	}

	private void BuildPlatformMapChips(int floor, int xi, int yi, int width, int height, int dir, int modelId)
	{
	}

	private void ExecAddAreaEndEvent(int floor)
	{
	}

	public void AddPlatformEnd(ConstructArea area)
	{
	}

	public void AddEntrance(int floor, Rect rect)
	{
	}

	public void LevelBackgroundUp()
	{
	}

	public void ChangeBackground(int level)
	{
	}

	public void LevelEntranceUp()
	{
	}

	private bool IsEntranceOpen(int index)
	{
		return false;
	}

	public void ChangeEntrance(int index, int level)
	{
	}

	private void RegisterMiniStair(Building stair)
	{
	}

	public void SetupTrainAppearChip()
	{
	}

	public void AddTrainAppearChip(RailLine line)
	{
	}

	public MapChip SearchTrainAppearChip(Platform platform)
	{
		return null;
	}

	private void ChangeMapChipFrames(int floor, Rect rect, int frame)
	{
	}

	private void ChangeMapChipModels(int floor, int xi, int yi, int width, int height, int modelId, int frame)
	{
	}

	private void ChangeMapChipModels(int floor, Rect rect, int modelId, int frame)
	{
	}

	private void MapChipsViewFlagOff(int floor, int xi, int yi, int width, int height, int flag)
	{
	}

	private void MapChipsViewFlagOff(int floor, Rect rect, int flag)
	{
	}

	private ConstructArea AddExpandConstruct(int type, int areaType, int areaId, int floor, int dir, Rect rect, ExpandableArea expandableArea = null)
	{
		return null;
	}

	public ConstructArea AddFloorArea(int areaId, int floor)
	{
		return null;
	}

	private int GetPlatformChipModelId(int floor)
	{
		return 0;
	}

	private ChipModel GetGroundChipModel(int floor, int xi, int yi)
	{
		return null;
	}

	private void FillFrontSpace(int floor, Rect areaRect)
	{
	}

	private void FillBackSpace(int floor, Rect areaRect)
	{
	}

	private void RemoveExpandableArea(int areaId, int floor)
	{
	}

	private void AddFloorAreaEnd(ConstructArea area)
	{
	}

	public void UpdateExpandConstruct()
	{
	}

	public void CompleteExpandConstruct(int areaType, int floor, int areaId, int dir)
	{
	}

	private void CompleteExpandConstruct(ConstructArea area)
	{
	}

	public ConstructArea SearchConstructArea(int areaType, int floor, int areaId, int dir)
	{
		return null;
	}

	public void openExpandableArea(int areaId, int floor)
	{
	}

	public Area SearchExpandableArea(int areaId, int floor)
	{
		return null;
	}

	public Platform SearchPlatform(int floor, int areaId)
	{
		return null;
	}

	public Platform LookUpPlatformInExpandableRect(MapChip chip)
	{
		return null;
	}

	public ExpandableArea LookUpFloorAreaInExpandableRect(MapChip chip)
	{
		return null;
	}

	public ExpandableArea SearchFloorArea(int floor, int areaId)
	{
		return null;
	}

	public void OpenFloor(int floor)
	{
	}

	public int GetAddableAreaNum(int floor)
	{
		return 0;
	}

	public int GetAddableAreaNum()
	{
		return 0;
	}

	public int GetExpandablePlatformNum(int floor)
	{
		return 0;
	}

	public int GetExpandableFloorAreaNum(int floor)
	{
		return 0;
	}

	public int GetExpandableAreaNum(int floor)
	{
		return 0;
	}

	public int GetExpandableAreaNum()
	{
		return 0;
	}

	public int[] GetAreaCenter(int floor, Rect rect)
	{
		return null;
	}

	public void FillMapChip(int modelId, int frame, int floor, int xi, int yi, int width, int height, int excludeModelId = -1, int excludeType = -1)
	{
	}

	public void FillMapChipStep(int modelId, int frame, int floor, int xi, int yi, int width, int height, int stepX, int stepY, int excludeModelId = -1, int excludeType = -1)
	{
	}

	public void SetMapChip(int modelId, int frame, int floor, int xi, int yi)
	{
	}

	public void CopyMapChip(int floor, Rect src, Rect dst, bool building = true, params int[] excludeModelTypes)
	{
	}

	public void ViewFlagOn(int floor, Rect rect, int bits, params int[] modelIds)
	{
	}

	public void ViewFlagOff(int floor, Rect rect, int bits, params int[] modelIds)
	{
	}

	public void PreviewExpandPlatform(int areaId, int floor, int dir)
	{
	}

	public void ClearOverwrite(int floor)
	{
	}

	public void ReregisterNodeArray(int floor)
	{
	}

	private void ReregisterAllNodeArray()
	{
	}

	public bool IsInit()
	{
		return false;
	}

	public int GetFloorsMaxNum()
	{
		return 0;
	}

	public int GetGroundFloorIndex()
	{
		return 0;
	}

	public int GetFloorState(int floor)
	{
		return 0;
	}

	public MapChip GetNeighborChip(MapChip chip, int dir)
	{
		return null;
	}

	public MapChip GetNeighborChip(MapChip chip, int dx, int dy)
	{
		return null;
	}

	public bool IsExpandedArea(int areaId, int floor)
	{
		return false;
	}

	public bool IsExpandableArea(int areaId, int floor)
	{
		return false;
	}

	private void UpdateHelpWays()
	{
	}

	public bool IsUnderground(int floor)
	{
		return false;
	}

	public int GetRailModelId(int floor)
	{
		return 0;
	}

	public int GetRailSpaceModelId(int floor)
	{
		return 0;
	}

	public Land SearchLand(int landId)
	{
		return null;
	}

	public bool IsFirstArea(Area area)
	{
		return false;
	}

	public bool IsLastArea(Area area)
	{
		return false;
	}

	public bool IsLastPlatformArea(Area area)
	{
		return false;
	}

	public Vector<Platform> GetConnectedPlatforms(MapChip chip)
	{
		return null;
	}

	public Vector<Building> GetConnectedFacilities(MapChip chip)
	{
		return null;
	}

	public Vector<Building> GetConnectedExitWickets(MapChip chip)
	{
		return null;
	}

	private bool SearchLandRoute(MapChip c, Platform p)
	{
		return false;
	}

	private bool SearchLandRoute(MapChip c, Building b)
	{
		return false;
	}

	public MapData GetMapData()
	{
		return null;
	}

	public int GetFloorsNum()
	{
		return 0;
	}

	private int GetConstructAreaNum(int areaType, int type)
	{
		return 0;
	}

	public int GetAddablePlatformNum()
	{
		return 0;
	}

	public int GetAddAreaCost()
	{
		return 0;
	}

	public int GetExpandCost()
	{
		return 0;
	}

	public int GetAddFloorCost()
	{
		return 0;
	}

	public void UpdateBuildingFare()
	{
	}

	public Vector<int[]> UpdateFareRange()
	{
		return null;
	}

	public void AddUpdatesFareRangeBuilding(Building building)
	{
	}

	public int TotalCustomers()
	{
		return 0;
	}

	public int GetFloorChipFrame(int floor)
	{
		return 0;
	}

	public int GetEntranceNum()
	{
		return 0;
	}

	public void SubBuildingsItemTime(int time)
	{
	}

	public bool IsFloorAdded(int floor)
	{
		return false;
	}

	public int GetFloorAddCount()
	{
		return 0;
	}

	public int AverageQuality()
	{
		return 0;
	}

	public int GetAddAreaCount()
	{
		return 0;
	}

	public int GetAddPlatformCount()
	{
		return 0;
	}

	public int GetAddFloorAreaCount()
	{
		return 0;
	}

	public int GetExpandCount()
	{
		return 0;
	}

	public int[][] GetRouteAffiniies(int platformNo)
	{
		return null;
	}

	public int GetRoutesNum()
	{
		return 0;
	}

	public Vector<Building> GetAroundBuildings(int floor, int xi, int yi, int width, int height, int range, bool facilityOnly, int landId = -1, Vector<Building> targets = null)
	{
		return null;
	}

	public Vector<MapChip> GetAroundMapChips(int floor, int xi, int yi, int width, int height, int range, int landId = -1)
	{
		return null;
	}

	private void VisitAroundBuilding(int floor, int xi, int yi, bool facilityOnly, Vector<Building> targets = null)
	{
	}

	public int GetAttributeValue(int attribute)
	{
		return 0;
	}

	public void UpdateAroundParam(Building building)
	{
	}

	public Area GetYoungestAddableArea()
	{
		return null;
	}

	public Human SearchVip()
	{
		return null;
	}

	public static bool IsGoodLocation(MapChip chip, ChipModel model)
	{
		return false;
	}

	public void UpdateInfo(int floor)
	{
	}

	public int GetFloorLabelFrame(int floor)
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Load(StringArrayStream sa)
	{
	}
}
