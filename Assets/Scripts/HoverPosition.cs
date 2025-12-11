using UnityEngine;

public class HoverPosition : MonoBehaviour
{
    [SerializeField] private float amplitude = 1f;

    [SerializeField] private float frequency = .5f;
    private Vector3 startPos;
    private float time = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime * frequency;
        if(time>2*Mathf.PI) time-= 2*Mathf.PI;
        transform.position = startPos + Vector3.up * (Mathf.Sin(time) * amplitude);
    }
}
