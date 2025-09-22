using UnityEngine;

/// <summary>
/// 게임 서비스 인터페이스들
/// Global 클래스의 기능을 서비스 단위로 분리
/// </summary>

/// <summary>
/// 데이터 관리 서비스 인터페이스
/// </summary>
public interface IDataService
{
    // 플레이어 데이터
    Wealth GetWealth();
    void ModifyWealth(string type, long amount);

    // 게임 설정
    UserOption GetUserOptions();
    void SaveUserOptions(UserOption options);

    // 저장/로드
    void SaveData();
    void LoadData();
}

/// <summary>
/// 사운드 관리 서비스 인터페이스
/// </summary>
public interface ISoundService
{
    void PlayBGM(string bgmName);
    void PlaySFX(string sfxName);
    void SetBGMVolume(float volume);
    void SetSFXVolume(float volume);
    void StopAllSounds();
}

/// <summary>
/// 카메라 관리 서비스 인터페이스
/// </summary>
public interface ICameraService
{
    void FollowTarget(Transform target);
    void SetCameraPosition(Vector3 position);
    void ShakeCamera(float intensity, float duration);
    Camera GetMainCamera();
}

/// <summary>
/// 온라인 서비스 인터페이스
/// </summary>
public interface IOnlineService
{
    bool IsConnected();
    void Connect();
    void Disconnect();
    void SendMessage(string message);
}

/// <summary>
/// 광고 서비스 인터페이스
/// </summary>
public interface IAdService
{
    void ShowRewardAd(System.Action<bool> onComplete);
    void ShowInterstitialAd();
    bool IsRewardAdReady();
}

/// <summary>
/// 게임 상태 관리 서비스 인터페이스
/// </summary>
public interface IGameStateService
{
    bool IsPaused();
    void PauseGame();
    void ResumeGame();
    void SetTimeScale(float timeScale);
}

/// <summary>
/// 데이터 서비스 구현
/// </summary>
public class DataService : IDataService
{
    private Data dataComponent;

    public DataService(Data dataComponent)
    {
        this.dataComponent = dataComponent;
    }

    public Wealth GetWealth()
    {
        return dataComponent?.wealth;
    }

    public void ModifyWealth(string type, long amount)
    {
        if (dataComponent?.wealth != null)
        {
            switch (type.ToLower())
            {
                case "gold":
                    dataComponent.wealth.gold += amount;
                    break;
                case "diamond":
                    dataComponent.wealth.diamond += amount;
                    break;
                // 다른 재화 타입들 추가
            }
        }
    }

    public UserOption GetUserOptions()
    {
        return dataComponent?.userOption;
    }

    public void SaveUserOptions(UserOption options)
    {
        if (dataComponent != null)
        {
            dataComponent.userOption = options;
        }
    }

    public void SaveData()
    {
        dataComponent?.SetData();
    }

    public void LoadData()
    {
        dataComponent?.GetData();
    }
}

/// <summary>
/// 사운드 서비스 구현
/// </summary>
public class SoundService : ISoundService
{
    private SoundManager soundManager;

    public SoundService(SoundManager soundManager)
    {
        this.soundManager = soundManager;
    }

    public void PlayBGM(string bgmName)
    {
        // SoundManager BGM 재생 로직 구현 예정
    }

    public void PlaySFX(string sfxName)
    {
        // SoundManager SFX 재생 로직 구현 예정
    }

    public void SetBGMVolume(float volume)
    {
        // BGM 볼륨 설정 구현 예정
    }

    public void SetSFXVolume(float volume)
    {
        // SFX 볼륨 설정 구현 예정
    }

    public void StopAllSounds()
    {
        // 모든 사운드 정지 구현 예정
    }
}

/// <summary>
/// 카메라 서비스 구현
/// </summary>
public class CameraService : ICameraService
{
    private MainCamera mainCamera;

    public CameraService(MainCamera mainCamera)
    {
        this.mainCamera = mainCamera;
    }

    public void FollowTarget(Transform target)
    {
        // 카메라 타겟 추적 로직 구현 예정
    }

    public void SetCameraPosition(Vector3 position)
    {
        if (mainCamera != null)
        {
            mainCamera.transform.position = position;
        }
    }

    public void ShakeCamera(float intensity, float duration)
    {
        // 카메라 흔들기 효과 구현 예정
    }

    public Camera GetMainCamera()
    {
        return mainCamera?.GetComponent<Camera>();
    }
}

/// <summary>
/// 게임 상태 서비스 구현
/// </summary>
public class GameStateService : IGameStateService
{
    public bool IsPaused()
    {
        return Global.pause;
    }

    public void PauseGame()
    {
        Global.pause = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Global.pause = false;
        Time.timeScale = 1f;
    }

    public void SetTimeScale(float timeScale)
    {
        Time.timeScale = timeScale;
    }
}