using UnityEngine;

[CreateAssetMenu(menuName = "Items/Weapon")]
public class WeaponItem : Item
{
    public GameObject modelPrefab;
    public bool isUnarmed;

    [Header("Weapon Skill")]
    public string light_Attack_1;
    public string heavy_Attack_1;
}
