#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject HomeScreen;
    public GameObject ClockManager;
    public GameObject UI_Settings;
    public GameObject UI_Delivery;
    public GameObject UI_Gmail;
    public GameObject UI_Shop;
    public GameObject UI_ListView;
    public GameObject UI_Map;

    [SerializeField]
    private List<GameObject> uiList;

    // Navigation stack
    private Stack<GameObject> navStack = new Stack<GameObject>();
    private GameObject currentOpen = null;

    private void Awake()
    {
        if (uiList == null || uiList.Count == 0)
        {
            uiList = new List<GameObject>
            {
                UI_Settings,
                UI_Delivery,
                UI_Gmail,
                UI_Shop,
                UI_ListView,
                UI_Map
            };
        }
    }

    private void Start()
    {
        foreach (var ui in uiList)
        {
            if (ui != null) ui.SetActive(false);
        }

        HomeScreen?.SetActive(true);
        ClockManager?.SetActive(true);
        currentOpen = null;
        navStack.Clear();
    }

    private void Update()
    {
        bool backPressed = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            backPressed = Keyboard.current.escapeKey.wasPressedThisFrame;
        }
        else
        {
            backPressed = Input.GetKeyDown(KeyCode.Escape);
        }
#else
        backPressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (backPressed)
        {
            OnBackPressed();
        }
    }

    private void OnBackPressed()
    {
        if (currentOpen != null)
        {
            CloseUI(currentOpen);
        }
        else
        {
            Application.Quit();
        }
    }
   
    public void OpenUI(GameObject uiToOpen)
    {
        if (uiToOpen == null) return;
        if (currentOpen == uiToOpen) return;

        if (currentOpen != null && currentOpen != uiToOpen)
        {
            navStack.Push(currentOpen);
        }

        foreach (var ui in uiList)
        {
            if (ui != null) ui.SetActive(false);
        }

        uiToOpen.SetActive(true);
        HomeScreen?.SetActive(false);
        ClockManager?.SetActive(false);

        currentOpen = uiToOpen;
    }

    public void OpenSettings() => OpenUI(UI_Settings);
    public void OpenDelivery() => OpenUI(UI_Delivery);
    public void OpenGmail() => OpenUI(UI_Gmail);
    public void OpenShop() => OpenUI(UI_Shop);
    public void OpenListView() => OpenUI(UI_ListView);
    public void OpenMap() => OpenUI(UI_Map);

    public void CloseUI(GameObject uiToClose)
    {
        if (uiToClose != null) uiToClose.SetActive(false);

        if (navStack.Count > 0)
        {
            var prev = navStack.Pop();
            if (prev != null)
            {
                foreach (var ui in uiList) if (ui != null) ui.SetActive(false);
                prev.SetActive(true);
                currentOpen = prev;
                HomeScreen?.SetActive(false);
                ClockManager?.SetActive(false);
                return;
            }
        }

        currentOpen = null;
        HomeScreen?.SetActive(true);
        ClockManager?.SetActive(true);
    }

    public void CloseAllAndReturnHome()
    {
        foreach (var ui in uiList) if (ui != null) ui.SetActive(false);
        navStack.Clear();
        currentOpen = null;
        HomeScreen?.SetActive(true);
        ClockManager?.SetActive(true);
    }

    public void BackButtonPressed() => CloseUI(currentOpen);
}