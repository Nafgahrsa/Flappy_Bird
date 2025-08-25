using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public Rigidbody2D rb;
    public float flightstrength;
    public GameHandler logic;
    public bool playerIsAlive = true;
    public AudioSource wings;
    public AudioSource music;
    public ParticleSystem dust;
   
    
    // Start is called before the first frame update
    void Start()
    {

        logic = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameHandler>();
        
        
    }

    // Update is called once per frame
    void Update()
    {

        if (playerIsAlive == false)
        {
            music.Pause();
        }
       
    


        if (Input.GetMouseButtonDown(0) && playerIsAlive)
        {

            wings.Play();
            
            rb.velocity = Vector2.up* flightstrength;

            
            dust.Play();

        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        playerIsAlive = false;
    }



  




}
