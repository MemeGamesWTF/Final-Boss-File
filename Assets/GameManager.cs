using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Static instance for the singleton
    public static GameManager Instance { get; private set; }

    public int GameID = 0;

    public GameObject GameOverScreen, GameWinScreen, InfoScreen;
    public GameObject  Information;
    public bool GameState = false;
    public BasePlayer Player;

    private ScoreObj Score;
    public GameObject[] face;
    public Transform[] spawnPoints;
    public float spawnDelay = 1f;
    public int[] scoreThresholds = new int[] { 50, 200 };
    private int unlockedCount = 1;




    public ParticleSystem poff;
    private List<GameObject> spawnedFaces = new List<GameObject>();

    public GameObject OldGame;
    public GameObject NewGame;

    public Text ScoreText;
    private int currentScore;

    public AudioSource GameOverReal;
    public AudioSource GameOverCartoon;
    public AudioSource Coin;
    public AudioSource Tap;
    public AudioSource UISound;

    public ParticleSystem damage;
    public AudioSource Shoot;
    public AudioSource Explo;

    public int maxSpawn = 60;       // set in inspector or here
    private int totalSpawned = 0;


    public GameObject FinalBoss;
    public GameObject FinalBossSP;

    // tracks whether final boss has already been spawned this run
    private bool bossSpawned = false;
    // reference to the instantiated boss so we can destroy it on reset
    private GameObject spawnedBoss = null;

    public AudioSource bgMusic;

    [DllImport("__Internal")]
    private static extern void SendScore(int score, int game);

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Another instance of GameManager already exists. Destroying this instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scenes
    }

    private void Start()
    {
        InfoScreen.SetActive(true);
        StartCoroutine(SpawnFacesCoroutine());
        unlockedCount = 1;
    }

    void Update()
    {
        if (!GameState)
            return;


    }

    public void PlayGame()
    {
        
        Time.timeScale = 1;
        Information.SetActive(false);
    }
    public void PauseGame()
    {

        Information.SetActive(true);
        StartCoroutine(Pause());
    }
    public void uiSound()
    {
        UISound.Play();
    }

    IEnumerator Pause()
    {
 

        // Wait for a specified duration (adjust the delay as needed)
        yield return new WaitForSeconds(0.2f);
        Time.timeScale = 0;


    }


    IEnumerator SpawnFacesCoroutine()
    {
        while (true)
        {
            if (GameState)
            {
                // If we've already spawned the maximum allowed, spawn final boss once,
                // then stop spawning normal faces (but keep coroutine alive).
                if (totalSpawned >= maxSpawn)
                {
                    if (!bossSpawned)
                    {
                        if (FinalBoss != null && FinalBossSP != null)
                        {
                            Vector3 bossPos = FinalBossSP.transform.position;
                            spawnedBoss = Instantiate(FinalBoss, bossPos, Quaternion.identity);
                            spawnedFaces.Add(spawnedBoss); // so DestroyAllSpawnedFaces() also clears it
                            bossSpawned = true;

                            Debug.Log("Final Boss spawned at FinalBossSP!");
                        }
                        else
                        {
                            Debug.LogWarning("FinalBoss or FinalBossSP is not assigned in the inspector.");
                        }
                    }

                    // Stop spawning normal faces from now on — keep coroutine alive so reset works cleanly.
                    yield return null;
                    continue;
                }

                // ensure there is at least one face prefab
                if (face.Length == 0)
                {
                    Debug.LogWarning("No face prefabs assigned!");
                    yield return new WaitForSeconds(spawnDelay);
                    continue;
                }

                // Ensure there is at least one spawn point available
                if (spawnPoints.Length > 0)
                {
                    Shoot.Play();

                    // choose a random spawn point
                    int spawnIndex = Random.Range(0, spawnPoints.Length);

                    // clamp the max spawnable index to the current unlockedCount
                    int maxExclusive = Mathf.Clamp(unlockedCount, 1, face.Length);

                    // pick a random face index from 0 .. maxExclusive-1
                    int randomIndex = Random.Range(0, maxExclusive);
                    GameObject randomFace = face[randomIndex];

                    // Only instantiate if we haven't reached the cap
                    if (totalSpawned < maxSpawn)
                    {
                        GameObject spawnedFace = Instantiate(randomFace, spawnPoints[spawnIndex].position, Quaternion.identity);
                        spawnedFaces.Add(spawnedFace);
                        totalSpawned++;

                        Debug.Log($"Spawned {totalSpawned}/{maxSpawn}");
                    }
                }
                else
                {
                    // Debug.LogWarning("No spawn points assigned!");
                }
                yield return new WaitForSeconds(spawnDelay);
            }
            else
            {
                yield return null;
            }
        }
    }



    private void DestroyAllSpawnedFaces()
    {
        foreach (GameObject faceObj in spawnedFaces)
        {
            if (faceObj != null)
            {
                Destroy(faceObj);
            }
        }
        spawnedFaces.Clear();
    }

    public void GameWin()
    {
        DestroyAllSpawnedFaces();
      //  FinalBoss.SetActive(false);
        GameState = false;
        GameWinScreen.SetActive(true);
        Debug.Log(currentScore);
        SendScore(currentScore, 174);
    }

    public void GameOVer()
    {
        DestroyAllSpawnedFaces();
        GameState = false;
        GameOverScreen.SetActive(true);
        Debug.Log(currentScore);
        bgMusic.Pause();

        // Use real?time waiting so it still counts even if Time.timeScale == 0
        StartCoroutine(ResumeBgMusicAfterDelay());


        SendScore(currentScore, 174);
    }

    private IEnumerator ResumeBgMusicAfterDelay()
    {
        // Wait in real time (ignores timeScale)
        yield return new WaitForSecondsRealtime(2.5f);

        // Only resume if you’re still not in the middle of another GameOver

        bgMusic.UnPause();
    }


    public void GameResetScreen()
    {
        ScoreText.text = "0";
        Score.score = 0;
        currentScore = 0;
        InfoScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        GameWinScreen.SetActive(false);
        GameState = true;
        Player.Reset();

        totalSpawned = 0;
        unlockedCount = 1;

        bossSpawned = false;
        spawnedBoss = null;
    }

    public void AddScore()
    {


        if (int.TryParse(ScoreText.text, out currentScore))
        {
            currentScore += 10;
            ScoreText.text = currentScore.ToString();
            CheckUnlock();
        }
        else
        {

            ScoreText.text = "0";
        }
    }

    private void CheckUnlock()
    {
        // unlockedCount starts at 1 meaning only face[0] allowed
        // scoreThresholds[0] is the score required to unlock face[1], etc.
        // loop in case one score jump crosses multiple thresholds
        while (unlockedCount < face.Length && unlockedCount - 1 < scoreThresholds.Length && currentScore >= scoreThresholds[unlockedCount - 1])
        {
            unlockedCount++;
            Debug.Log($"Unlocked faces up to index {unlockedCount - 1} (unlockedCount={unlockedCount})");
        }
    }


    public void AddScore(float f)
    {
        Score.score += f;
    }



    //HELPER FUNTION TO GET SPAWN POINT
    public Vector2 GetRandomPointInsideSprite(SpriteRenderer SpawnBounds)
    {
        if (SpawnBounds == null || SpawnBounds.sprite == null)
        {
            Debug.LogWarning("Invalid sprite renderer or sprite.");
            return Vector2.zero;
        }

        Bounds bounds = SpawnBounds.sprite.bounds;
        Vector2 randomPoint = new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y)
        );

        // Transform local point to world space
        return SpawnBounds.transform.TransformPoint(randomPoint);
    }


    public struct ScoreObj
    {
        public float score;
    }
}
