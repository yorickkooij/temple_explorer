using UnityEngine;

public class ObjectGenerator : MonoBehaviour, IObjectGenerator
{
    public GenerationRule[] rules;
    private bool generated = false;
    
    private void Start() {
        Generate();
    }

    private Color GizmosColor = new Color(0.3f, 0.3f, 0.9f, 0.4f);
    private void OnDrawGizmos()
    {
        Gizmos.color = GizmosColor;
        Gizmos.DrawSphere(new Vector3(transform.position.x, transform.position.y, 0.02f), .4f);
    }

    public void Generate() {
        if(generated) return;
        var o = GameObject.Find("ObjectDictionary").GetComponent<ObjectDictionary>().getByRuleSet(rules);
        if(o == null) return;
        var a = GameObject.Instantiate(o);
        a.Reposition(gameObject.transform.position);
        foreach(IObjectGenerator obj in a.GetComponentsInChildren<IObjectGenerator>()) {
            obj.Generate();
        }
        generated = true;
    }
}
