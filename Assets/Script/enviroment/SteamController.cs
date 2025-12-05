using UnityEngine;
using System.Collections; 

public class SteamController : MonoBehaviour
{
    public ParticleSystem steamFX;
    public SteamTrap trap;

    public float sprayDuration = 2f; // 雾喷出来 2 秒
    public float waitDuration = 3f;  // 停 3 秒
                                     // 总共 = 5 秒循环

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SteamCycle());
    }

    IEnumerator SteamCycle()
    {
        while (true)
        {
            // 开始喷雾
            steamFX.Play();
            trap.steamActive = true;

            yield return new WaitForSeconds(sprayDuration);

            // 停止喷雾
            trap.steamActive = false;
            steamFX.Stop();

            yield return new WaitForSeconds(waitDuration);
        }
    }
}
