using UnityEngine;

public class Face : MonoBehaviour
{
    public int hitPoints = 3;                // number of hits needed to destroy the face
    public float moveSpeed = 1f;
    public float fallForce = 5f;             // (unused here, but kept from your original)
    public ParticleSystem hitEffect;         // small effect played on each hit (optional)
    public ParticleSystem deathEffect;       // effect played on final destroy (optional)
    public AudioSource hitSound;             // optional
    public AudioSource deathSound;           // optional

    private Rigidbody2D rb;
    private bool isDead = false;
    public bool isFinalBoss = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // ensure there's at least one Rigidbody2D so collision callbacks happen reliably
        // (one of the colliding objects must have a Rigidbody2D)
    }

    void Update()
    {
        // Move downward every frame
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // When hit by the player's bullet
        if (collision.gameObject.CompareTag("PlayerBullet"))
        {
            // remove the bullet (or pool it if using object pooling)
           // Destroy(collision.gameObject);

            // decrement HP
            hitPoints--;

            // play hit VFX / SFX if assigned
            if (hitEffect != null)
            {
                hitEffect.transform.position = transform.position;
                hitEffect.Play();
            }
            if (hitSound != null) hitSound.Play();

            // only add score and play death effect when hp reaches zero
            if (hitPoints <= 0)
            {
                isDead = true;

                // play damage/particle at this position if GameManager expects that
                GameManager.Instance.damage.transform.position = transform.position;
                GameManager.Instance.damage.Play();

                // give score
                GameManager.Instance.AddScore();


                // if this was the final boss, trigger GameWin()
                if (isFinalBoss)
                {
                    // optional: do any boss-specific death animation/sequence here first
                    GameManager.Instance.GameWin();
                }

                // play explotion if assigned
                if (deathEffect != null)
                {
                    deathEffect.transform.position = transform.position;
                    deathEffect.Play();
                }
                if (deathSound != null) deathSound.Play();

                // Play the Explo sound from GameManager (keeps your previous behaviour)
                GameManager.Instance.Explo.Play();

                Destroy(gameObject);
            }
            else
            {
                // optional: give visual feedback when damaged (flash, shrink, change color)
                StartCoroutine(FlashOnHit());
            }
        }

        // If face touches the player or border -> game over
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("border"))
        {
            GameManager.Instance.GameOVer();
        }
    }

    private System.Collections.IEnumerator FlashOnHit()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        sr.color = original;
    }
}
