using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    private MeshRenderer memsh;

    public float animationSpeed = 1f;


    private void Awake()
    {
        memsh = GetComponent<MeshRenderer>();

    }

    private void Update()
    {
        memsh.material.mainTextureOffset += new Vector2(animationSpeed * Time.deltaTime, 0);
    }
}
