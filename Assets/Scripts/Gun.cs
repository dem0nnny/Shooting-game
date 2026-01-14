using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;


public class Gun : MonoBehaviour
{
    public UnityEngine.Camera cam;
    public float firerate = 5.0f;
    public float currentfirerate = 0.0f;
    public bool canshoot ;
    public float magsize = 4.0f;
    public float currentmagsize = 0.0f;
    public TextMeshProUGUI ammoText;
    private bool isReloading = false;
    public float force = 5.0f;
    public GameObject[] BulletHolePrefab;
    public float damage = 5f;
    public AudioClip soundEffectgunshot;
    public AudioClip soundEffectgunreload;
    public AudioSource audioSource;
    public TextMeshProUGUI reloadingText;

    private void Start()
    {
        canshoot = true;
        currentmagsize = magsize;
        UpdateAmmoUI();
        reloadingText.gameObject.SetActive(false);

    }




    void Update()
    {
        if (currentmagsize > 0 && canshoot == true && !isReloading && Input.GetKeyDown(KeyCode.Mouse0)) //checks if gun can shoot
        {

            Fire();
            canshoot = false;
            currentmagsize -= 1;
            UpdateAmmoUI();
            PlaySoundgunshot();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }
        if (canshoot == false) // to make sure that firerate is applied
        {
            currentfirerate += Time.deltaTime;
            if (currentfirerate >= firerate)
            {
                canshoot = true;
                currentfirerate = 0;
            }
        }
        if (!isReloading && (Input.GetKeyDown(KeyCode.R) || currentmagsize == 0)) // to start reload process
        {
            StartCoroutine(Reload());
            UpdateAmmoUI() ;
            



        }
    }
    IEnumerator Reload() //reload function
    {
        isReloading = true; // check if it doesnt reload already
        canshoot = false;  // dont let shoot while reloading
        reloadingText.gameObject.SetActive(true); //show reloading text

        // make sure that reload length is the same as sound of reload
        float reloadDuration = soundEffectgunreload.length;

        audioSource.PlayOneShot(soundEffectgunreload);

        yield return new WaitForSeconds(reloadDuration);
        // update magsize and allow to shoot
        currentmagsize = magsize;
        isReloading = false;
        canshoot = true;

        reloadingText.gameObject.SetActive(false);
        UpdateAmmoUI();
    }


    public void Fire()
    {
        
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        RaycastHit hit;
        GameObject chosenBulletHole = BulletHolePrefab[UnityEngine.Random.Range(0, BulletHolePrefab.Length)]; //choose one of bulletholes
        
        if (Physics.Raycast(ray, out hit) && Time.timeScale == 1) {
            print("time scale in gun" + Time.timeScale);
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null) 
            {
                enemy.TakeDamage(damage);
                
            }
            if (hit.rigidbody)
            {
                
                var direction = new Vector3(hit.transform.position.x - transform.position.x,
                    hit.transform.position.y - transform.position.y,
                    hit.transform.position.z - transform.position.z);
                hit.rigidbody.AddForceAtPosition(force * Vector3.Normalize(direction), hit.point);

                var tempBullet = Instantiate(chosenBulletHole, hit.point, Quaternion.LookRotation(hit.normal));
                tempBullet.transform.parent = hit.transform;
                
            }
            else {
                Instantiate(chosenBulletHole, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }
        else
            print("I'm looking at nothing!");
       
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
            ammoText.text = currentmagsize + " / " + magsize;
    }

   // play sounds
    void PlaySoundgunshot()
    {
        audioSource.PlayOneShot(soundEffectgunshot);
    }
    void PlaySoundreload()
    {
        audioSource.PlayOneShot(soundEffectgunreload);
    }
}
