using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waves : MonoBehaviour
{

    public GameObject waves;

    public Transform waveStartingHieght;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveStartingHieght = waves.GetComponent<Transform>();
        StartCoroutine("MoveToNextPosition");
    }

    IEnumerator MoveToNextPosition()
    {
        var currentPosition = transform.position;
        var targetPosition =
            new Vector3(transform.position.x, transform.position.y + Random.Range(-2f, 2f), transform.position.z);
        if (targetPosition.y > waveStartingHieght.position.y + 2.5f){
            targetPosition.y = waveStartingHieght.position.y + 2.5f;
        }

        transform.position = Vector3.Lerp(currentPosition, targetPosition, Random.Range(0.1f,5f));
        
        yield return new WaitForSeconds(Random.Range(1f, 2f));
        StartCoroutine("MoveToOriginalPosition");


    }
    IEnumerator MoveToOriginalPosition()
    {
        var currentPosition = transform.position;
        var targetPosition = waveStartingHieght.position;
        transform.position = Vector3.Lerp(currentPosition, targetPosition,  Random.Range(0.1f,5f));
       
        yield return new WaitForSeconds(Random.Range(1f, 2f));

        StartCoroutine("MoveToNextPosition");


    }
}
