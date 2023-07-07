using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEngine.RuleTile.TilingRuleOutput;

[CreateAssetMenu]
public class SiblingTile : RuleTile<Neighbor> {
    public List<TileBase> siblings = new List<TileBase>();
    public override bool RuleMatch(int neighbor, TileBase tile) {
        if (tile is RuleOverrideTile)
                tile = (tile as RuleOverrideTile).m_InstanceTile;
        if(tile is AdvancedRuleTile)
            tile = (tile as AdvancedRuleTile).m_Self;
        if(tile is AdvancedRuleOverrideTile)
            tile = (tile as AdvancedRuleOverrideTile).m_InstanceTile;

        if(neighbor == TilingRuleOutput.Neighbor.This) {
            return tile != null && (siblings.Contains(tile) || tile == this);
        }
        if(neighbor == TilingRuleOutput.Neighbor.NotThis) {
            return tile == null || (!siblings.Contains(tile) && tile != this);
        }
        return base.RuleMatch(neighbor, tile);
    }
}