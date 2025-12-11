using System;
using Unity.Mathematics;
using UnityEngine;

public class HitTextDisplayer : MonoBehaviour
{
    public static HitTextDisplayer instance;
    [SerializeField] private GameObject textPrefab;


    private void Awake()
    {
        instance = this;
    }

    public void SpawnText(Vector3 pos, string text)
    {
        HoverUpFade fade = Instantiate(textPrefab, pos, quaternion.identity).GetComponent<HoverUpFade>();
        fade.SetText(text);
    }
}
