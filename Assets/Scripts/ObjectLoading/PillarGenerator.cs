using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PillarGenerator : MonoBehaviour, ITileGenerator
{
    [Header("Destination Tilemap")]
    public Tilemap target;

    [Header("Pillar Type")]
    public TileBase tileType;

    [Header("Positioning")]
    public Vector2Int from;
    public int width = 1;

    [Header("Generation Rules")]
    public int minspacing = 2, maxspacing = 4, minlength = 2, maxlength = 5;
    
    [Header("Other Settings")]
    public bool up = true; public bool generateLying = false;

    [Header("Chance")]
    public float individualChance = .8f, collectiveChance = .75f;

    public bool useTilemap => false;

    private static Color white = Color.white;
    private static Matrix4x4 identity = Matrix4x4.identity;

    public void Build(List<TileChangeData> changes, Vector3Int offset) {
        if(Random.Range(0f, 1f) > collectiveChance) return;
        if(!up) generateLying = false;
        for(int x = from.x + Random.Range(0, maxspacing - minspacing); x <= from.x + width; x += 1 + Random.Range(minspacing, maxspacing)) {
            if(Random.Range(0f, 1f) > individualChance) continue;
            Vector3Int pos = new Vector3Int(x, from.y, 0);
            int height = Random.Range(minlength, maxlength);
            bool lying = generateLying && from.x + width - x >= height && Random.Range(0f, 1f) < 0.3f;
            for(int j = 0; j < height; j++) {
                if(target.GetColliderType(pos) != Tile.ColliderType.None) break;
                changes.Add(new TileChangeData(new Vector3Int(pos.x + offset.x, pos.y + offset.y, 0), tileType, white, identity));
                if(lying) pos.x++;
                else pos.y += up ? 1 : -1;
            }
        }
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
        Vector3 two = target.GetCellCenterWorld(new Vector3Int(from.x + width, from.y, 0));
        
        Gizmos.DrawWireCube((one + two) /2,
            Vector3.Scale(target.cellSize, new Vector3(1 + width, 1, 1)));
    }
}
