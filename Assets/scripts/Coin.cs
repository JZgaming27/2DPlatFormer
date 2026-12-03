using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Movement player = collision.gameObject.GetComponent<Movement>();
            player.coins += 1;
            Destroy(gameObject);
        }

           
        
    }

}
