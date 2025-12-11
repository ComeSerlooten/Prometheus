using System.Collections.Generic;
using UnityEngine;

public class SimpleSpriteLoop : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<Sprite> sprites = new List<Sprite>();
    private int counter = 0;
    [SerializeField] private float spriteTime = .5f;
    private float time = 0;
    [SerializeField] private bool loop = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer.sprite = sprites[0];
    }

    public void ResetLoop()
    {
        counter = 0;
        spriteRenderer.sprite = sprites[0];
    }
    
    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if (time > spriteTime && (counter < sprites.Count || loop))
        {
            time -= spriteTime;
            spriteRenderer.sprite = sprites[counter];

            counter++;
            if (counter >= sprites.Count && loop) counter -= sprites.Count;

        }
    }
}
