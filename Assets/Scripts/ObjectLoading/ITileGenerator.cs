using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public interface ITileGenerator {
    public bool useTilemap{ get; }
    public void Build(List<TileChangeData> changes, Vector3Int offset);
    public void Build(List<TileChangeData> changes, Tilemap destination);
}