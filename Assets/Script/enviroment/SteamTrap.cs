using UnityEngine;

public class SteamTrap : MonoBehaviour
{
    public int damage = 2;
    public float interval = 0.5f;  // 每0.5秒扣一次血
    private float timer = 0f;
    public bool steamActive = false;


    private void OnTriggerStay(Collider other)
    {
        if (!steamActive) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                stats.TakeDamage(damage);
                timer = 0f;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        timer = 0f; // 离开则重置（避免卡残血）
    }
}
