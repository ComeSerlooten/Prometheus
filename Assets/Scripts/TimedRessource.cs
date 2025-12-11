using UnityEngine;

public class TimedRessource : MonoBehaviour
{
    public GameObject mainVisual;
    public GameObject secVisual;
    
    public void DeleteSelf()
    {Destroy(this.gameObject);}
}
