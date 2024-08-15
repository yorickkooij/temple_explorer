using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileSupplier : MonoBehaviour
{
    public GameObject generatorContainer;
    public int zIndex = 0;
    private static Color white = Color.white;
    private static Matrix4x4 identity = Matrix4x4.identity;

    public void addBuildToJob(List<TileChangeData> changes, Tilemap destination) {
        var tilemap = this.GetComponent<Tilemap>();
        tilemap.CompressBounds();
        var offset = destination.WorldToCell(tilemap.transform.position - destination.transform.position);
        var allTiles = tilemap.cellBounds.allPositionsWithin;
        offset.z = 0;
        bool nextTile = true;
        while(nextTile) {
            var tile = tilemap.GetTile(allTiles.Current);
            if(tile!=null) {
                Vector3Int pos = allTiles.Current;
                pos.z = zIndex;
                changes.Add(new TileChangeData(pos+offset, tile, white, identity));
            }
            nextTile = allTiles.MoveNext();
        }
        if(generatorContainer != null) {
            foreach(ITileGenerator i in generatorContainer.GetComponentsInChildren<ITileGenerator>()) {
                if(i.useTilemap) i.Build(changes, destination);
                else i.Build(changes, offset);
            }
        }
        gameObject.SetActive(false);
    }
}
