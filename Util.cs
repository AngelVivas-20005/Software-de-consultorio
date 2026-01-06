using Microsoft.VisualBasic;
using Raylib_cs;
using System;
using System.Text;
using System.Numerics;
using System;
using System.Runtime.InteropServices;


public static class Util 
{
    public static Raylib_cs.Font customFont { get; private set; }
    public static List<string> matches = [];
    public static bool hasMatched = false;
    public static bool showSuggestions = false;
    public static bool showSuggestionsCI = false;
    public static bool showSuggestionsName = false;
    public static bool showSuggestionsDate = false;
    public static Vector2 suggestions = new Vector2(60, 145);
    public static string normalizedBinPath;
    public static string copyPath = "";
    public static Texture2D left;
    public static Texture2D up;
    public static Texture2D right;
    public static Texture2D down;
    public static Texture2D erase;

    static Util() 
    {
        // Initialize paths using PathHelper
        normalizedBinPath = PathHelper.AppRoot;
        
        // Load textures with proper paths
        left = Raylib.LoadTexture(PathHelper.GetResourcePath("Resources/arrow1.png"));
        up = Raylib.LoadTexture(PathHelper.GetResourcePath("Resources/arrow2.png"));
        right = Raylib.LoadTexture(PathHelper.GetResourcePath("Resources/arrow3.png"));
        down = Raylib.LoadTexture(PathHelper.GetResourcePath("Resources/arrow4.png"));
        erase = Raylib.LoadTexture(PathHelper.GetResourcePath("Resources/erase.png"));

        // Font loading
        string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,!?-+/():;%&`'*#=[]\" ";
        characters += "ñÑáéíóúÁÉÍÓÚüÜ¿¡";
        
        int[] codepoints = new int[characters.Length];
        for (int i = 0; i < characters.Length; i++) {
            codepoints[i] = (int)characters[i];
        }
        
        customFont = Raylib.LoadFontEx(PathHelper.GetResourcePath("Resources/arial.ttf"), 32, codepoints, codepoints.Length);
        Raylib.SetTextureFilter(customFont.Texture, TextureFilter.Trilinear);
    }
}

public static class GetPath {
    public static string folderPath {get; private set; }

    static GetPath() {
        folderPath = Directory.GetCurrentDirectory();
    }
    
}

public static class ArchiveHelper
{
    private static readonly string[] ValidExtensions = { ".txt" };

    public static List<string> GetArchiveNames(string subfolder)
    {
        if (string.IsNullOrWhiteSpace(subfolder))
            throw new ArgumentException("Subfolder cannot be empty", nameof(subfolder));

        try
        {
            string fullPath = PathHelper.GetResourcePath(subfolder);
            Console.WriteLine($"[ArchiveHelper] Scanning: {fullPath}");

            return Directory.EnumerateFiles(fullPath, "*.*")
                .Select(file => Path.GetFileName(file))
                .Where(fileName => 
                    !string.IsNullOrEmpty(fileName) &&
                    ValidExtensions.Contains(Path.GetExtension(fileName).ToLower()))
                .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ArchiveHelper ERROR] {ex}");
            return new List<string>();
        }
    }
}

public static class GetFiles
{
    public static List<string> Archives { get; private set; } = new List<string>();

    public static void Refresh()
    {
        try
        {
            var files = ArchiveHelper.GetArchiveNames("Consultas");
            Archives.Clear();
            Archives.AddRange(files);
            Console.WriteLine($"[GetFiles] Reloaded {Archives.Count} archives");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GetFiles ERROR] {ex}");
        }
    }

    static GetFiles()
    {
        Refresh(); // Initial load
    }
}

public static class NativeFileDialog { 
    [DllImport("comdlg32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool GetOpenFileName(ref OpenFileName ofn);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]

    private struct OpenFileName {public int lStructSize;
                                public IntPtr hwndOwner;
                                public IntPtr hInstance;
                                public string lpstrFilter;
                                public string lpstrCustomFilter;
                                public int nMaxCustFilter;
                                public int nFilterIndex;
                                public string lpstrFile;
                                public int nMaxFile;
                                public string lpstrFileTitle;
                                public int nMaxFileTitle;
                                public string lpstrInitialDir;
                                public string lpstrTitle;
                                public int Flags;
                                public short nFileOffset;
                                public short nFileExtension;
                                public string lpstrDefExt;
                                public IntPtr lCustData;
                                public IntPtr lpfnHook;
                                public string lpTemplateName;
                                public IntPtr pvReserved;
                                public int dwReserved;
                                public int flagsEx;
    }

    public static string GetFilePath() {
        OpenFileName ofn = new OpenFileName();
        ofn.lStructSize = Marshal.SizeOf(ofn);
        ofn.lpstrFilter = "Image Files\0*.png\0";
        ofn.lpstrFile = new string(new char[256]);
        ofn.nMaxFile = ofn.lpstrFile.Length;
        ofn.lpstrTitle = "Select a File";
        ofn.Flags = 0x00080000 | 0x00001000; // OFN_EXPLORER | OFN_FILEMUSTEXIST

        if (GetOpenFileName(ref ofn)) {
            return ofn.lpstrFile;
        }
        return null;
    }


}

public static class PathHelper
{
    private static string _appRoot;
    private static readonly object _lock = new object();

    public static string AppRoot
    {
        get
        {
            if (_appRoot == null)
            {
                lock (_lock)
                {
                    if (_appRoot == null)
                    {
                        InitializeAppRoot();
                    }
                }
            }
            return _appRoot;
        }
    }

    private static void InitializeAppRoot()
    {
        _appRoot = AppDomain.CurrentDomain.BaseDirectory;
        
        #if DEBUG
            // In debug mode, go up 3 levels to find project root
            var debugPath = Path.GetFullPath(Path.Combine(_appRoot, @"..\..\.."));
            if (Directory.Exists(Path.Combine(debugPath, "Resources")))
            {
                _appRoot = debugPath;
            }
        #endif

        Console.WriteLine($"[PathHelper] AppRoot set to: {_appRoot}");
    }

    public static string GetResourcePath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Path cannot be empty", nameof(relativePath));

        string fullPath = Path.Combine(AppRoot, relativePath);
        Console.WriteLine($"[PathHelper] Resolving path: {fullPath}");

        try
        {
            var directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"[PathHelper] Creating directory: {directory}");
                Directory.CreateDirectory(directory);
            }
            return fullPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PathHelper ERROR] Failed to resolve path: {ex}");
            throw;
        }
    }
}



