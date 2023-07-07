using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileWall : MonoBehaviour, ITileGenerator
{
    [Header("Destination Tilemap")]
    public Tilemap target;

    [Header("Tile Type")]
    public TileBase rowType, rowAlternate, between, aboveRow;
    public TileBase[] brickTypes;

    [Header("Positioning")]
    public Vector2Int from, dimensions;

    [Header("Chance")]
    public int minBreakLength = 2, maxBreakLength = 5;
    public float topRowChance = 0.25f, alternateChance = 0.25f, row2BlockChance = 0.1f;
    public bool useTilemap => false;
    private static Color white = Color.white;
    private static Matrix4x4 identity = Matrix4x4.identity;

    public void Build(List<TileChangeData> changes, Vector3Int offset) {
        // Random settings
        int nextpillar = from.x + Random.Range(0, maxBreakLength);
        bool topRow = Random.Range(0f, 1f) < topRowChance;
        TileBase currentWall = brickTypes[Random.Range(0, brickTypes.Length-1)];

        for(int x = from.x; x <= from.x + dimensions.x; x++) {
            for(int y = from.y; y <= from.y + dimensions.y; y++) {
                TileBase next;
                // Bottom Row
                if (y == from.y) next = x == nextpillar ? (Random.Range(0f, 1f) < alternateChance ? rowAlternate : rowType) : rowType;
                // Random extra row block
                else if (y == from.y + 1 && x != nextpillar) next = Random.Range(0f, 1f) < row2BlockChance ? rowType : currentWall;
                // Top Row
                else if(y == from.y + dimensions.y) {
                    if(x == nextpillar) next = Random.Range(0f, 1f) < alternateChance ? rowAlternate : rowType;
                    else if(topRow) next = aboveRow;
                    else next = currentWall;
                }
                else next = x == nextpillar ? between : currentWall;
                Vector3Int pos = new Vector3Int(x + offset.x, y + offset.y, -1);
                changes.Add(new TileChangeData(pos, next, white, identity));
            }
            // Choose new wall and next pillar
            if(x == nextpillar) {
                currentWall = brickTypes[Random.Range(0, brickTypes.Length-1)];
                topRow = Random.Range(0f, 1f) < topRowChance;
                nextpillar += Random.Range(minBreakLength, maxBreakLength) + 1;
            }
        }
        //target.SetTiles(positions.ToArray(), tiles.ToArray());
        gameObject.SetActive(false);
    }
    public void Build(List<TileChangeData> changes, Tilemap destination){
        throw new System.NotImplementedException();
    }

    private Color GizmosColor = new Color(1f, 0.3f, 0.3f, 0.4f);
    void OnDrawGizmos()
    {
        Gizmos.color = GizmosColor;
        Vector3 one = target.GetCellCenterWorld(new Vector3Int(from.x, from.y, 0));
        Vector3 two = target.GetCellCenterWorld(new Vector3Int(from.x + dimensions.x, from.y + dimensions.y, 0));
        
        Gizmos.DrawWireCube((one + two) /2,
            Vector3.Scale(target.cellSize, new Vector3(dimensions.x + 1, dimensions.y + 1, 1)));
    }
}
