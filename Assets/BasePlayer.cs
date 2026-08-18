using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class BasePlayer : MonoBehaviour
{

    public Transform spawnPoint;
    public float spawnDelay = 1f;
    public GameObject bullet;
    public float   Bulletspeed = 5f;


    void Start()
    {

        StartCoroutine(SpawnFacesCoroutine());
    }

    void Update()
    {
        if (!GameManager.Instance.GameState)
            return;
        float clampedX;


        if (Input.GetMouseButton(0))
        {
            // Convert the mouse position from screen space to world space
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            // Update only the x-axis while preserving the current y and z positions
            clampedX = Mathf.Clamp(mousePos.x, -2.5f, 2.5f);
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
        }

        // Move player left and right using touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            // Convert touch position from screen space to world space
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(touch.position);
            clampedX = Mathf.Clamp(touchPos.x, -2.5f, 2.5f);
            // Update only the x-axis while preserving the current y and z positions
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
        }


        //UPDATE LOGIC
    }





    IEnumerator SpawnFacesCoroutine()
    {
        while (true)
        {
            if (GameManager.Instance.GameState)
            {
                GameObject spawnedBullet = Instantiate(bullet, spawnPoint.position, Quaternion.identity);

                // make sure the bullet has the proper tag so Face can detect it
                // set this in prefab too (recommended) but this ensures at runtime
                spawnedBullet.tag = "PlayerBullet";

                StartCoroutine(MoveUpwards(spawnedBullet));
                yield return new WaitForSeconds(spawnDelay);
            }
            else
            {
                yield return null;
            }
        }
    }



    IEnumerator MoveUpwards(GameObject obj)
    {
        float initialY = obj.transform.position.y;
        // Adjust speed as needed
        while (obj != null)
        {
            // Moves the object in its local up direction
            obj.transform.Translate(Vector3.up * Bulletspeed * Time.deltaTime, Space.Self);

            if (obj.transform.position.y - initialY >= 8f)
            {
                Destroy(obj);
                break;
            }
            yield return null; // Wait for the next frame
        }
    }


    public void GameOver()
    {
        GameManager.Instance.GameOVer();
    }

    public void Reset()
    {

    }
}
