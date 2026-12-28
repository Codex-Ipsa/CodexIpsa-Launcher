using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace MCLauncher
{
    class Globals
    {
        //System
        public static WebClient client = new WebClient();
        public static bool noInternet = false;
        public static bool msAuthDown = false;

        //Manual
        public static string codebase = "0.4.0"; //0.4.0-lftest //0.3.7
        public static string branch = "stable"; //stable //dev //experimental //omega13 //dev-instances //pallas-testing
        public static string verCurrent = "0.4.3_01"; //Change this on release
        public static string verDisplay = "0.4.3_01"; //Change this on release

        //Paths
        public static string currentPath = Directory.GetCurrentDirectory();
        public static string dataPath = Directory.GetCurrentDirectory() + "\\.codexipsa";
        public static string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        //GameInfos
        public static Dictionary<string, string> running = new Dictionary<string, string>();

        //Switches
        public static bool isDebug = false;

        //Java manifests
        public static string javaManifest = $"https://files.codex-ipsa.cz/version/{codebase}/java-manifest.json";
        public static string javaManifestFile = $"{dataPath}\\versions\\java-manifest.json";
        public static string javaLatest = $"https://files.codex-ipsa.cz/version/{codebase}/java-latest.json";
        public static string javaLatestFile = $"{dataPath}\\versions\\java-latest.json";
        public static string javaInfo = $"https://files.codex-ipsa.cz/version/{codebase}/{{type}}/{{ver}}.json";
        public static string javaEduManifest = $"https://files.codex-ipsa.cz/version/{codebase}/javaedu-manifest.json";
        public static string javaEduManifestFile = $"{dataPath}\\versions\\javaedu-manifest.json";

        public static string PallasManifest = $"https://files.codex-ipsa.cz/modrepo/manifest.json";
        public static string JavaInstalls = "https://files.codex-ipsa.cz/jre/manifest.json";
        public static string Modloaders = "https://files.codex-ipsa.cz/modloaders/{ver}.json";
        public static string fabricReuploads = $"https://files.codex-ipsa.cz/modloaders/reuploads.json";

        //Xbox manifests
        public static string x360Manifest = $"https://files.codex-ipsa.cz/version/{codebase}/x360-manifest.json";
        public static string x360ManifestFile = $"{dataPath}\\versions\\x360-manifest.json";
        public static string x360Data = $"https://files.codex-ipsa.cz/version/{codebase}/x360-data.txt";
        public static string xeniaManifest = $"https://files.codex-ipsa.cz/xenia/manifest.json";
        public static string xeniaProfile = $"https://files.codex-ipsa.cz/xenia/xenia_profile.zip";


        //System
        public static string updaterUrl = $"https://files.codex-ipsa.cz/update/LauncherUpdater2.exe"; //LauncherUpdater.exe
        public static string updateInfo = $"https://files.codex-ipsa.cz/update/manifest.json";
        public static string changelogUrl = $"https://files.codex-ipsa.cz/version/{codebase}/changelog.php";
        public static string seasonalManifest = $"https://files.codex-ipsa.cz/seasonal/seasons.json";

        public static string offlineManifest = $"https://files.codex-ipsa.cz/offline.json";

        public static string languageList = $"https://files.codex-ipsa.cz/lang/manifest.json";
        public static string languageJson = $"http://lang.codex-ipsa.cz/{{selected}}.json"; //HTTP here! cuz it's on github

        //Theme
        public static string defaultStone = $"https://files.codex-ipsa.cz/seasonal/defaultStone.png";

        //announcer feature
        public static string announcerUrl = $"https://files.codex-ipsa.cz/version/{codebase}/announcer.txt";
    }
}