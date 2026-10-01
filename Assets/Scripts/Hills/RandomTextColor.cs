using TMPro;
using UnityEngine;
using System.Collections;


public class RandomTextColor : MonoBehaviour
{
    public TextMeshProUGUI textMesh;
    // Start is cal led once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine("ChangeColor");
    }
    
    IEnumerator ChangeColor()
    {
        textMesh.color = Random.ColorHSV();
        var color = textMesh.color;
        color.r = color.r + Random.Range(0f, 20f);
        textMesh.color = color;   
        yield return new WaitForSeconds(Random.Range(0f, 2f));

   
        StartCoroutine("ChangeColor");
    }
}

