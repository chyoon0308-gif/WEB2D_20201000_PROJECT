using System.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    Rigidbody2D _rb; ObjectPool _pool; Vector2 _start; float _dmg, _range;
    SpriteRenderer _sr; Collider2D _col; Light2D _light; TrailRenderer _trail; bool _retired;
    // 12주차 과제 — 맞은 자리에서 튀는 불꽃 (FX_HitSpark) · Profiler에서 'CG2 Hit FX'로 찾는다
    [SerializeField] GameObject hitFx; Vector2 _dir;
    static readonly ProfilerMarker k_HitFx = new ProfilerMarker("CG2 Hit FX");

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _sr = GetComponent<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _light = GetComponentInChildren<Light2D>(true);
        _trail = GetComponent<TrailRenderer>();
    }

    public void Init(Vector2 dir, float spd, float dmg, float rng, ObjectPool pool = null)
    {
        _dmg = dmg; _range = rng; _pool = pool; _start = transform.position; _dir = dir;
        // Unity 6000.5 대응: linearVelocity 유지
        _rb.linearVelocity = dir * spd;
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        // Init — 다시 나올 때: 몸 · 충돌 · 빛을 다시 켜고 지난번 꼬리를 지운다
        _retired = false;
        if (_sr) _sr.enabled = true;
        if (_col) _col.enabled = true;
        if (_light) _light.enabled = true;
        if (_trail) { _trail.Clear(); _trail.emitting = true; }
    }

    void Update()
    {
        if (!_retired && Vector2.Distance(_start, transform.position) >= _range) Retire();
    }

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Enemy")) return;
        c.GetComponent<Health>()?.TakeDamage(_dmg);
        if (!_retired) SpawnHitFx();
        Retire();
    }

    void SpawnHitFx()
    {
        if (hitFx == null) return;
        using (k_HitFx.Auto())
        {
            // 불꽃은 날아온 반대쪽으로 튄다 — 프리팹의 +X가 튀는 방향
            float a = Mathf.Atan2(-_dir.y, -_dir.x) * Mathf.Rad2Deg;
            Instantiate(hitFx, transform.position, Quaternion.Euler(0f, 0f, a));
        }
    }

    void Retire()
    {
        if (_retired) return;
        _retired = true;
        _rb.linearVelocity = Vector2.zero;
        // Retire — 사라질 때: 몸 · 충돌 · 빛만 숨긴다 (꼬리만 남은 총알은 맞히지 않는다)
        if (_sr) _sr.enabled = false;
        if (_col) _col.enabled = false;
        if (_light) _light.enabled = false;
        if (_trail)
        {
            _trail.emitting = false;   // 남은 점은 줄어든다
            StartCoroutine(ReturnLater(_trail.time));
        }
        else ReturnNow();
    }

    IEnumerator ReturnLater(float t)
    {
        yield return new WaitForSeconds(t);
        ReturnNow();
    }

    void ReturnNow()
    {
        if (_pool != null) _pool.Return(gameObject);
        else gameObject.SetActive(false);
    }
}
