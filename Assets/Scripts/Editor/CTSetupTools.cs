#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro; 
using CTScanner.Core;
using CTScanner.Simulation;
using CTScanner.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CTSetupTools : EditorWindow
{
    [MenuItem("CT Simulator/Setup Complete Scene (Enhanced)")]
    public static void SetupScene()
    {
        // ... (Keep cleanup logic if you wish, or just create new)
        // For brevity in update, we assume user is running this on the fresh project as requested.
        // We will just patch the buttons or re-do the whole thing.
        // Let's assume re-do to ensure new components are attached properly.
        
        GameObject oldManagers = GameObject.Find("--- MANAGERS ---");
        if (oldManagers) DestroyImmediate(oldManagers);
        GameObject oldEnv = GameObject.Find("--- SIMULATION ---");
        if (oldEnv) DestroyImmediate(oldEnv);
        GameObject oldUI = GameObject.Find("--- UI ---");
        if (oldUI) DestroyImmediate(oldUI);

        // 1. Core Managers
        GameObject managers = new GameObject("--- MANAGERS ---");
        
        GameObject appMgr = new GameObject("AppManager");
        appMgr.transform.parent = managers.transform;
        appMgr.AddComponent<AppManager>();
        
        GameObject authMgr = new GameObject("AuthManager");
        authMgr.transform.parent = managers.transform;
        authMgr.AddComponent<AuthManager>();
        
        GameObject dataMgr = new GameObject("DataManager");
        dataMgr.transform.parent = managers.transform;
        dataMgr.AddComponent<DataManager>();

        // 2. Simulation Environment
        GameObject env = new GameObject("--- SIMULATION ---");
        
        GameObject gantryObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        gantryObj.name = "Gantry";
        gantryObj.transform.parent = env.transform;
        gantryObj.transform.position = new Vector3(0, 1.5f, 0); 
        gantryObj.transform.rotation = Quaternion.Euler(90, 0, 0); 
        gantryObj.transform.localScale = new Vector3(3, 0.5f, 3);
        var gantryCtrl = gantryObj.AddComponent<GantryController>();
        
        GameObject tableObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tableObj.name = "Table";
        tableObj.transform.parent = env.transform;
        tableObj.transform.position = new Vector3(0, 0.5f, -2);
        tableObj.transform.localScale = new Vector3(0.8f, 0.1f, 4);
        var tableCtrl = tableObj.AddComponent<TableController>();

        // Camera
        GameObject camObj = new GameObject("OrbitCamera");
        camObj.transform.parent = env.transform;
        camObj.AddComponent<Camera>();
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(3, 3, -4);
        camObj.transform.LookAt(Vector3.up * 1.5f);
        var orb = camObj.AddComponent<OrbitCamera>();
        orb.target = gantryObj.transform;

        GameObject scanMgrObj = new GameObject("ScanManager");
        scanMgrObj.transform.parent = managers.transform;
        var scanMgr = scanMgrObj.AddComponent<ScanManager>();
        
        SerializedObject scanSO = new SerializedObject(scanMgr);
        scanSO.FindProperty("gantry").objectReferenceValue = gantryCtrl;
        scanSO.FindProperty("table").objectReferenceValue = tableCtrl;
        scanSO.ApplyModifiedProperties();

        SerializedObject gantrySO = new SerializedObject(gantryCtrl);
        gantrySO.FindProperty("rotatingPart").objectReferenceValue = gantryObj.transform;
        gantrySO.ApplyModifiedProperties();

        SerializedObject tableSO = new SerializedObject(tableCtrl);
        tableSO.FindProperty("tableTop").objectReferenceValue = tableObj.transform;
        tableSO.ApplyModifiedProperties();

        // 3. UI System
        GameObject uiRoot = new GameObject("--- UI ---");
        Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.transform.SetParent(uiRoot.transform);
        canvas.gameObject.AddComponent<CanvasScaler>();
        canvas.gameObject.AddComponent<GraphicRaycaster>();
        
        if (!FindObjectOfType<EventSystem>())
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // Background for main menu types
        GameObject loginPage = CreatePage(canvas.transform, "LoginPage", new Color(0.15f, 0.15f, 0.15f));
        GameObject dashboardPage = CreatePage(canvas.transform, "DashboardPage", new Color(0.2f, 0.2f, 0.25f));
        GameObject scanPage = CreatePage(canvas.transform, "ScanPage", Color.clear);
        GameObject viewerPage = CreatePage(canvas.transform, "ViewerPage", Color.black);
        GameObject settingsPage = CreatePage(canvas.transform, "SettingsPage", new Color(0.2f, 0.2f, 0.2f));
        GameObject aboutPage = CreatePage(canvas.transform, "AboutPage", new Color(0.2f, 0.2f, 0.2f));

        // UI Manager
        GameObject uiMgrObj = new GameObject("UIManager");
        uiMgrObj.transform.parent = managers.transform;
        var uiMgr = uiMgrObj.AddComponent<UIManager>();
        
        SerializedObject uiSO = new SerializedObject(uiMgr);
        uiSO.FindProperty("loginPage").objectReferenceValue = loginPage;
        uiSO.FindProperty("dashboardPage").objectReferenceValue = dashboardPage;
        uiSO.FindProperty("scanRoomPage").objectReferenceValue = scanPage;
        uiSO.FindProperty("viewerPage").objectReferenceValue = viewerPage;
        uiSO.FindProperty("settingsPage").objectReferenceValue = settingsPage;
        uiSO.FindProperty("aboutPage").objectReferenceValue = aboutPage;
        uiSO.ApplyModifiedProperties();

        // --- Login UI ---
        var loginLogic = loginPage.AddComponent<LoginUI>();
        CreateText(loginPage.transform, "CT SCANNER SIMULATOR 2026", new Vector2(0, 180), 36);
        CreateText(loginPage.transform, "University Graduation Project", new Vector2(0, 140), 20); // Subtitle
        
        TMP_InputField userIn = CreateInput(loginPage.transform, "Username", new Vector2(0, 50));
        TMP_InputField passIn = CreateInput(loginPage.transform, "Password", new Vector2(0, 0));
        passIn.inputType = TMP_InputField.InputType.Password;
        
        Button loginBtn = CreateButton(loginPage.transform, "LOGIN", new Vector2(0, -60));
        loginBtn.image.color = new Color(0, 0.6f, 1f); // Blue
        
        var errTxt = CreateText(loginPage.transform, "", new Vector2(0, -110), 16);
        errTxt.color = Color.red;
        
        SerializedObject loginSO = new SerializedObject(loginLogic);
        loginSO.FindProperty("usernameInput").objectReferenceValue = userIn;
        loginSO.FindProperty("passwordInput").objectReferenceValue = passIn;
        loginSO.FindProperty("errorText").objectReferenceValue = errTxt;
        loginSO.ApplyModifiedProperties();

        // --- Dashboard UI ---
        CreateText(dashboardPage.transform, "HOME", new Vector2(0, 250), 30);
        
        Button newScanBtn = CreateButton(dashboardPage.transform, "NEW SCAN", new Vector2(-150, 0));
        var nsTxt = newScanBtn.GetComponentInChildren<TextMeshProUGUI>();
        
        Button viewScanBtn = CreateButton(dashboardPage.transform, "VIEW SCANS", new Vector2(0, 0));
        
        Button settingsBtn = CreateButton(dashboardPage.transform, "ADMIN PANEL", new Vector2(150, 0));
        settingsBtn.image.color = new Color(0.8f, 0.4f, 0.4f); // Reddish for Admin
        // Map Admin button to UIManager for visibility toggle
        SerializedObject uiSOMgr = new SerializedObject(uiMgr);
        uiSOMgr.FindProperty("adminButton").objectReferenceValue = settingsBtn.gameObject;
        uiSOMgr.ApplyModifiedProperties();
        
        CreateButton(dashboardPage.transform, "LOGOUT", new Vector2(400, 250)).GetComponent<RectTransform>().sizeDelta = new Vector2(100, 30);


        // --- Scan Page UI (Overlay) ---
        CreateText(scanPage.transform, "Controls: RMB Rotate | MMB Pan | Scroll Zoom", new Vector2(300, 250), 14);

        GameObject scanPanel = new GameObject("ScanPanel");
        Image spImg = scanPanel.AddComponent<Image>();
        spImg.color = new Color(0,0,0, 0.8f);
        scanPanel.transform.SetParent(scanPage.transform, false);
        scanPanel.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0);
        scanPanel.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.25f); // Bottom 25%
        scanPanel.GetComponent<RectTransform>().offsetMin = Vector2.zero;
        scanPanel.GetComponent<RectTransform>().offsetMax = Vector2.zero;

        var scanCtrl = scanPanel.AddComponent<ScanControlPanelUI>();
        
        var protoDrop = CreateDropdown(scanPanel.transform, new Vector2(-300, 50));
        var kvIn = CreateInput(scanPanel.transform, "kV", new Vector2(-300, 10)); 
        kvIn.text = "120";
        var maIn = CreateInput(scanPanel.transform, "mA", new Vector2(-300, -30));
        maIn.text = "200";
        var rangeIn = CreateInput(scanPanel.transform, "Range(mm)", new Vector2(-150, 10));
        rangeIn.text = "150";
        var thickIn = CreateInput(scanPanel.transform, "Thick(mm)", new Vector2(-150, -30));
        thickIn.text = "5";

        Button startBtn = CreateButton(scanPanel.transform, "SCAN", new Vector2(100, 0));
        startBtn.image.color = Color.green;
        Button stopBtn = CreateButton(scanPanel.transform, "STOP", new Vector2(220, 0));
        stopBtn.image.color = Color.red;

        Slider progSlide = CreateSlider(scanPanel.transform, new Vector2(0, 80));
        progSlide.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.5f);
        progSlide.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.5f);
        progSlide.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 20);

        TextMeshProUGUI statusTxt = CreateText(scanPanel.transform, "Ready", new Vector2(0, 60));
        TextMeshProUGUI estTxt = CreateText(scanPanel.transform, "Est: -", new Vector2(0, -60), 14);

        Button backBtn = CreateButton(scanPage.transform, "< BACK", new Vector2(-400, 250)); // Top left
        
        SerializedObject scanCtrlSO = new SerializedObject(scanCtrl);
        scanCtrlSO.FindProperty("scanManager").objectReferenceValue = scanMgr;
        scanCtrlSO.FindProperty("protocolDropdown").objectReferenceValue = protoDrop;
        scanCtrlSO.FindProperty("kvInput").objectReferenceValue = kvIn;
        scanCtrlSO.FindProperty("maInput").objectReferenceValue = maInput;
        scanCtrlSO.FindProperty("rangeInput").objectReferenceValue = rangeIn;
        scanCtrlSO.FindProperty("thicknessInput").objectReferenceValue = thickIn;
        scanCtrlSO.FindProperty("startScanButton").objectReferenceValue = startBtn;
        scanCtrlSO.FindProperty("stopScanButton").objectReferenceValue = stopBtn;
        scanCtrlSO.FindProperty("progressSlider").objectReferenceValue = progSlide;
        scanCtrlSO.FindProperty("statusText").objectReferenceValue = statusTxt;
        scanCtrlSO.FindProperty("progressText").objectReferenceValue = statusTxt; 
        scanCtrlSO.FindProperty("estimatedTimeText").objectReferenceValue = estTxt;
        scanCtrlSO.ApplyModifiedProperties();


        // --- Viewer UI ---
        var viewer = viewerPage.AddComponent<ImageViewerUI>();
        
        GameObject rawImgObj = new GameObject("SliceDisplay");
        rawImgObj.transform.SetParent(viewerPage.transform, false);
        var rawImg = rawImgObj.AddComponent<RawImage>();
        rawImg.rectTransform.anchorMin = new Vector2(0.2f, 0.1f);
        rawImg.rectTransform.anchorMax = new Vector2(0.8f, 0.9f);
        rawImg.rectTransform.offsetMin = Vector2.zero;
        rawImg.rectTransform.offsetMax = Vector2.zero;
        
        GameObject emptyObj = CreateText(viewerPage.transform, "NO SCANS AVAILABLE", new Vector2(0,0), 30).gameObject;
        
        GameObject sidebar = new GameObject("Sidebar");
        sidebar.transform.SetParent(viewerPage.transform, false);
        Image sbImg = sidebar.AddComponent<Image>();
        sbImg.color = new Color(0.1f, 0.1f, 0.1f);
        RectTransform sbRT = sidebar.GetComponent<RectTransform>();
        sbRT.anchorMin = new Vector2(0.8f, 0);
        sbRT.anchorMax = new Vector2(1, 1);
        sbRT.offsetMin = Vector2.zero; sbRT.offsetMax = Vector2.zero;

        Slider wS = CreateSlider(sidebar.transform, new Vector2(0, 100));
        CreateText(sidebar.transform, "Window (Contrast)", new Vector2(0, 120), 12);
        Slider lS = CreateSlider(sidebar.transform, new Vector2(0, 50));
        CreateText(sidebar.transform, "Level (Bright)", new Vector2(0, 70), 12);
        
        Scrollbar stackScroller = CreateScrollbar(viewerPage.transform, new Vector2(-400, 0)); // Move left
        var infoTxt = CreateText(sidebar.transform, "Info", new Vector2(0, -100), 12);
        
        var presetDrop = CreateDropdown(sidebar.transform, new Vector2(0, 200));

        SerializedObject viewSO = new SerializedObject(viewer);
        viewSO.FindProperty("sliceDisplay").objectReferenceValue = rawImg;
        viewSO.FindProperty("stackScroll").objectReferenceValue = stackScroller;
        viewSO.FindProperty("sliceInfoText").objectReferenceValue = infoTxt;
        viewSO.FindProperty("windowSlider").objectReferenceValue = wS;
        viewSO.FindProperty("levelSlider").objectReferenceValue = lS;
        viewSO.FindProperty("presetDropdown").objectReferenceValue = presetDrop;
        viewSO.FindProperty("emptyStateObject").objectReferenceValue = emptyObj;
        viewSO.FindProperty("displayParamsObject").objectReferenceValue = sidebar;
        viewSO.ApplyModifiedProperties();

        Button viewerBack = CreateButton(viewerPage.transform, "< BACK", new Vector2(-400, 250));

        Debug.Log("COMPLETED ENHANCED SETUP. Please manually wire the buttons (Dashboard & Viewers) as per README.");
    }

    // Helpers
    private static GameObject CreatePage(Transform parent, string name, Color bg)
    {
        GameObject page = new GameObject(name);
        page.transform.SetParent(parent, false);
        RectTransform rt = page.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        Image img = page.AddComponent<Image>();
        img.color = bg;
        return page;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string content, Vector2 pos, float size = 20)
    {
        GameObject t = new GameObject("Text " + content);
        t.transform.SetParent(parent, false);
        var txt = t.AddComponent<TextMeshProUGUI>();
        txt.text = content;
        txt.fontSize = size;
        txt.alignment = TextAlignmentOptions.Center;
        t.GetComponent<RectTransform>().anchoredPosition = pos;
        return txt;
    }

    private static TMP_InputField CreateInput(Transform parent, string placeholder, Vector2 pos)
    {
        GameObject t = new GameObject("Input " + placeholder);
        t.transform.SetParent(parent, false);
        Image bg = t.AddComponent<Image>();
        bg.color = Color.white;
        var input = t.AddComponent<TMP_InputField>();
        input.textComponent = CreateText(t.transform, "", Vector2.zero).GetComponent<TextMeshProUGUI>();
        input.textComponent.color = Color.black;
        input.textViewport = input.textComponent.GetComponent<RectTransform>();
        var ph = CreateText(t.transform, placeholder, Vector2.zero).GetComponent<TextMeshProUGUI>();
        ph.color = new Color(0.5f, 0.5f, 0.5f);
        input.placeholder = ph;
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(120, 30);
        t.GetComponent<RectTransform>().anchoredPosition = pos;
        return input;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 pos)
    {
        GameObject t = new GameObject("Btn " + label);
        t.transform.SetParent(parent, false);
        Image bg = t.AddComponent<Image>();
        bg.color = new Color(0.8f, 0.8f, 0.8f);
        var btn = t.AddComponent<Button>();
        btn.targetGraphic = bg;
        CreateText(t.transform, label, Vector2.zero, 14).color = Color.black;
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 30);
        t.GetComponent<RectTransform>().anchoredPosition = pos;
        return btn;
    }

    private static Slider CreateSlider(Transform parent, Vector2 pos)
    {
        GameObject t = new GameObject("Slider");
        t.transform.SetParent(parent, false);
        var s = t.AddComponent<Slider>();
        Image bg = t.AddComponent<Image>();
        bg.color = Color.gray;
        s.targetGraphic = bg;
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(150, 20);
        t.GetComponent<RectTransform>().anchoredPosition = pos;
        return s;
    }
    
    private static Scrollbar CreateScrollbar(Transform parent, Vector2 pos)
    {
         GameObject t = new GameObject("Scrollbar");
        t.transform.SetParent(parent, false);
        Image bg = t.AddComponent<Image>();
        bg.color = Color.gray;
        var s = t.AddComponent<Scrollbar>();
        s.targetGraphic = bg;
        s.handleRect = bg.rectTransform; 
         t.GetComponent<RectTransform>().sizeDelta = new Vector2(20, 300);
         t.GetComponent<RectTransform>().anchoredPosition = pos;
         s.direction = Scrollbar.Direction.BottomToTop;
         return s;
    }

    private static TMP_Dropdown CreateDropdown(Transform parent, Vector2 pos)
    {
        GameObject t = new GameObject("Dropdown");
        t.transform.SetParent(parent, false);
        Image bg = t.AddComponent<Image>();
        bg.color = Color.white;
        var d = t.AddComponent<TMP_Dropdown>();
        d.targetGraphic = bg;
        d.options.Add(new TMP_Dropdown.OptionData("Protocol A"));
        var l = CreateText(t.transform, "Option", Vector2.zero).GetComponent<TextMeshProUGUI>();
        l.color = Color.black;
        d.captionText = l;
        t.GetComponent<RectTransform>().sizeDelta = new Vector2(150, 30);
        t.GetComponent<RectTransform>().anchoredPosition = pos;
        return d;
    }
}
#endif
