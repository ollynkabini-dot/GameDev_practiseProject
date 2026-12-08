using UnityEngine;

public class ResetBackground : MonoBehaviour
{
    private Vector3 startPos;
    public float repeatingWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        repeatingWidth = GetComponent<BoxCollider>().size.x /2;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < startPos.x - repeatingWidth){
            
            transform.position = startPos;
        }
    }
}
