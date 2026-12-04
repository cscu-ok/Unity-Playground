using UnityEngine;

public class EndGame : MonoBehaviour
{
    // void OnTriggerEnter(Collider other){
    //     if(other.CompareTag("Player")){
    //         Debug.Log("Player fell off the edge");
    //     }else{
    //         Debug.Log("No tag found");
    //     }
    // }

    // [Header("Bounce")]

    // public float bounceForce = 50f; 

    // void OnCollisionEnter(Collision collision){
    //     if(collision.collider.CompareTag("Player")){
    //         Debug.Log("Player fell off the edge");

    //         Move movement = collision.collider.GetComponent<Move>();
    //         if(movement != null){
    //             movement.BounceUp(bounceForce);
    //         }
    //     }
    // }

    [Header("UI")]
    public GameObject endGameText;

    void Start(){
        if(endGameText != null){
            endGameText.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")){
            if(endGameText != null){
                endGameText.SetActive(true);
            }
        }
    }

}
