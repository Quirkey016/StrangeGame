using TMPro;
using UnityEngine;
using System.Collections;


public class COLORCHANGER : MonoBehaviour
{


    TextMeshProUGUI textMesh;
    // Start is cal led once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
           
        StartCoroutine("ChangeColor");
    }

    // Update is called once per frame
    void Update()
    {
     
    }
    
    IEnumerator ChangeColor()
    {
        textMesh.color = Random.ColorHSV();   
        yield return new WaitForSeconds(Random.Range(0f, 2f));

   
        StartCoroutine("ChangeColor");
    }
}


