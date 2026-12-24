using UnityEngine;

namespace DesertTribes
{
    /// <summary>A deployed troop: marches to the nearest enemy building and attacks it.</summary>
    public class UnitCombat : MonoBehaviour
    {
        public TroopType Type;
        public int Health;
        public bool IsDead => Health <= 0;

        private Building _target;
        private float _attackTimer;
        private float _bobPhase;
        private float _deathTimer;

        public void Init(TroopType type)
        {
            Type = type;
            Health = Balance.TroopHealth(type);
            _bobPhase = Random.value * 6.28f;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead) return;
            Health -= amount;
            if (Health <= 0)
            {
                Health = 0;
                _deathTimer = 1.6f;
            }
        }

        private void Update()
        {
            if (IsDead)
            {
                // Fall and sink away.
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.Euler(-88f, transform.eulerAngles.y, 0f), Time.deltaTime * 5f);
                _deathTimer -= Time.deltaTime;
                if (_deathTimer < 0.6f)
                    transform.position += Vector3.down * Time.deltaTime * 0.5f;
                if (_deathTimer <= 0f) Destroy(gameObject);
                return;
            }

            if (_target == null || _target.IsDestroyed) _target = FindTarget();
            if (_target == null) return;

            Vector3 to = _target.transform.position - transform.position;
            to.y = 0f;
            float dist = to.magnitude;
            float range = _target.FootprintRadius + (Type == TroopType.Archer ? 3.6f : 0.7f);

            if (dist > range)
            {
                transform.position += to.normalized * Balance.TroopSpeed(Type) * Time.deltaTime;
                Vector3 pos = transform.position;
                pos.y = Mathf.Abs(Mathf.Sin(Time.time * 8f + _bobPhase)) * 0.07f;
                transform.position = pos;
            }
            else
            {
                _attackTimer -= Time.deltaTime;
                // Lunge with each strike.
                float lunge = _attackTimer > 0.75f ? 0.10f : 0f;
                Vector3 pos = transform.position;
                pos.y = lunge;
                transform.position = pos;
                if (_attackTimer <= 0f)
                {
                    _attackTimer = 0.9f;
                    _target.TakeDamage(Balance.TroopDamage(Type));
                    if (Type == TroopType.Archer) SpawnArrow(_target.transform.position + Vector3.up * 1.4f);
                }
            }

            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(to.normalized), Time.deltaTime * 6f);
        }

        private Building FindTarget()
        {
            Building best = null;
            float bestDist = float.MaxValue;
            foreach (Building b in GameManager.Instance.EnemyBuildings)
            {
                if (b == null || b.IsDestroyed) continue;
                // Giants prefer defenses, like classic raid logic.
                float d = Vector3.Distance(transform.position, b.transform.position);
                if (Type == TroopType.Giant && b.Type == BuildingType.Tower) d *= 0.45f;
                if (d < bestDist) { bestDist = d; best = b; }
            }
            return best;
        }

        private void SpawnArrow(Vector3 targetPos)
        {
            GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            arrow.name = "Arrow";
            arrow.transform.position = transform.position + Vector3.up * 1.0f;
            arrow.transform.localScale = new Vector3(0.035f, 0.30f, 0.035f);
            arrow.GetComponent<Renderer>().sharedMaterial = MaterialFactory.WoodDark;
            PrimitiveBuilder.RemoveCollider(arrow);
            ArrowFlight flight = arrow.AddComponent<ArrowFlight>();
            flight.Target = targetPos;
        }
    }

    public class ArrowFlight : MonoBehaviour
    {
        public Vector3 Target;
        private Vector3 _start;
        private float _t;

        private void Start() { _start = transform.position; }

        private void Update()
        {
            _t += Time.deltaTime * 2.6f;
            Vector3 pos = Vector3.Lerp(_start, Target, _t);
            pos.y += Mathf.Sin(Mathf.Clamp01(_t) * Mathf.PI) * 1.1f;
            Vector3 dir = Target - transform.position;
            transform.position = pos;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir.normalized) * Quaternion.Euler(90f, 0f, 0f);
            if (_t >= 1f) Destroy(gameObject);
        }
    }
}
