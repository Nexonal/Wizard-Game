using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;


public class SpellController : MonoBehaviour
{
    [SerializeField] private GameObject Water_bullet;
    [SerializeField] private GameObject Fire_blast;
    [SerializeField] private GameObject Earth_quake;
    [SerializeField] private GameObject Steam_cloud;
    [SerializeField] private GameObject Mud_Bomb;
    [SerializeField] private GameObject Tornado;
    [SerializeField] private GameObject Ice_Shield;
    [SerializeField] private GameObject Lava_Bomb;
    [SerializeField] private GameObject Meteor_Strike;
    [SerializeField] private GameObject Elemental_Surge;
    [SerializeField] private GameObject Basic_Attack;
    [SerializeField] private ManaBar manaBar;



    [SerializeField] private Transform castPoint;

    private bool ManaCheck(int cost)
    {
        if (!manaBar.CanUseMana(cost))
        {
            Debug.Log("Not enough mana!");
            return false;
        }
        manaBar.ManaUse(cost);
        return true;
    }
    public void CastFireBlast()
    {
        GameObject blastObj = Instantiate(
            Fire_blast,
            castPoint.position,
            castPoint.rotation
        );

        FireBlast blast =
            blastObj.GetComponent<FireBlast>();

        blast.SetTarget(castPoint);
        manaBar.ManaUse(10);
    }

    public void CastWaterBullet()
    {

        if (!ManaCheck(30)) return;
        int bulletCount = 5;
        float radius = 2f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * Mathf.PI * 2f / bulletCount;

            Vector3 spawnOffset = new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0f
            );

            Vector3 spawnPosition = transform.position + spawnOffset;

            // Make bullet face outward
            Quaternion rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg - 90f);

            Instantiate(Water_bullet, spawnPosition, rotation);
        }
   
    }

    public void CastMudBomb()
    {
        if (!ManaCheck(30)) return;
        int bombCount = 3;
        float spreadAngle = 30f; // total spread
        float spawnDistance = 1f;

        // Direction player is facing
        Vector3 forward = transform.up;

        for (int i = 0; i < bombCount; i++)
        {
            // Spread from left to right
            float angleOffset = Mathf.Lerp(
                -spreadAngle / 2f,
                spreadAngle / 2f,
                i / (float)(bombCount - 1)
            );

            // Rotate forward direction
            Vector3 direction = Quaternion.Euler(0, 0, angleOffset) * forward;

            // Spawn slightly in front of player
            Vector3 spawnPosition = transform.position + direction * spawnDistance;

            // Face the movement direction
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

            Instantiate(Mud_Bomb, spawnPosition, rotation);
        }

    }

    public void CastEarthQuake()
    {
        if (!ManaCheck(10)) return;
        Instantiate(Earth_quake, castPoint.position, castPoint.rotation);

    }

    public void CastSteamCloud()
    {
        if (!ManaCheck(10)) return;
        Instantiate(Steam_cloud, castPoint.position, castPoint.rotation);

    }

    public void CastMeteorStrike()
    {
        if (!ManaCheck(50)) return;
        int count = 30;
        float radius = 30f;

        for (int i = 0; i < count; i++)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 spawnPos = castPoint.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

            Instantiate(Meteor_Strike, spawnPos, Quaternion.identity);
        }


    }

    public void CastTornado()
    {
        if (!ManaCheck(60)) return;
        Instantiate(Tornado, castPoint.position, castPoint.rotation);

    }

    public void CastIceShield()
    {
        if (!ManaCheck(20)) return;
        GameObject shieldObj = Instantiate(Ice_Shield,castPoint.position,castPoint.rotation);

        IceShield shield = shieldObj.GetComponent<IceShield>();

        if (shield != null)
        {
            shield.SetTarget(transform);
        }


    }

    public void CastLavaBomb()
    {
        if (!ManaCheck(40)) return;
        Instantiate(Lava_Bomb,castPoint.position,castPoint.rotation);

    }

    public void CastElementalSurge()
    {
        if (!ManaCheck(200)) return;
        Instantiate(Elemental_Surge,castPoint.position,castPoint.rotation);

    }
    public void CastBasicAttack()
    {
        if (!ManaCheck(10)) return;
        Instantiate(Basic_Attack, castPoint.position, castPoint.rotation);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
  
    }
}
