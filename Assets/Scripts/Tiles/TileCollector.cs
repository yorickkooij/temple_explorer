// using Unity.Burst;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileCollector : MonoBehaviour
{
    private void Start() {
        CopyAllTilemaps();
    }
    // [BurstCompile(CompileSynchronously = true)]
    public void CopyAllTilemaps(){
        var tilemap = this.GetComponent<Tilemap>();
        var allSuppliers = GameObject.FindObjectsOfType<TileSupplier>();
        
        // List<TileChangeData>[] jobs = new List<TileChangeData>[allSuppliers.Length];
        // System.Threading.Tasks.Parallel.For(0, allSuppliers.Length, index => {
        //     jobs[index] = new List<TileChangeData>();
        //     allSuppliers[index].addBuildToJob(jobs[index], tilemap);
        // });
        // foreach (var job in jobs) {
        //     tilemap.SetTiles(job.ToArray(), true);
        // }

        var changes = new List<TileChangeData>();
        foreach(TileSupplier s in allSuppliers) {
            s.addBuildToJob(changes, tilemap);
        }
        tilemap.SetTiles(changes.ToArray(), true);
    }
}
