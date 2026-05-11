using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private GameObject cam;

    [SerializeField]private float parallaxEffect;

    private float xPosition;
    private float length;
    void Start()
    {
        cam = GameObject.Find("Main Camera");
        //获取SpriteRenderer边界框bounds,接着从边界框中获取其在x轴方向上的大小
        length = GetComponent<SpriteRenderer>().bounds.size.x;

        xPosition = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {

        float distanceMoved = cam.transform.position.x * (1-parallaxEffect);
        float distanceToMove = cam.transform.position.x * parallaxEffect;

        transform.position = new Vector3(xPosition + distanceToMove, transform.position.y, transform.position.z);
        if (distanceMoved > xPosition + length)
            xPosition = xPosition + length;
        else if(distanceMoved < xPosition - length)
            xPosition = xPosition - length;
    }
}
