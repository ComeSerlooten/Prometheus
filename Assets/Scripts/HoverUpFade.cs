using System;
using TMPro;
using UnityEngine;

public class HoverUpFade : MonoBehaviour
{
    [SerializeField] private float upSpeed = .5f;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private TextMeshProUGUI textObj;
    private float time = 0;

    public void SetText(string text)
    {
        textObj.text = text;
    }

    private void Update()
    {
        time += Time.deltaTime;
        if(time > lifetime) Destroy(this.gameObject);
        
        transform.position += Vector3.up * (upSpeed * Time.deltaTime);

        float a = textObj.color.a;
        a -= Time.deltaTime / lifetime;
        textObj.color = new Color(textObj.color.r, textObj.color.g, textObj.color.b, a);
    }
}
