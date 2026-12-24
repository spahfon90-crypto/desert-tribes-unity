using UnityEngine;

namespace DesertTribes
{
    public class Building : MonoBehaviour
    {
        public BuildingType Type;
        public int Level = 1;
        public int MaxHealth;
        public int Health;
        public bool IsEnemy;
        public float FootprintRadius = 2.2f;

        private Vector3 _baseScale;
        private float _shake;

        public bool IsDestroyed => Health <= 0;

        public void Init(BuildingType type, bool isEnemy)
        {
            Type = type;
            IsEnemy = isEnemy;
            MaxHealth = Balance.BuildingHealth(type);
            Health = MaxHealth;
            _baseScale = transform.localScale;
            FootprintRadius = type == BuildingType.Diwan ? 4.2f : type == BuildingType.Wall ? 1.4f : 2.4f;
        }

        public void TakeDamage(int amount)
        {
            if (IsDestroyed) return;
            Health -= amount;
            _shake = 0.18f;
            if (Health <= 0)
            {
                Health = 0;
                // Collapse into rubble instead of vanishing.
                transform.localScale = new Vector3(_baseScale.x, _baseScale.y * 0.28f, _baseScale.z);
                transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 4f);
                foreach (Renderer r in GetComponentsInChildren<Renderer>())
                    r.sharedMaterial = MaterialFactory.Rock;
            }
        }

        private void Update()
        {
            if (_shake > 0f && !IsDestroyed)
            {
                _shake -= Time.deltaTime;
                float s = 1f + Mathf.Sin(Time.time * 55f) * 0.012f;
                transform.localScale = _baseScale * s;
                if (_shake <= 0f) transform.localScale = _baseScale;
            }
        }
    }
}
