using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    public AudioSource targetMusic; // 拖入刚才创建的 DungeonMusic
    public float fadeSpeed = 0.5f;  // 音乐淡入的速度

    private bool startFadeIn = false;


    private void Awake()
    {
        // 确保场景中只有一个音乐管理器
        if (instance == null)
        {
            instance = this;
            // 切换场景时不销毁此物体
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // 如果已经存在一个音乐管理器，销毁新生成的，防止音乐叠加
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        // 如果开启了淡入逻辑
        if (startFadeIn)
        {
            if (targetMusic.volume < 1f)
            {
                targetMusic.volume += fadeSpeed * Time.deltaTime;
            }
            else
            {
                targetMusic.volume = 1f;
                startFadeIn = false; // 达到最大音量，停止淡入逻辑
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 检查进入触发区的是不是玩家
        if (other.CompareTag("Player"))
        {
            if (!targetMusic.isPlaying)
            {
                targetMusic.volume = 0f; // 先把音量设为0，准备淡入
                targetMusic.Play();
                startFadeIn = true;
                Debug.Log("玩家进入地牢，音乐开始淡入");
            }
        }
    }
}
