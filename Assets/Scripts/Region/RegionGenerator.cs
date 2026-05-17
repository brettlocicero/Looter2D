using UnityEngine;

public class RegionGenerator : MonoBehaviour
{
    [SerializeField] RegionSO testRegion;

    GameObject instancedRegion;

    void Start()
    {
        GenerateRegion(testRegion);
    }

    void GenerateRegion(RegionSO region)
    {
        if (instancedRegion) Destroy(instancedRegion);
        
        instancedRegion = new GameObject($"{region.regionName} Object");
        foreach (RegionProp prop in region.props)
        {
            for (int i = 0; i < prop.amount; i++)
            {
                Vector2 pos = Random.insideUnitCircle * region.radius;
                GameObject propObj = Instantiate(prop.obj, pos, Quaternion.identity);
                propObj.transform.SetParent(instancedRegion.transform);                
            }
        }
    }
}
