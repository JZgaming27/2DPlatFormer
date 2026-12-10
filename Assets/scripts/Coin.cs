using UnityEngine;

public class Coin : MonoBehaviour
{
    
    public AudioClip coinSFX;
   
    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.tag == "Player")
        {
            
            Movement player = collision.gameObject.GetComponent<Movement>();
            player.coins += 1;
            player.PlaySFX(coinSFX, 0.2f);
            Destroy(gameObject);
            
        }

           
        
    }
    

}
