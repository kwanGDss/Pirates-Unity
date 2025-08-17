using UnityEngine;

namespace PirateSurvivors
{
    public class CutlassWeapon : MonoBehaviour
    {
        [Header("Weapon Settings")]
        public float rotationSpeed = 360f;
        public float damage = 10f;
        public float attackRadius = 2f;
        
        [Header("References")]
        public Transform player;
        public BoxCollider2D weaponCollider;
        
        void Start()
        {
            if (player == null)
                player = transform.parent;
                
            if (weaponCollider == null)
                weaponCollider = GetComponent<BoxCollider2D>();
                
            if (weaponCollider != null)
                weaponCollider.isTrigger = true;
        }
        
        void Update()
        {
            RotateWeapon();
        }
        
        void RotateWeapon()
        {
            // 무기만 Z축으로 회전 (플레이어는 영향받지 않음)
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime, Space.Self);
        }
        
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                Debug.Log($"Hit enemy: {other.name} for {damage} damage!");
                
                // 나중에 적 체력 시스템 구현 시 사용
                // EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                // if (enemyHealth != null)
                // {
                //     enemyHealth.TakeDamage(damage);
                // }
            }
        }
    }
}