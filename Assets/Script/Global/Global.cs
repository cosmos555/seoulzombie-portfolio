using UnityEngine;

public static class Global {
    
    public static Data data;
    public static Info info;
    public static Obj obj;
    public static GameObject Player;
    public static Player player;
    public static LoadWindow loadWindow;
    public static Controller controller;
    public static SoundManager soundManager;
    public static PoolManager poolManager;
    public static MainCamera mainCamera;
    public static Chat chat;
    public static Online online;
    public static GoogleAds googleAds;
    public static Connection connection;
    public static bool pause = false;
    public static int major = 1;
    public static int minor = 12;
    public static int hotfix = 17;
    #if UNITY_ANDROID
        public static string storeURL = "market://details?id=com.ziplab.seoulzombie.portfolio";
        public static string statusURL = "https://portfolio-demo.example.com/zombie_status_aos.json";
    #elif UNITY_IOS
        public static string storeURL = "itms-apps://itunes.apple.com/app/portfolio-demo";
        public static string statusURL = "https://portfolio-demo.example.com/zombie_status_ios.json";
    #endif
}