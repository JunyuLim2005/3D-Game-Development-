using UnityEngine;

public class CG_Cleanup : MonoBehaviour
{
   
    public void DestroyCGAssets()
    {
        
        Destroy(gameObject);
        Debug.Log("Timeline 信号触发：CG 角色及资源已彻底清理。");
    }
}