using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SimpleTileGenerator : MonoBehaviour, ITileGenerator
{
    public GameObject generatorContainer;
    public int zIndex = 0;

    public bool useTilemap => true;
    public void Build(List<TileChangeData> changes, Tilemap destination){
        Tilemap tilemap = this.GetComponentInChildren<Tilemap>();
        tilemap.CompressBounds();
        Vector3Int offset = destination.WorldToCell(tilemap.transform.position - destination.transform.position);
        offset.z = 0;

        BoundsInt.PositionEnumerator allTiles = tilemap.cellBounds.allPositionsWithin;
        bool nextTile = true;
        while(nextTile) {
            TileBase tile = tilemap.GetTile(allTiles.Current);
            if(tile!=null) {
                Vector3Int pos = allTiles.Current;
                pos.z = zIndex;
                changes.Add(new TileChangeData(pos+offset, tile, Color.white, Matrix4x4.identity));
            }
            nextTile = allTiles.MoveNext();
        }
        if(generatorContainer != null) {
            foreach(ITileGenerator i in generatorContainer.GetComponentsInChildren<ITileGenerator>()) {
                if(i.useTilemap) i.Build(changes, destination);
                else i.Build(changes, offset);
            }
        }
    }
    public void Build(List<TileChangeData> changes, Vector3Int offset){
        throw new System.NotImplementedException();
    }
}
