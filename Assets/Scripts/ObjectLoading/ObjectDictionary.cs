using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class ObjectDictionary
{
    private static ObjectDictionary _instance;
    public static ObjectDictionary Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ObjectDictionary();
            }
            return _instance;
        }
    }
    private readonly GeneratedObject[] allObjects;
    private readonly Dictionary<string, GeneratedObject> idDictionary = new Dictionary<string, GeneratedObject>();
    private readonly Dictionary<string, List<GeneratedObject>> tagDictionary = new Dictionary<string, List<GeneratedObject>>();
    ObjectDictionary()
    {
        UnityEngine.Debug.Log("Loading objects...");
        allObjects = Resources.LoadAll<GeneratedObject>("GeneratedObjects");
        foreach (GeneratedObject o in allObjects)
        {
            UnityEngine.Debug.Log("Object loaded: ", o);
            idDictionary.Add(o.id, o);
            foreach (string tag in o.tags)
            {
                List<GeneratedObject> hit;
                if (tagDictionary.TryGetValue(tag, out hit))
                {
                    hit.Add(o);
                }
                else
                {
                    var list = new List<GeneratedObject>();
                    list.Add(o);
                    tagDictionary.Add(tag, list);
                }
            }

        }
    }
    public GeneratedObject getById(string id)
    {
        GeneratedObject hit;
        idDictionary.TryGetValue(id, out hit);
        return hit;
    }
    public GeneratedObject getByTag(params string[] tags)
    {
        if (tags.Length == 0) return null;
        HashSet<GeneratedObject> options = new HashSet<GeneratedObject>();
        foreach (string tag in tags)
        {
            string[] intersect = tag.Split('&');
            if (intersect.Length == 1)
            {
                List<GeneratedObject> hit;
                if (tagDictionary.TryGetValue(tag, out hit))
                {
                    foreach (GeneratedObject g in hit) options.Add(g);
                }
            }
            else { foreach (GeneratedObject g in getIntersection(intersect)) options.Add(g); }
        }
        if (options.Count == 0) return null;
        float cumulativeRarity = 0;
        foreach (GeneratedObject g in options) cumulativeRarity += g.rarity;
        float target = Random.Range(0, cumulativeRarity);
        foreach (GeneratedObject g in options)
        {
            target -= g.rarity;
            if (target <= 0) return g;
        }
        return null;
    }
    private List<GeneratedObject> getIntersection(params string[] tags)
    {
        List<GeneratedObject>[] tagLists = new List<GeneratedObject>[tags.Length];
        for (int i = 0; i < tags.Length; i++) tagDictionary.TryGetValue(tags[i], out tagLists[i]);
        int smallest = int.MaxValue;
        foreach (List<GeneratedObject> l in tagLists)
        {
            if (l == null) return new List<GeneratedObject>();
            if (smallest > l.Count) { smallest = l.Count; }
        }
        for (int i = 0; i < tags.Length; i++)
        {
            if (tagLists[i].Count == smallest)
            {
                List<GeneratedObject> result = new List<GeneratedObject>(tagLists[i]);
                HashSet<GeneratedObject> remove = new HashSet<GeneratedObject>();
                foreach (GeneratedObject o in result)
                {
                    for (int j = 0; j < tags.Length; j++)
                    {
                        if (j != i)
                        {
                            if (!Contains(o.tags, tags[j])) remove.Add(o);
                        }
                    }
                }

                foreach (GeneratedObject r in remove) result.Remove(r);
                return result;
            }
        }
        return new List<GeneratedObject>();
    }
    private bool Contains(string[] list, string search)
    {
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] == search) return true;
        }
        return false;
    }

    public GeneratedObject getByRuleSet(GenerationRule[] rules)
    {
        float totalChance = 0;
        foreach (GenerationRule r in rules) totalChance += r.chance;
        float target = Random.Range(0f, totalChance < 1 ? 1f : totalChance);
        foreach (GenerationRule r in rules)
        {
            target -= r.chance;
            if (target <= 0) return getByRule(r);
        }
        return null;
    }
    public GeneratedObject getByRule(GenerationRule rule)
    {
        switch (rule.ruleType)
        {
            case (GenerationRuleType.ID): return getById(rule.query);
            case (GenerationRuleType.TAG): return getByTag(rule.query.Split('|'));
            case (GenerationRuleType.EMPTY):
            default: return null;
        }
    }
}
[System.Serializable]
public struct GenerationRule
{
    public GenerationRuleType ruleType;
    public string query; // Allows & and | for multiple tags. ID is always unique.
    public float chance;
}
public enum GenerationRuleType
{
    ID = 0,
    TAG = 1,
    EMPTY = 2
}
[System.Serializable]
public struct AreaGenerationRule
{
    public int min;
    public int max;
    public float chance;
}