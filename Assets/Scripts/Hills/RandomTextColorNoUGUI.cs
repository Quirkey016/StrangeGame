using TMPro;
using UnityEngine;
using System.Collections;


public class RandomTextColorNoUGUI : MonoBehaviour
{
    public TextMeshPro textMesh;
    // Start is cal led once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine("ChangeColor");
    }
    
    IEnumerator ChangeColor()
    {
        textMesh.color = Random.ColorHSV();   
        yield return new WaitForSeconds(Random.Range(0f, 2f));

   
        StartCoroutine("ChangeColor");
    }
}

