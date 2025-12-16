using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ResolutionManager : MonoBehaviour
{
    [SerializeField] TMP_Dropdown resolutionDropdown;

    private Resolution[] resolutions;
    private List<Resolution> filteredResolutions;

    void Start()
    {
        SetupResolutions();
        LoadSavedResolution();
    }

    private void SetupResolutions()
    {
        // 获取所有可用分辨率
        resolutions = Screen.resolutions;
        filteredResolutions = new List<Resolution>();

        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        // 手动过滤重复的分辨率（只保留每个宽高组合的第一个）
        HashSet<string> addedResolutions = new HashSet<string>();

        for (int i = 0; i < resolutions.Length; i++)
        {
            string resolutionString = resolutions[i].width + "x" + resolutions[i].height;

            // 如果这个分辨率还没添加过
            if (!addedResolutions.Contains(resolutionString))
            {
                addedResolutions.Add(resolutionString);
                filteredResolutions.Add(resolutions[i]);

                // 添加到下拉选项
                string option = resolutions[i].width + " x " + resolutions[i].height;
                options.Add(option);

                // 检查是否为当前分辨率
                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = filteredResolutions.Count - 1;
                }
            }
        }

        // 设置Dropdown
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        // 添加监听器
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        Debug.Log($"找到 {filteredResolutions.Count} 个不同的分辨率");
    }

   
    /// 当用户选择新分辨率时调用
    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex < 0 || resolutionIndex >= filteredResolutions.Count)
        {
            Debug.LogError("无效的分辨率索引: " + resolutionIndex);
            return;
        }

        Resolution resolution = filteredResolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        // save choice
        SaveResolution(resolutionIndex);

        Debug.Log($"分辨率已更改为: {resolution.width} x {resolution.height}");
    }

    // save res
    private void SaveResolution(int index)
    {
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    // load saved resolution
    private void LoadSavedResolution()
    {
        if (PlayerPrefs.HasKey("ResolutionIndex"))
        {
            int savedIndex = PlayerPrefs.GetInt("ResolutionIndex");

            if (savedIndex >= 0 && savedIndex < filteredResolutions.Count)
            {
                resolutionDropdown.value = savedIndex;
                SetResolution(savedIndex);
            }
        }
    }
}