using System.Collections.Generic;
using System.Linq;

namespace Rivals;

public class RivalsTask
{
	private static readonly Point[] PossibleDirections =
		{ new Point(0, 1), new Point(0, -1), new Point(1, 0), new Point(-1, 0) };
	public static IEnumerable<OwnedLocation> AssignOwners(Map map)
	{
		var chests = map.Chests.ToHashSet();
		var ownedPoints = new Dictionary<Point, OwnedLocation>();
		var queue = new Queue<Point>();
		for (var i = 0; i < map.Players.Length; i++)
		{
			ownedPoints.Add(map.Players[i], new OwnedLocation(i, map.Players[i], 0));
			yield return ownedPoints[map.Players[i]];
			queue.Enqueue(map.Players[i]);
		}

		while (queue.Count > 0)
		{
			var point = queue.Dequeue();
			foreach (var direction in PossibleDirections)
			{
				var newPoint = point + direction;
				if (ownedPoints.ContainsKey(newPoint) || !map.InBounds(newPoint) || map.Maze[newPoint.X, newPoint.Y] == MapCell.Wall)
					continue;
				ownedPoints.Add(newPoint, new OwnedLocation(ownedPoints[point].Owner, newPoint, ownedPoints[point].Distance + 1));
				yield return ownedPoints[newPoint];
				if (!chests.Contains(newPoint))
					queue.Enqueue(newPoint);
			}
		}
	}
}