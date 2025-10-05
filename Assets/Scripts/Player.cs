using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float thrustForce = 10f;
    public float rotationSpeed = 120f;
    public GameObject gun, bulletPrefab;
    private Rigidbody _rigid;
    public static int SCORE = 0;
    void Start()
    {
        _rigid = GetComponent<Rigidbody>();
    }
    void Update()
    {
        
        float rotation = Input.GetAxis("Horizontal") * Time.deltaTime; //Rotate
        float thrust = Input.GetAxis("Vertical") * Time.deltaTime; //Thrust

        Vector3 thrustDirection = transform.right;

        _rigid.AddForce(thrustDirection * thrust * thrustForce);
        transform.Rotate(Vector3.forward, rotation * rotationSpeed);

        if (Input.GetKeyDown(KeyCode.Space)) //Shoot
        {
            GameObject bullet = Instantiate(bulletPrefab, gun.transform.position, Quaternion.identity);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            bulletScript.targetVector = transform.right;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SCORE = 0;
            SceneManager.LoadScene("SampleScene");
        }
        else
        {
            Debug.Log("He colisionado con otra cosa");
        }
    }

}