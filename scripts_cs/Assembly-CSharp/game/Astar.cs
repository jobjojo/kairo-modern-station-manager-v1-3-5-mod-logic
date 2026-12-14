using System.Collections.Generic;
using java.lang;
using java.util;
using util;

namespace game;

public class Astar
{
	public static Vector2D[] NODE_DIRECTIONS;

	private static int DIR_RIGHT;

	private static int DIR_LEFT;

	private static int DIR_UP;

	private static int DIR_DOWN;

	private static int DIR_UPPER_RIGHT;

	private static int DIR_LOWER_RIGHT;

	private static int DIR_LOWER_LEFT;

	private static int DIR_UPPER_LEFT;

	public static int FLAG_GOAL_IS_DESK;

	public static int FLAG_GOAL_IS_EQUIP;

	public static int FLAG_GOAL_IS_STAFF;

	private Map map_;

	private Node current_;

	private Dictionary<JInteger, Node[]> nodes_;

	private Vector<Node> route_;

	private Vector<Node> openList_;

	private Vector<Node> closeList_;

	private static Vector<Node> temp_;

	private Dictionary<long, Vector<Node>> cache_;

	public Astar(Map map)
	{
	}

	public void AddNodeArray(int floor)
	{
	}

	public void RemoveNodeArray(int floor)
	{
	}

	public Vector<Node> SearchRoute(int floor, int startX, int startY, int goalX, int goalY)
	{
		return null;
	}

	private Vector<Node> _searchRoute(int floor, int startX, int startY, int goalX, int goalY)
	{
		return null;
	}

	private void ConnectNeighbors(int floor)
	{
	}

	private void AddNeighbor(int floor, int nodeX, int nodeY)
	{
	}

	public Node GetNode(int floor, int xi, int yi)
	{
		return null;
	}

	public void ClearCache()
	{
	}
}
