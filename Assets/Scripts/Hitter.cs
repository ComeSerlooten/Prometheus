using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Hitter : MonoBehaviour
{
    [SerializeField] private DangerSource source;
    [SerializeField] private List<KeyCode> keys = new List<KeyCode>();
    [SerializeField] private Transform basePos;
    [SerializeField] private Transform movedPos;
    
    [SerializeField] private Transform movePad;
    
    [SerializeField] public UnityEvent onMove;
    [SerializeField] public UnityEvent onReturn;

    [SerializeField] private bool canHit = true;
    
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
    }

    private bool GetKeyDown()
    {
        foreach (KeyCode kc in keys)
        {
            if (Input.GetKey(kc)) return true;
        }

        return false;
    }

    private void DoMove()
    {
        float speed = GameManager.instance.PhaseDelay/2f - .05f;
        
        movePad.position = basePos.position;
        movePad.rotation = basePos.rotation;
        canHit = false;
        onMove.Invoke();
        
        movePad.DORotate(movedPos.rotation.eulerAngles, .1f).SetEase(Ease.OutSine);
        movePad.DOMove(movedPos.position, .1f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            source.HitRessource();
            
            movePad.DORotate(basePos.rotation.eulerAngles, speed-.2f).SetEase(Ease.OutSine).SetDelay(.1f);
            movePad.DOMove(basePos.position, speed-.2f).SetEase(Ease.OutSine).SetDelay(.1f).OnComplete(() =>
            {
                onReturn.Invoke();
                canHit = true;
            });
        });


    }
        
    // Update is called once per frame
    void Update()
    {
        if (canHit && GetKeyDown())
        {
            DoMove();
        }
    }
}
