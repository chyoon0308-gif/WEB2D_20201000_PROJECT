using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2.5f, attackRange = 0.9f, attackDamage = 10f, attackCooldown = 1f;
    [SerializeField] int expDrop = 10;
    [SerializeField] float dissolveDuration = 0.8f;
    Material _mat; ObjectPool _pool;
    [SerializeField] GameObject deathFx; ParticleSystem _embers;   // ① 사망 폭발 · 타는 동안 불씨
    static readonly int DID =
        Shader.PropertyToID("_DissolveAmount");

    Rigidbody2D _rb; SpriteRenderer _sr; Animator _anim; Health _health;
    Transform _player; float _at; Vector2 _dir;

    static readonly int HX = Animator.StringToHash("MoveX"),
                        HY = Animator.StringToHash("MoveY"),
                        HS = Animator.StringToHash("Speed"),
                        HM = Animator.StringToHash("IsMoving");

    void Awake()
    {
        _rb    = GetComponent<Rigidbody2D>();
        _sr    = GetComponent<SpriteRenderer>();
        _anim  = GetComponent<Animator>();
        _health= GetComponent<Health>();
        _rb.gravityScale  = 0f;
        _rb.constraints   = RigidbodyConstraints2D.FreezeRotation;
        if (_health != null) _health.onDeath.AddListener(OnDeath);
        _mat  = _sr.material;   // 복사본 (HitReceiver와 같은 것)
        _pool = GetComponentInParent<ObjectPool>();
        _embers = GetComponentInChildren<ParticleSystem>(true);   // ②
    }

    void OnEnable() {   // 풀에서 다시 나올 때
        if (_mat) _mat.SetFloat(DID, 0f);
        if (_rb)  _rb.simulated = true;
        if (_embers != null) _embers.Clear(); }   // ③ 풀에서 다시 나오면 지난 불씨 지우기
    void OnDestroy() { if (_mat) Destroy(_mat); }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) _player = p.transform;
    }

    void Update()
    {
        if (_health != null && _health.IsDead) return;
        if (_player == null) return;
        float dist = Vector2.Distance(transform.position, _player.position);
        if (dist <= attackRange)
        {
            _dir = Vector2.zero; Anim(_dir, false);
            _at += Time.deltaTime;
            if (_at >= attackCooldown)
            { _at = 0f; _player.GetComponent<Health>()?.TakeDamage(attackDamage); }
        }
        else
        {
            _dir = ((Vector2)_player.position - (Vector2)transform.position).normalized;
            Anim(_dir, true);
        }
    }

    void FixedUpdate()
    {
        if (_health != null && _health.IsDead) return;
        if (_player == null) return;
        float d = Vector2.Distance(transform.position, _player.position);
        // Unity 6000.5 대응: linearVelocity 유지 (velocity alias)
        _rb.linearVelocity = d > attackRange ? _dir * moveSpeed : Vector2.zero;
    }

    void Anim(Vector2 d, bool m)
    {
        if (_anim != null)
        { _anim.SetFloat(HX, d.x); _anim.SetFloat(HY, d.y); _anim.SetFloat(HS, m ? d.magnitude : 0f); _anim.SetBool(HM, m); }
        else if (_sr != null && m && Mathf.Abs(d.x) > 0.05f) _sr.flipX = d.x < 0f;
    }

    void OnDeath() {
        _rb.linearVelocity = Vector2.zero;
        _rb.simulated = false;   // 물리 끄기
        GameManager.Instance?.AddExp(expDrop);
        if (_embers != null) _embers.Play();   // ④ 타는 동안 불씨
        StartCoroutine(Dissolve());
    }
    IEnumerator Dissolve() {
        for (float t = 0; t < dissolveDuration;
             t += Time.deltaTime) {
            _mat.SetFloat(DID, t / dissolveDuration);
            yield return null; }
        _mat.SetFloat(DID, 1f);
        if (_embers != null) _embers.Stop();   // ⑤ 다 타면 불씨 멈추고 폭발
        if (deathFx != null) Instantiate(deathFx, transform.position, Quaternion.identity);
        if (_pool) _pool.Return(gameObject);
        else gameObject.SetActive(false); }

    public void SetMoveSpeed(float s) => moveSpeed = s;
    public int ExpDrop => expDrop;
}
