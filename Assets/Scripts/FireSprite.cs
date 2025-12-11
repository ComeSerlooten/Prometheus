using UnityEngine;

public class FireSprite : MonoBehaviour
{
    [SerializeField] private GameObject phase1;
    [SerializeField] private GameObject phase2;
    [SerializeField] private GameObject phase3;
    
    public void SetPhase(int phase)
    {
        switch (phase)
        {
            default : 
                phase1.SetActive(true);
                phase2.SetActive(false);
                phase3.SetActive(false);
                break;
            
            case(2):
                phase1.SetActive(false);
                phase2.SetActive(true);
                phase3.SetActive(false);
                break;
            
            case(3):
                phase1.SetActive(false);
                phase2.SetActive(false);
                phase3.SetActive(true);
                break;
        }
    }
}
