using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DangerSourceLogs : DangerSource
{
    [Space]
    [SerializeField] private GameObject cavemanPrefab;
    [SerializeField] private List<Transform> pathPositionCaveman = new List<Transform>();
    [SerializeField] private Vector3 cavemanOffset = new Vector3(0, -.5f, 0);
    private Vector3[] cavePath;
    private Vector3[] cavemanPath;
    [SerializeField] private float cavePathTime = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
        cavePath = new Vector3[pathPositionCaveman.Count];
        cavemanPath = new Vector3[pathPositionCaveman.Count];
        for (int i = 0; i < pathPositionCaveman.Count; i++)
        {
            cavePath[i] = pathPositionCaveman[i].position;
            cavemanPath[i] = pathPositionCaveman[i].position + cavemanOffset;
        }

    }
    
    public override void ReceiveSendSignal()
    {
        GameObject newRes = Instantiate(ressourcePrefab, cavePath[0], Quaternion.identity);
        GameObject newCaveman = Instantiate(cavemanPrefab, cavemanPath[0] + cavemanOffset, Quaternion.identity);

        newRes.transform.DOPath(cavePath, cavePathTime, PathType.Linear).OnComplete(() => { SendRessource(newRes);});
        newCaveman.transform.DOPath(cavemanPath, cavePathTime, PathType.Linear).OnComplete(() =>
        {
            newCaveman.GetComponentInChildren<SimpleSpriteLoop>().enabled = false;
            newCaveman.GetComponentInChildren<SpriteSwitch>().Switch();
            newCaveman.transform.DOMove(newCaveman.transform.position, .5f).OnComplete(()=>Destroy(newCaveman));
        });
        
        //SendRessource(newRes);
    }

    protected override void HitEffect(TimedRessource res, string text)
    {
        base.HitEffect(res, text);
        res.mainVisual.SetActive(false);
        res.secVisual.SetActive(true);
    }
}
