using UnityEngine;

[CreateAssetMenu(menuName = "Items/Weapon")]
public class WeaponItem : Item
{
    public GameObject modelPrefab;
    public bool isUnarmed;

    [Header("Light Attack Skill")]
    public string light_Attack_1;
    public string light_Attack_2;

    [Header("Heavy Attack Skill")]
    public string heavy_Attack_1;
}
