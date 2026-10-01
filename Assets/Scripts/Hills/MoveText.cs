using System.Collections;
using UnityEngine;


public class MoveText : MonoBehaviour
{
    private RectTransform rectTransform;

  
        // Define the movement area boundaries (adjust these values based on your canvas size)
        public float minX = -400f;
        public float maxX = 400f;
        public float minY = -200f;
        public float maxY = 200f;

        public float moveSpeed = 3f;
        private Vector2 targetPosition;

        void Start()
        {
            rectTransform = GetComponent<RectTransform>();
            GetNewRandomPosition();
            StartCoroutine("MoveTextT");

        }

       

        IEnumerator MoveTextT()
        {

            if (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) < 1f)
            {
                GetNewRandomPosition();
            }
            rectTransform.anchoredPosition = targetPosition;
            yield return new WaitForSeconds(Random.Range(0f, 10f));

            StartCoroutine("MoveTextT");

        }
        
        void GetNewRandomPosition()
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            targetPosition = new Vector2(randomX, randomY);
        }
    }