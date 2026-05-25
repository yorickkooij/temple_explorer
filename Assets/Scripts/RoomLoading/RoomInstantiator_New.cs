using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;

public class RoomInstantiator_New : MonoBehaviour
{
    public List<Connection> connections = new List<Connection>();
    public Rect roomPosition;
    public Tilemap tileMap;
    public int depth = 0;
    public int penalty = 0;
    private static int nextId = 1;
    public int id;
    public int getGepth {
        get { return depth; }
    }
        public List<Connection> GetConnections(Direction direction, bool onlyNotConnected) {
        List<Connection> result = new List<Connection>();
        foreach(Connection c in connections)
            if((!onlyNotConnected || !c.connected) && (direction == Direction.Undefined || c.direction == direction))
                result.Add(c);
        return result;
    }
    private void Awake() {
        id = nextId;
        nextId++;
    }
    static bool RectOverlapsRect (Rect rA, Rect rB) {
        return (rA.x < rB.x+rB.width && rA.x+rA.width > rB.x && rA.y < rB.y+rB.height && rA.y+rA.height > rB.y);
    }
    static bool RectTouchesRect (Rect rA, Rect rB) {
        return ((rA.x == rB.x+rB.width || rA.x+rA.width == rB.x) || (rA.y == rB.y+rB.height || rA.y+rA.height == rB.y));
    }

    public bool ConnectTo(RoomInstantiator_New other, List<RoomInstantiator_New> allRooms) {
        IOrderedEnumerable<Connection> ownConnections = this.GetConnections(Direction.Undefined, true).OrderBy(x => Random.value);
        foreach(Connection ownC in ownConnections) {
            IOrderedEnumerable<Connection> otherConnections = other.GetConnections(opposite(ownC.direction), true).OrderBy(x => Random.value);
            foreach(Connection othC in otherConnections) {
                Vector3 difference = ownC.anchorPoint.transform.position - othC.anchorPoint.transform.position;
                if(difference!=Vector3.zero){
                    Vector3 newPosition = gameObject.transform.position - difference;
                    gameObject.transform.position = newPosition;
                    Physics2D.SyncTransforms();
                }
                // Check for overlap
                List<RoomInstantiator_New> touchingRooms = new List<RoomInstantiator_New>();
                var overlap = false;
                foreach(RoomInstantiator_New check in allRooms) {
                    Vector3 offset = check.transform.position - gameObject.transform.position;
                    Rect movedRect = check.roomPosition;
                    movedRect.x += offset.x; movedRect.y += offset.y;
                    if(RectOverlapsRect(roomPosition, movedRect)) {
                        overlap = true;
                        break;
                    } else if(RectTouchesRect(roomPosition, movedRect)) {
                        touchingRooms.Add(check);
                    }
                }
                if(!overlap) {
                    this.depth = other.getGepth + 1;
                    ownC.SetConnected();
                    clearTiles(ownC);
                    othC.SetConnected();
                    other.clearTiles(othC);
                    FindMissingConnections(touchingRooms);
                    return true;
                }
            }
        }
        other.penalty++;
        return false;
    }
        public void FindMissingConnections(List<RoomInstantiator_New> candidates) {
        foreach(Connection ownConnection in GetConnections(Direction.Undefined, true)) {
            foreach(RoomInstantiator_New otherRoom in candidates) {
                foreach(Connection otherConnection in otherRoom.GetConnections(ownConnection.GetOppositeDirection(), true)) {
                    if (ownConnection.anchorPoint.position == otherConnection.anchorPoint.position) {
                        otherConnection.SetConnected();
                        otherRoom.clearTiles(otherConnection);
                        ownConnection.SetConnected();
                        clearTiles(ownConnection);
                    }
                }
            }
        }
    }
    public void GenerateObjects() {
        foreach(IObjectGenerator generator in GetComponentsInChildren<IObjectGenerator>()) {
            generator.Generate();
        }
    }

    private void clearTiles(Connection c) {
        List<TileChangeData> tileChanges = new List<TileChangeData>();
        for(int y = c.position.y; y <= c.position.y + c.dimensions.y; y++)
            for(int x = c.position.x; x <= c.position.x + c.dimensions.x; x++)
                tileChanges.Add(new TileChangeData(new Vector3Int(x, y, 0), null, Color.white, Matrix4x4.identity));
        tileMap.SetTiles(tileChanges.ToArray(), true);
    }

    private Color GizmosColor = new Color(0.3f, 1f, 0.3f, 0.4f);
    void OnDrawGizmos()
    {
        Gizmos.color = GizmosColor;
        foreach(Connection c in connections) {
            Vector3 one = tileMap.GetCellCenterWorld(new Vector3Int(c.position.x, c.position.y, 0));
            Vector3 two = tileMap.GetCellCenterWorld(new Vector3Int(c.position.x + c.dimensions.x, c.position.y + c.dimensions.y, 0));
            Gizmos.DrawWireCube((one + two) /2,
                Vector3.Scale(tileMap.cellSize, new Vector3(1 + c.dimensions.x, 1 + c.dimensions.y, 1)));
        }
        Gizmos.DrawWireCube(roomPosition.center, roomPosition.size);
    }

    private Direction opposite (Direction from) {
        switch(from) {
            case(Direction.East) : return Direction.West;
            case(Direction.West) : return Direction.East;
            case(Direction.North) : return Direction.South;
            case(Direction.South) : return Direction.North;
            default : return Direction.Undefined;
        }
    }
}

[System.Serializable]
public class Connection {
    public Vector2Int position;
    public Vector2Int dimensions;
    public Direction direction;
    public RoomInstantiator_New room;
    public Transform anchorPoint;
    public bool connected = false;
    public bool IsConnected() { return connected; }
    public void SetConnected() {
        this.connected = true;
    }
    public Direction GetOppositeDirection() {
        return (direction == Direction.Undefined) ?
        Direction.Undefined : (Direction)((int)direction + 2 % 4);
    }
}

public enum Direction {
    Undefined = 0,
    North = 1,
    East = 2,
    South = 3,
    West = 4
}