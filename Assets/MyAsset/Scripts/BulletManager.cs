using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    // bullet prefab
    public GameObject bulletPrefab;
    public GameObject specialBulletPrefab;

    public int maxBullets = 10;
    public float activeTime = 5f;

    class Bullet
    {
        public GameObject gameObj;
        float timer;

        public Bullet(GameObject bulletObj)
        {
            this.gameObj = bulletObj;
            this.gameObj.SetActive(false);
        }

        public void Activate(float activeTime)
        {
            this.gameObj.SetActive(true);
            this.timer = activeTime;
        }

        public void CheckDeactive(float deltaTime)
        {
            if (this.gameObj.activeSelf)
            {
                this.timer -= deltaTime;
                if (timer < 0f) this.gameObj.SetActive(false);
            }
        }
    }

    Bullet[] bullets;
    Bullet[] specialBullets;

    // Start is called before the first frame update
    void Start()
    {
        bullets = new Bullet[maxBullets];
        for (int i = 0; i < bullets.Length; i++)
        {
            GameObject clone = Instantiate(bulletPrefab);
            clone.transform.parent = this.transform;
            bullets[i] = new Bullet(clone);
        }

        specialBullets = new Bullet[maxBullets];
        for (int i = 0; i < specialBullets.Length; i++)
        {
            GameObject clone = Instantiate(specialBulletPrefab);
            clone.transform.parent = this.transform;
            specialBullets[i] = new Bullet(clone);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        foreach (Bullet bullet in bullets)
        {
            bullet.CheckDeactive(Time.deltaTime);
        }

        foreach (Bullet bullet in specialBullets)
        {
            bullet.CheckDeactive(Time.deltaTime);
        }
    }


    public GameObject GetBullet(bool isSpecial)
    {
        GameObject bullet_return = null;

        Bullet[] bulletArray = (!isSpecial) ? bullets : specialBullets;
        foreach (Bullet bullet in bulletArray)
        {
            if (!bullet.gameObj.activeSelf)
            {
                bullet.Activate(activeTime);
                bullet_return = bullet.gameObj;
                break;
            }
        }


        return bullet_return;
    }

}
