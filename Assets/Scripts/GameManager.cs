using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs the time trial: title screen, timer, finish, crash and restart.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool IsPlaying { get; private set; }

    public float finishZ = 470f;

    // Survives the scene reload so "Play again" skips the title screen.
    private static bool skipTitle;

    private PlayerController truck;
    private float startZ;
    private float raceTime;

    private GameObject titlePanel;
    private GameObject endPanel;
    private GameObject hud;
    private TextMeshProUGUI endHeading;
    private TextMeshProUGUI endBody;
    private TextMeshProUGUI timeText;
    private TextMeshProUGUI speedText;
    private TextMeshProUGUI distanceText;
    private TextMeshProUGUI hintText;

    void Awake()
    {
        Instance = this;
        truck = FindAnyObjectByType<PlayerController>();
        startZ = truck.transform.position.z;
        BuildInterface();

        if (skipTitle) StartRace();
        else titlePanel.SetActive(true);
    }

    void Update()
    {
        if (!IsPlaying)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) OnButton();
            return;
        }

        if (Input.GetKeyDown(KeyCode.R)) Restart();

        raceTime += Time.deltaTime;
        float distanceLeft = Mathf.Max(0f, finishZ - truck.transform.position.z);
        timeText.text = "Time  <b>" + raceTime.ToString("0.0") + " s</b>";
        speedText.text = "<b>" + Mathf.RoundToInt(Mathf.Abs(truck.Speed) * 3.6f) + "</b> km/h";
        distanceText.text = "Finish  <b>" + Mathf.CeilToInt(distanceLeft) + " m</b>";

        if (truck.transform.position.y < -4f) Lose("You drove off the road!");
        else if (truck.transform.position.z >= finishZ) Win();
    }

    void StartRace()
    {
        titlePanel.SetActive(false);
        endPanel.SetActive(false);
        hud.SetActive(true);
        raceTime = 0f;
        IsPlaying = true;
        var cam = FindAnyObjectByType<FollowCamera>();
        if (cam != null) cam.SnapToTarget();
    }

    void Win()
    {
        IsPlaying = false;
        truck.Stop();
        float best = PlayerPrefs.GetFloat("BestTime", 0f);
        bool newBest = best <= 0f || raceTime < best;
        if (newBest)
        {
            best = raceTime;
            PlayerPrefs.SetFloat("BestTime", best);
            PlayerPrefs.Save();
        }
        ShowEnd("Finished!", new Color(0.55f, 0.9f, 0.4f),
            "Your time  <b>" + raceTime.ToString("0.0") + " s</b>\n" +
            (newBest ? "<color=#9be36b>New best time!</color>" : "<size=85%>Best  " + best.ToString("0.0") + " s</size>"));
    }

    public void Lose(string reason)
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        truck.Stop();
        ShowEnd("Crashed!", new Color(1f, 0.5f, 0.4f), reason + "\n<size=85%>Distance  " + Mathf.Max(0, Mathf.RoundToInt(truck.transform.position.z - startZ)) + " m</size>");
    }

    void ShowEnd(string heading, Color color, string body)
    {
        hud.SetActive(false);
        endHeading.text = heading;
        endHeading.color = color;
        endBody.text = body;
        endPanel.SetActive(true);
    }

    void OnButton()
    {
        if (titlePanel.activeSelf) StartRace();
        else if (endPanel.activeSelf) Restart();
    }

    void Restart()
    {
        skipTitle = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void BuildInterface()
    {
        var root = UIKit.CreateCanvas("Game UI");

        hud = UIKit.Group("HUD", root);
        timeText = UIKit.HudText("Time", hud.transform, new Vector2(0, 1), new Vector2(48, -36), TextAlignmentOptions.Left);
        distanceText = UIKit.HudText("Distance", hud.transform, new Vector2(1, 1), new Vector2(-48, -36), TextAlignmentOptions.Right);
        speedText = UIKit.HudText("Speed", hud.transform, new Vector2(1, 0), new Vector2(-48, 36), TextAlignmentOptions.Right);
        speedText.fontSize = 56;
        hintText = UIKit.HudText("Hint", hud.transform, new Vector2(0, 0), new Vector2(48, 36), TextAlignmentOptions.Left);
        hintText.fontSize = 28;
        hintText.text = "C  camera     R  restart";
        hud.SetActive(false);

        titlePanel = UIKit.Panel("Title", root, new Vector2(1000, 640));
        UIKit.Screen(root, titlePanel, "Truck Run", UIKit.Cream, out var intro, "Drive", OnButton);
        intro.text = "Drive to the finish line as fast as you can. Weave past the crates, barrels and cones, watch out for oncoming cars, and stay on the road.\n\n" +
                     "<color=#ffd38a><b>W / S</b>  drive and brake     <b>A / D</b>  steer\n<b>C</b>  driver view     <b>R</b>  restart</color>";
        titlePanel.SetActive(false);

        endPanel = UIKit.Panel("End", root, new Vector2(860, 520));
        endHeading = UIKit.Screen(root, endPanel, "", Color.white, out endBody, "Drive again", OnButton);
        endBody.fontSize = 44;
        endPanel.SetActive(false);
    }
}
