using UnityEditor;
using UnityEngine;
using System.IO;

public class BuildScript
{
    private const string BUILD_PATH = "Builds";
    private const string ANDROID_PATH = BUILD_PATH + "/Android";
    private const string IOS_PATH = BUILD_PATH + "/iOS";

    [MenuItem("Seoul Zombie/Build Android Release")]
    public static void BuildAndroidRelease()
    {
        Debug.Log("=== Android Release 빌드 시작 ===");

        // 빌드 디렉토리 준비
        PrepareDirectories();

        // Android 최적화 설정
        ConfigureAndroidSettings();

        // 빌드 수행
        string buildPath = Path.Combine(ANDROID_PATH, "SeoulZombie.apk");
        BuildPipeline.BuildPlayer(
            GetScenePaths(),
            buildPath,
            BuildTarget.Android,
            BuildOptions.None
        );

        Debug.Log($"=== Android Release 빌드 완료: {buildPath} ===");
    }

    [MenuItem("Seoul Zombie/Build Android Development")]
    public static void BuildAndroidDevelopment()
    {
        Debug.Log("=== Android Development 빌드 시작 ===");

        PrepareDirectories();
        ConfigureAndroidSettings();

        // Development 빌드 설정
        EditorUserBuildSettings.development = true;
        EditorUserBuildSettings.allowDebugging = true;

        string buildPath = Path.Combine(ANDROID_PATH, "SeoulZombie_Dev.apk");
        BuildPipeline.BuildPlayer(
            GetScenePaths(),
            buildPath,
            BuildTarget.Android,
            BuildOptions.Development | BuildOptions.AllowDebugging
        );

        Debug.Log($"=== Android Development 빌드 완료: {buildPath} ===");
    }

    [MenuItem("Seoul Zombie/Build iOS Release")]
    public static void BuildiOSRelease()
    {
        Debug.Log("=== iOS Release 빌드 시작 ===");

        PrepareDirectories();
        ConfigureiOSSettings();

        string buildPath = Path.Combine(IOS_PATH, "SeoulZombie_iOS");
        BuildPipeline.BuildPlayer(
            GetScenePaths(),
            buildPath,
            BuildTarget.iOS,
            BuildOptions.None
        );

        Debug.Log($"=== iOS Release 빌드 완료: {buildPath} ===");
        Debug.Log("Xcode 프로젝트가 생성되었습니다. Xcode에서 최종 빌드를 수행하세요.");
    }

    [MenuItem("Seoul Zombie/Configure Build Settings")]
    public static void ConfigureBuildSettings()
    {
        Debug.Log("=== 빌드 설정 최적화 적용 ===");

        // 공통 설정
        PlayerSettings.companyName = "ZIPLAB Portfolio";
        PlayerSettings.productName = "Seoul Zombie Portfolio";
        PlayerSettings.bundleVersion = "1.12.17";

        // Graphics 설정
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.gpuSkinning = true;

        // 최적화 설정
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.High);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.High);

        Debug.Log("빌드 설정 최적화가 완료되었습니다.");
    }

    private static void PrepareDirectories()
    {
        if (Directory.Exists(BUILD_PATH))
        {
            Directory.Delete(BUILD_PATH, true);
        }

        Directory.CreateDirectory(ANDROID_PATH);
        Directory.CreateDirectory(IOS_PATH);

        Debug.Log("빌드 디렉토리 준비 완료");
    }

    private static void ConfigureAndroidSettings()
    {
        // Android 기본 설정
        PlayerSettings.Android.bundleVersionCode = 11217; // 1.12.17
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.ziplab.seoulzombie.portfolio");

        // 아키텍처 설정
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // 스크립팅 설정
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard_2_1);

        // 그래픽스 API
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new UnityEngine.Rendering.GraphicsDeviceType[] {
            UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
        });

        // 최적화 설정
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;

        Debug.Log("Android 빌드 설정 적용 완료");
    }

    private static void ConfigureiOSSettings()
    {
        // iOS 기본 설정
        PlayerSettings.iOS.buildNumber = "11217";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.ziplab.seoulzombie.portfolio");

        // 스크립팅 설정
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.iOS, ApiCompatibilityLevel.NET_Standard_2_1);

        // iOS 버전 설정
        PlayerSettings.iOS.targetOSVersionString = "12.0";
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;

        // 그래픽스 API
        PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new UnityEngine.Rendering.GraphicsDeviceType[] {
            UnityEngine.Rendering.GraphicsDeviceType.Metal
        });

        Debug.Log("iOS 빌드 설정 적용 완료");
    }

    private static string[] GetScenePaths()
    {
        var scenes = EditorBuildSettings.scenes;
        var scenePaths = new string[scenes.Length];

        for (int i = 0; i < scenes.Length; i++)
        {
            scenePaths[i] = scenes[i].path;
        }

        if (scenePaths.Length == 0)
        {
            Debug.LogWarning("빌드할 씬이 Build Settings에 추가되지 않았습니다. 기본 씬을 사용합니다.");
            return new string[] { "Assets/Scenes/GameScene.unity" };
        }

        Debug.Log($"빌드 대상 씬 개수: {scenePaths.Length}");
        return scenePaths;
    }

    [MenuItem("Seoul Zombie/Clear Build Cache")]
    public static void ClearBuildCache()
    {
        if (Directory.Exists(BUILD_PATH))
        {
            Directory.Delete(BUILD_PATH, true);
            Debug.Log("빌드 캐시가 삭제되었습니다.");
        }

        // Unity 빌드 캐시도 정리
        UnityEditor.Build.Pipeline.Utilities.BuildCache.PurgeCache(true);
        Debug.Log("Unity 빌드 캐시도 정리되었습니다.");
    }

    [MenuItem("Seoul Zombie/Validate Build Environment")]
    public static void ValidateBuildEnvironment()
    {
        Debug.Log("=== 빌드 환경 검증 시작 ===");

        bool allValid = true;

        // Unity 버전 체크
        if (!Application.unityVersion.StartsWith("2022.3"))
        {
            Debug.LogError($"Unity 버전 불일치: 현재 {Application.unityVersion}, 권장 2022.3.31f1");
            allValid = false;
        }
        else
        {
            Debug.Log($"✓ Unity 버전: {Application.unityVersion}");
        }

        // Android SDK 체크
        if (string.IsNullOrEmpty(EditorPrefs.GetString("AndroidSdkRoot")))
        {
            Debug.LogError("Android SDK 경로가 설정되지 않았습니다.");
            allValid = false;
        }
        else
        {
            Debug.Log("✓ Android SDK 경로 설정됨");
        }

        // 키스토어 체크
        string keystorePath = Path.Combine(Application.dataPath, "../zombie.keystore");
        if (!File.Exists(keystorePath))
        {
            Debug.LogWarning("키스토어 파일이 없습니다: zombie.keystore");
        }
        else
        {
            Debug.Log("✓ 키스토어 파일 존재");
        }

        // 필수 씬 체크
        var scenes = EditorBuildSettings.scenes;
        if (scenes.Length == 0)
        {
            Debug.LogError("Build Settings에 씬이 추가되지 않았습니다.");
            allValid = false;
        }
        else
        {
            Debug.Log($"✓ 빌드 씬 개수: {scenes.Length}");
        }

        if (allValid)
        {
            Debug.Log("=== 빌드 환경 검증 완료: 모든 조건 충족 ===");
        }
        else
        {
            Debug.LogError("=== 빌드 환경 검증 실패: 위 오류들을 해결하세요 ===");
        }
    }
}