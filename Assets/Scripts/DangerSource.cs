using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DangerSource : MonoBehaviour
{
    [SerializeField] protected GameObject ressourcePrefab;
    [SerializeField] protected List<Transform> pathPositionArrive = new List<Transform>();
    [SerializeField] private List<Transform> pathPositionHit = new List<Transform>();
    [SerializeField] private List<Transform> pathPositionMiss = new List<Transform>();
    protected Vector3[] arrivePath;
    private Vector3[] hitPath;
    private Vector3[] missPath;
    [SerializeField] private float arrivePathTime = 1f;
    [SerializeField] private float hitPathTime = 2f;
    [SerializeField] private float missPathTime = 2f;
    [Space] 
    [SerializeField] private Transform hitTextPos;
    [SerializeField] private Transform perfectHitPosition;
    [SerializeField] private float perfectHitDist = .5f;
    [SerializeField] private float goodHitDist = 1f;

    [Space] 
    [SerializeField] private Transform scaledIndicator;
    
    private List<TimedRessource> ressourceInRange = new List<TimedRessource>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        scaledIndicator.gameObject.SetActive(false);
        arrivePath = new Vector3[pathPositionArrive.Count];
        for (int i = 0; i < pathPositionArrive.Count; i++)
        {
            arrivePath[i] = pathPositionArrive[i].position;
        }
        
        hitPath = new Vector3[pathPositionHit.Count];
        for (int i = 0; i < pathPositionHit.Count; i++)
        {
            hitPath[i] = pathPositionHit[i].position;
        }
        
        missPath = new Vector3[pathPositionMiss.Count];
        for (int i = 0; i < pathPositionMiss.Count; i++)
        {
            missPath[i] = pathPositionMiss[i].position;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        TimedRessource res = col.gameObject.GetComponent<TimedRessource>();
        if (res)
        {
            ressourceInRange.Add(res);
            scaledIndicator.gameObject.SetActive(true);

        }
    }
    
    private void OnTriggerExit2D(Collider2D col)
    {
        TimedRessource res = col.gameObject.GetComponent<TimedRessource>();
        if (res)
        {

            ressourceInRange.Remove(res);

            if (ressourceInRange.Count == 0) scaledIndicator.gameObject.SetActive(false);
        }
    }

    public virtual void ReceiveSendSignal()
    {
        GameObject newRes = Instantiate(ressourcePrefab, pathPositionArrive[0].position, Quaternion.identity);
        SendRessource(newRes);
    }

    public void SendRessource(GameObject newRes)
    {
        newRes.transform.DOPath(arrivePath, arrivePathTime, PathType.Linear).SetEase(Ease.Linear).OnComplete(() =>
        {
            newRes.transform.DOPath(missPath, missPathTime, PathType.Linear).SetEase(Ease.Linear).OnComplete(() =>
            {
                //Miss Behaviour
                GameManager.instance.GetHitInfo(HitType.Miss);
                Destroy(newRes.GetComponentInChildren<SimpleSpriteLoop>());
                Destroy(newRes); //temp Kill
            });
        });
    }

    public void HitRessource()
    {
        if (ressourceInRange.Count > 0)
        {
            Vector3 resPos = ressourceInRange[0].transform.position;
            
        
            float dist = Vector3.Distance(resPos, perfectHitPosition.position);
        
            //Send Res to hitPath
            TimedRessource newRes = ressourceInRange[0];
            GameObject resObj = newRes.gameObject;
            resObj.transform.DOKill();
            resObj.transform.DOPath(hitPath, hitPathTime, PathType.Linear).SetEase(Ease.Linear).OnComplete(() =>
            {
                //Hit land Behaviour
                Destroy(resObj.GetComponentInChildren<SimpleSpriteLoop>());
                Destroy(resObj); //temp Kill
                //temp Kill
            });
            
            ressourceInRange.RemoveAt(0);

            string text = "";

            if (dist <= perfectHitDist)
            {
                text = "perfect!";
                GameManager.instance.GetHitInfo(HitType.Perfect);
            }
            else if (dist < goodHitDist)
            {
                text = "good";
                GameManager.instance.GetHitInfo(HitType.Good);
            }
            else
            {
                text = "hit";
                GameManager.instance.GetHitInfo(HitType.Hit);

            }

            HitEffect(newRes, text);

        }
        else
        {
            GameManager.instance.GetHitInfo(HitType.Empty);
        }
        
        
    }

    protected virtual void HitEffect(TimedRessource res, string text)
    {
        HitTextDisplayer.instance.SpawnText(hitTextPos.position, text);
    }

    // Update is called once per frame
    protected void Update()
    {
        if (ressourceInRange.Count > 0)
            scaledIndicator.localScale =
                Vector3.one * 
                (Vector3.Distance(perfectHitPosition.position, ressourceInRange[0].transform.position) +.1f);
    }
}
