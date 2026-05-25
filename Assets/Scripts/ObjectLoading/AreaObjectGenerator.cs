using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaObjectGenerator : MonoBehaviour, IObjectGenerator
{
    public GenerationRule[] rules;
    public AreaGenerationRule areaRule;
    public Rect area;

    private bool generated = false;
    
    // Start is called before the first frame update
    private void Start() {
        Generate();
    }
    public void Generate() {
        if(generated) return;
        if(Random.Range(0f, 1f) > areaRule.chance) return;
        int times = Random.Range(areaRule.min, areaRule.max);
        for(int i = 0; i < times; i++) {
            GeneratedObject o = GameObject.Find("ObjectDictionary").GetComponent<ObjectDictionary>().getByRuleSet(rules);
            if(o == null) continue;
            GeneratedObject a = GameObject.Instantiate(o);
            a.Reposition(new Vector3(
                Random.Range(area.xMin, area.xMax) + transform.position.x,
                Random.Range(area.yMin, area.yMax) + transform.position.y, 0));
            foreach(IObjectGenerator obj in a.GetComponentsInChildren<IObjectGenerator>()) {
                obj.Generate();
            }
        }
        generated = true;
    }


    private Color GizmosColor = new Color(1f, 0.3f, 0.3f, 0.4f);
    private void OnDrawGizmos()
    {
        Gizmos.color = GizmosColor;
        Gizmos.DrawWireCube(new Vector3(area.center.x + transform.position.x, area.center.y+ transform.position.y, 0.02f), new Vector3(area.size.x, area.size.y, 0.02f));
    }
}
