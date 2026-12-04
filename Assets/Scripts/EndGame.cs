using UnityEngine;

public class EndGame : MonoBehaviour
{

    [Header("UI")]

    public GameObject endGametext; // Reference to the end game UI panel

    void Start()
    {
        // Ensure the end game text is initially inactive
        if (endGametext != null)
        {
            endGametext.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the player has entered the trigger
        if (other.CompareTag("Player"))
        {
            // Activate the end game text
            if (endGametext != null)
            {
                endGametext.SetActive(true);
            }
        }
    }



    // [Header("Bounce")]
    // public float bounceForce = 1f; // tune this in the inspector

    // void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.collider.CompareTag("Player"))
    //     {

    //         Debug.Log("Player Fell off the edge");

    //         Get the Movement component from the player
    //         Movement playerMovement = collision.gameObject.GetComponent<Movement>();

    //         if (playerMovement != null)
    //         {
    //             Call the BounceUp method on the player's Movement script
    //             playerMovement.BounceUp(bounceForce);
    //         }
    //     }
    // }
    
    // void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
            
           
    //     }
    //     else
    //     {
    //         Debug.Log("Something else fell off the edge");
    //     }
    // }
}
