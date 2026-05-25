using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum RoomConnection {
    leftTop,
    rightTop,
    leftBottom,
    rightBottom
}
public class RoomInstantiator : MonoBehaviour
{
    private static readonly RoomConnection[] eachConnection = {RoomConnection.leftTop, RoomConnection.rightTop, RoomConnection.leftBottom, RoomConnection.rightBottom};
    public List<RoomConnection> connections = new List<RoomConnection>();
    public CircleCollider2D leftTopAnchorPoint, rightTopAnchorPoint, leftBottomAnchorPoint, rightBottomAnchorPoint;
    public BoxCollider2D leftTopArea, rightTopArea, leftBottomArea, rightBottomArea;

    public GameObject leftTopTrigger, rightTopTrigger, leftBottomTrigger, rightBottomTrigger;
    public Tilemap geometry;
    public CircleCollider2D getAnchorPoint(RoomConnection connection) {
        switch(connection) {
            case RoomConnection.leftTop: return leftTopAnchorPoint;
            case RoomConnection.leftBottom: return leftBottomAnchorPoint;
            case RoomConnection.rightTop: return rightTopAnchorPoint;
            case RoomConnection.rightBottom: return rightBottomAnchorPoint;
            default: return null;
        }
    }
    public BoxCollider2D getEntranceArea(RoomConnection connection) {
        switch(connection) {
            case RoomConnection.leftTop: return leftTopArea;
            case RoomConnection.leftBottom: return leftBottomArea;
            case RoomConnection.rightTop: return rightTopArea;
            case RoomConnection.rightBottom: return rightBottomArea;
            default: return null;
        }
    }
    public GameObject getEntranceTrigger(RoomConnection connection) {
        switch(connection) {
            case RoomConnection.leftTop: return leftTopTrigger;
            case RoomConnection.leftBottom: return leftBottomTrigger;
            case RoomConnection.rightTop: return rightTopTrigger;
            case RoomConnection.rightBottom: return rightBottomTrigger;
            default: return null;
        }
    }

    public void ConnectTo(RoomInstantiator other, RoomConnection foreignAnchorPoint, RoomConnection ownAnchor) {
        Vector3 difference = getAnchorPoint(ownAnchor).transform.position - other.getAnchorPoint(foreignAnchorPoint).transform.position;
        Vector3 newPosition = gameObject.transform.position - difference;
        if(difference!=Vector3.zero){
            gameObject.transform.position = newPosition;
            Physics2D.SyncTransforms();
        }
        connections.Add(ownAnchor);
        other.connections.Add(foreignAnchorPoint);
    }
    public void FindMissingConnections() {
        foreach(RoomConnection c in eachConnection){
            if(connections.Contains(c)) continue; // Don't do the collision logic if the connection exists already.
            Collider2D[] results = new Collider2D[1];
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(LayerMask.GetMask("AnchorPoint"));
            CircleCollider2D anchor = getAnchorPoint(c);
            anchor.Overlap(filter, results);
            if(results[0]!=null && results[0]!=anchor){
                AnchorPoint other = results[0].GetComponent<AnchorPoint>();
                ConnectTo(other.room, other.roomPosition, c);
            }
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        FindMissingConnections();
        foreach(RoomConnection c in eachConnection){
            if(connections.Contains(c)) clearTiles(c);
            else getEntranceTrigger(c).SetActive(false);
        }
    }

    private void clearTiles(RoomConnection area) {
        Bounds bounds = getEntranceArea(area).bounds;
        var topLeftBox = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, 0);
        var botRightBox = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, 0);
        Vector3Int topLeftTiles = this.geometry.WorldToCell(topLeftBox);
        Vector3Int botRightTiles = this.geometry.WorldToCell(botRightBox);
        for(int y = topLeftTiles.y; y <=botRightTiles.y; y++)
            for(int x = topLeftTiles.x; x <= botRightTiles.x; x++)
                geometry.SetTile(new Vector3Int(x, y, 0), null);
    }
}
