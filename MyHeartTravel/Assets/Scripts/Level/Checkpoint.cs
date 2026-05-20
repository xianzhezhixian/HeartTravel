using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Animator anim;
    public string id;
    public bool activationStatus;
    public GameObject light2D;

    private void Start()
    {
        anim = GetComponent<Animator>();
        light2D.SetActive(false);
    }

    [ContextMenu("Generate checkpoint ID")]
    private void GenerateId()
    {
        id = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Player>() != null)
        {
            ActivateCheckpoint();
            light2D.SetActive(true);
        }
    }

    public void ActivateCheckpoint()
    {
        if(!activationStatus)
            AudioManager.instance.PlaySFX(10);
        activationStatus = true;
        anim.SetBool("active", true);
    }
}
