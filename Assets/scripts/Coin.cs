using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    
    public AudioClip coinSFX;
    public int coinsToGive = 1;
    private TextMeshProUGUI CoinText;

    private void Start()
    {
        CoinText = GameObject.FindWithTag("CoinText").GetComponent<TextMeshProUGUI>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.tag == "Player")
        {
            
            Movement player = collision.gameObject.GetComponent<Movement>();
            player.coins += coinsToGive;
            player.PlaySFX(coinSFX, 0.2f);
            CoinText.text = player.coins.ToString();
            Destroy(gameObject);
            
        }

           
        
    }
    

}
