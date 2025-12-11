using UnityEngine;

public class SpriteSwitch : MonoBehaviour
{
    private int val = 0;
    [SerializeField] private Sprite sprite0;
    [SerializeField] private Sprite sprite1;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetSprite0()
    {
        val = 0;
        spriteRenderer.sprite = sprite0;
    }
    
    public void SetSprite1()
    {
        val = 1;
        spriteRenderer.sprite = sprite1;
    }

    public void Switch()
    {
        if (val == 1) SetSprite0();
        else SetSprite1();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
