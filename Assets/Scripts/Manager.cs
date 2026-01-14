using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Manager : MonoBehaviour
{
    private bool paused;
    public Slider fovSlider;
    public UnityEngine.Camera cam;
    public Gun gun;

    public static Manager Instance;
    [Header ("Score")]

    public int currentscore = 0;
    public TextMeshProUGUI scoreUI;

    [Header("Menu")]

    public TextMeshProUGUI fovValueText;
    public GameObject pauseMenuPanel;
    public GameObject FOVvalue;
    public GameObject FOVname;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(gameObject);
    }
    void Start()
    {
        UpdateScoreUI();
        paused = false;
        // diactivate all pause menu
        fovSlider.gameObject.SetActive(false);
        pauseMenuPanel.gameObject.SetActive(false);
        FOVname.gameObject.SetActive(false);
        FOVvalue.gameObject.SetActive(false);
        //Initiate FOV
        cam.fieldOfView = fovSlider.value;
        fovValueText.text = fovSlider.value.ToString("0");

        fovSlider.onValueChanged.AddListener(UpdateFOV);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!paused)
                PauseGame();
            else
                ResumeGame();
        }
    }

    void UpdateFOV(float value)
    {
        cam.fieldOfView = value;
        fovValueText.text = value.ToString("0");
    }

    void PauseGame()
    {
        paused = true;
        Time.timeScale = 0;
        // Changes cursor mode and makes it visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        //disable ability to shoot and makes all settings visible
        gun.canshoot = false;
        fovSlider.gameObject.SetActive(true);
        pauseMenuPanel.gameObject.SetActive(true);
        FOVname.gameObject.SetActive(true);
        FOVvalue.gameObject.SetActive(true);
    }
    
    void ResumeGame()// this function is reverse from previos one
    {
        paused = false;
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        gun.canshoot = true;
        fovSlider.gameObject.SetActive(false);
        pauseMenuPanel.gameObject.SetActive(false);
        FOVname.gameObject.SetActive(false);
        FOVvalue.gameObject.SetActive(false);
    }
    // this functions adds score and updates ui with it
    public void AddScore(int amount) 
    {
        currentscore += amount;
        UpdateScoreUI();
    }
    public void UpdateScoreUI()
    {
        if (scoreUI != null)
            scoreUI.text = "Score: " + currentscore;
    }
}
