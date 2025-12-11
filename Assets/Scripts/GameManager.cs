using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [SerializeField] private int phase = 1;
    private bool playing = false;
    private float tickTime = 0;
    private float gameTime = 0;
    [SerializeField] private float totalTime;
    [SerializeField] private Slider timeBar;
    [SerializeField] private Image timeBarImg;
    [SerializeField] private Color phase1Color;
    [SerializeField] private Color phase2Color;
    [SerializeField] private Color phase3Color;

    //[SerializeField] private List<DangerSource> sources = new List<DangerSource>();
    [SerializeField] private DangerSource waterSource;
    [SerializeField] private DangerSource windSource;
    [SerializeField] private DangerSourceLogs woodSource;
    [Space] 
    [SerializeField] private FireSprite fire;

    [SerializeField] private List<GameObject> lightningSequence = new List<GameObject>();

    private int nullPicks = 0;
    private int maxNullPicks = 3;
    [Space] 
    [SerializeField] private int missLossScore = 50;
    [SerializeField] private int hitScore = 10;
    [SerializeField] private int goodScore = 15;
    [SerializeField] private int perfectScore = 25;
    [SerializeField] private int comboScore = 5;
    [SerializeField] private int comboInterval = 5;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private Transform scoreHoverPos;
    
    private int currentCombo = 0;
    private int currentScore = 0;
    
    
    public float PhaseSpeed
    {
        get {
            switch(phase)
            {
                case 1: return 1;
                case 2: return 1.25f;
                case 3: return 1.5f;
                default: return 1;
            }
        }
    }

    public float PhaseDelay
    {
        get {
            switch(phase)
            {
                case 1: return 2f;
                case 2: return 1.5f;
                case 3: return 1f;
                default: return 1;
            }
        }
    }

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Play();
    }

    [ContextMenu("Manual Play")]
    public void Play()
    {
        StartCoroutine(InitSequence());
    }

    private IEnumerator InitSequence()
    {
        yield return new WaitForSeconds(3f);
        
        lightningSequence[0].SetActive(true);
        yield return new WaitForSeconds(.1f);
        lightningSequence[0].SetActive(false);
        lightningSequence[1].SetActive(true);
        yield return new WaitForSeconds(.1f);
        lightningSequence[1].SetActive(false);
        yield return new WaitForSeconds(.1f);
        lightningSequence[2].SetActive(true);

        yield return new WaitForSeconds(.1f);
        lightningSequence[2].SetActive(false);
        lightningSequence[3].SetActive(true);

        yield return new WaitForSeconds(.1f);
        lightningSequence[3].SetActive(false);
        fire.gameObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        playing = true;
        
        
        yield break;
    }

    private void PickSpawns()
    {
        int amount = 0;
        if (Random.Range(0, 2) == 0 || nullPicks >= maxNullPicks)
        {
            amount++;
            if (Random.Range(0, 3) == 0)
            {
                amount++;
                if (Random.Range(0, 3) == 0) amount++;
            }
        }
        
        List<string> strArray = new List<string>();
        
        switch (amount)
        {
            default:
                nullPicks++; 
                return;
            
            case(1): strArray = new List<string> { "001", "010", "100" };
                break;    
            case(2): strArray = new List<string> { "011", "101", "110" };
                break;
            case(3): strArray = new List<string> { "111", "111", "111" };
                break;
        }

        nullPicks = 0;
        string pick = strArray[Random.Range(0, 3)];
        
        if(pick[0]=='1') waterSource.ReceiveSendSignal();
        if(pick[1]=='1') windSource.ReceiveSendSignal();
        if(pick[2]=='1') woodSource.ReceiveSendSignal();
    }

    public void GetHitInfo(HitType type)
    {
        int scoreChange = 0;
        switch(type)
        {
            case HitType.Miss:
                currentCombo = 0;
                scoreChange -= missLossScore;
                break;
            case HitType.Empty:
                currentCombo = 0;
                break;
            case HitType.Hit:
                currentCombo++;
                scoreChange += hitScore;

                break;
            case HitType.Good:
                currentCombo++;
                scoreChange += goodScore;
                break;
            case HitType.Perfect:
                currentCombo++;
                scoreChange += perfectScore;
                break;
        }

        if (comboScore >= 5)
        {
            scoreChange += Mathf.FloorToInt((float)currentCombo / comboInterval) * comboScore;
        }
        
        if(scoreChange !=0) HitTextDisplayer.instance.SpawnText(scoreHoverPos.position, scoreChange.ToString());

        currentScore += scoreChange;

        comboText.text = "Combo : " + currentCombo.ToString();
        scoreText.text = "Score : " + currentScore.ToString();
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
    
    // Update is called once per frame
    void Update()
    {

        if (playing)
        {
            tickTime += Time.deltaTime;

            if (tickTime > PhaseDelay)
            {
                tickTime -= PhaseDelay;
                PickSpawns();
            }


            gameTime += Time.deltaTime;
            float ratio = gameTime / totalTime;
            timeBar.value = ratio;

            phase = Mathf.CeilToInt(ratio * 3);
            switch(phase)
            {
                default : timeBarImg.color = phase1Color; break;
                case(2) : timeBarImg.color = phase2Color; break;
                case(3) : timeBarImg.color = phase3Color; break;
            }
            fire.SetPhase(phase);

            if (ratio > 1) playing = false;
        }
    }
}

public enum HitType
{
Miss,
Empty,
Hit,
Good,
Perfect
}
