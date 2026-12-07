using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("Data")]
    public bool tutorial = true; //if true, trigger tutorial
    public bool promptTutorial = true; //on first time load, for prompting player if they want tutorial
    public bool endless;

    public List<string> taskList; //list of strings to describe tasks
    [SerializeField] private string currentTask1;
    [SerializeField] private string currentTask2;

    public List<bool> doneTasks; //list of bools to check if tasks done
    [SerializeField] private int taskNumber;
    [SerializeField] private bool task1Complete;
    [SerializeField] private bool task2Complete;
    [SerializeField] private string scene; //what scene are we currently in

    [Header("Display")]
    [SerializeField] private GameObject WorldUICanvas; //World UI Canvas, the child objects can then be accessed, Goes Canvas > Mech, Shop, DB, LevelSelect
    [SerializeField] private GameObject promptPanel; //panel that prompts about tutorial, asks if you want to see tutorial; yes triggers tutorial true and no sets it false
    [SerializeField] private GameObject FinishPanel; //panel for when you finish tutorial

    [SerializeField] private GameObject HangarHUD; //HUD in hangar, child game object goes Header, Task1(Task > CheckBox > Checkmark, Task String), Task2(Task > CheckBox > Checkmark, Task String)

    [SerializeField] private GameObject checkBox1;
    [SerializeField] private GameObject task1;

    [SerializeField] private GameObject checkBox2;
    [SerializeField] private GameObject task2;

    [Header("References")]
    [SerializeField] private CameraControl cameraControl;
    [SerializeField] private Inventory inventory;
    [SerializeField] private SaveData saveData;
    [SerializeField] private GameObject battleTutorial;

    public void InitHangar()
    {
        if (WorldUICanvas == null) { WorldUICanvas = GameObject.Find("TutorialWorldCanvas"); }
        if (HangarHUD == null)
        {
            GameObject temp = GameObject.Find("TutorialScreenCanvas");
            HangarHUD = temp.transform.GetChild(0).gameObject;
            promptPanel = temp.transform.GetChild(1).gameObject;
            FinishPanel = temp.transform.GetChild(2).gameObject;
        }

        if (checkBox1 == null)
        {
            GameObject temp = HangarHUD.transform.GetChild(1).gameObject; //Task1 game object
            checkBox1 = temp.transform.GetChild(0).gameObject; //checkbox (1) game object
            task1 = temp.transform.GetChild(1).gameObject; //checkbox text (1) gameObject
        }

        if (checkBox2 == null)
        {
            GameObject temp = HangarHUD.transform.GetChild(2).gameObject; //Task2 game object
            checkBox2 = temp.transform.GetChild(0).gameObject; //checkbox (2) game object
            task2 = temp.transform.GetChild(1).gameObject; //checkbox text (1) gameObject
        }

        if (inventory == null) { inventory = gameObject.GetComponent<Inventory>(); endless = inventory.endless; }

        if (cameraControl == null)
        {
            GameObject temp = GameObject.Find("Main Camera");
            cameraControl = temp.GetComponent<CameraControl>();
        }

        if (doneTasks.Count < taskList.Count) { doneTasks = new List<bool>(new bool[taskList.Count]); }
    }

    public void OnLevelWasLoaded()
    {
        scene = SceneManager.GetActiveScene().name;
        if (scene == "HangarLevel") { InitHangar(); }
        if (scene == "HangarLevel" && promptTutorial && tutorial) { promptPanel.SetActive(true); HangarHUD.SetActive(false); }
        if (scene == "HangarLevel" && !promptTutorial && tutorial) { TriggerTutorial(); }
        if (scene == "BattleSceneTest" && tutorial && inventory.battleNum < 1) { InitBattleTutorial(); battleTutorial.SetActive(true); }
        else if (scene == "BattleSceneTest") { InitBattleTutorial(); battleTutorial.SetActive(false); }
    }

    private void InitBattleTutorial()
    {
        if (battleTutorial == null) { battleTutorial = GameObject.FindWithTag("BattleTutorial"); }
    }
    public void Update()
    {
        if (scene == "HangarLevel" && !promptTutorial && tutorial) { HangarHUD.SetActive(true); CheckTaskList(); UpdateTaskListUI(); }
        if (scene == "HangarLevel" && !promptTutorial && !tutorial) { tutorial = false; promptTutorial = false; FinishPanel.SetActive(false); promptPanel.SetActive(false); HangarHUD.SetActive(false); }
    }

    public void TriggerTutorial()
    {
        cameraControl.SetTutorial(true); //make it so camera shows tutorial pop ups when you look at specific areas
        tutorial = true;
        promptTutorial = false;
        promptPanel.SetActive(false);
    }

    public void CloseTutorial()
    {
        tutorial = false;
        promptTutorial = false;
        promptPanel.SetActive(false);
        HangarHUD.SetActive(false);
    }

    public void CheckTaskList() //check what current tasks are
    {
        for (int i = 0; i < doneTasks.Count; i++)
        {
            if (doneTasks[i] == false) { taskNumber = i; break; } //if task is not complete, set it to current task and break
        }

        if (taskNumber % 2 == 0 && taskNumber == 0) //if even, or first element
        {
            currentTask1 = taskList[taskNumber];
            task1Complete = doneTasks[taskNumber];

            currentTask2 = taskList[taskNumber + 1];
            task2Complete = doneTasks[taskNumber + 1];
        }
        else //if odd, or not first element (first element
        {
            currentTask1 = taskList[taskNumber - 1];
            task1Complete = doneTasks[taskNumber - 1];

            currentTask2 = taskList[taskNumber];
            task2Complete = doneTasks[taskNumber];
        }

        if (doneTasks[doneTasks.Count - 1] == true && (scene == "HangarLevel")) { FinishTutorial(); } //if final task is done, finish tutorial
    }

    public void UpdateTaskListUI() //update task hud
    {
        //task 1
        TextMeshProUGUI tmp = task1.GetComponent<TextMeshProUGUI>();
        tmp.text = currentTask1;
        tmp = checkBox1.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
        if (task1Complete) { tmp.text = "X"; }
        else { tmp.text = " "; }

        //task 2
        tmp = task2.GetComponent<TextMeshProUGUI>();
        tmp.text = currentTask2;
        tmp = checkBox2.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
        if (task2Complete) { tmp.text = "X"; }
        else { tmp.text = " "; }
    }

    public void CameraSwipeCheck() { doneTasks[0] = true; SaveTutorialProgress(); }
    public void MechRoomEnterCheck() { doneTasks[1] = true; SaveTutorialProgress(); }
    public void DeckRoomEnterCheck() { doneTasks[2] = true; SaveTutorialProgress(); }
    public void DeckRoomFillDeckCheck() { doneTasks[3] = true; SaveTutorialProgress(); }
    public void ShopEnterCheck() { doneTasks[4] = true; SaveTutorialProgress(); }
    public void LevelSelectEnterCheck() { doneTasks[5] = true; SaveTutorialProgress(); }
    public void WinLevelCheck() { doneTasks[6] = true; SaveTutorialProgress(); }
    public void MechUseCardCheck() { doneTasks[7] = true; SaveTutorialProgress(); }

    public void FinishTutorial()
    {
        FinishPanel.SetActive(true);
        HangarHUD.SetActive(false);
        //tutorial = false;
        //promptTutorial = false;
    }

    public void SaveTutorialProgress()
    {
        int slot = inventory.saveSlot;
        saveData.SaveIntoJson(slot);
    }
}
