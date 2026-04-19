using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controleur de mouvement 2D
/// </summary>
public class Hero : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _walkSpeed = 1f;
    [SerializeField] private float _runSpeed = 1f;
    [SerializeField] private float _jumpPower = 1f;
    [SerializeField] private float _crouchJumpPower = 1.5f;
    [SerializeField] private LayerMask _groundLayer;
    [Header("Audio")]
    //sons ici
    [SerializeField] private List<AudioClip> _walkSounds;
    [SerializeField] private List<AudioClip> _jumpSounds;


    private Rigidbody2D _body;
    private Animator _animator;
    private CapsuleCollider2D _collider;
    private AudioSource _audioSource;
    private InputSystem_Actions _actions;

    private bool _grounded = false;
    private Transform _groundCheck;

    private float _dirX = 0;
    private float _dirY = 0;
    private bool _jumping = false;
    private float _running = 0;
    private bool _crouching = false;
    private bool _isCrouching = false;
    private bool _isDead = false;

    // Start is called before the first frame update
    void Start()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _groundCheck = transform.GetChild(0);
        _collider = GetComponent<CapsuleCollider2D>();
        _audioSource = GetComponent<AudioSource>();
        _actions = new InputSystem_Actions();
        _actions.Enable();
    }

    // Update is called once per frame
    void Update()
    {

        //si c'est gameover on arrete la logique
        if (GameManager.Instance.CurrentGamestate == GameManager.Gamestate.GAMEOVER)
        {
            //on sort de la fonction
            return;
        }

        if (_isDead) 
        {
            return;
        } 

        //valider si le hero touche le sol
        Collider2D groundCol = Physics2D.OverlapCircle(_groundCheck.position, 0.25f, _groundLayer);
        _grounded = groundCol != null;


        //Détecter les touches
        _dirX = _actions.Player.Move.ReadValue<Vector2>().x;

        _crouching = _actions.Player.Crouch.IsPressed() && _grounded;



        //Detecter le saut seulement si possible 
        if (!_jumping && _grounded)
        {
            if (_actions.Player.Jump.WasPressedThisFrame())
            {
                _jumping = true;
                _isCrouching = _crouching; 
            }
        }

        _running = _actions.Player.Sprint.IsPressed() ? 1 : 0;//touche shift enfoncée, running sera égal à 1, sinon il sera 0




        //mettre a jour les params de l'animator afin de choisir la bonne animation
        _animator.SetBool("Grounded", _grounded);
        _animator.SetBool("Walking", _dirX != 0 && _running == 0 && !_crouching);
        _animator.SetBool("Running", _dirX != 0 && _running == 1 && !_crouching);
        _animator.SetBool("Crouching", _crouching);
        _animator.SetFloat("VelY", _body.linearVelocity.y);

    }

    private void FixedUpdate()
    {

        if (_isDead)
        {
            return;
        }

        //si un déplacement horizontal est détecté
        if (_dirX != 0 && !_crouching)
        {
            //courir
            if (_running != 0)
            {
                _body.linearVelocity = new Vector2(_runSpeed * _dirX, _body.linearVelocity.y);
            }
            else
            {
                //marcher
                _body.linearVelocity = new Vector2(_walkSpeed * _dirX, _body.linearVelocity.y);
            }

            //le perso s'oriente en fonction du mouvement
            _body.transform.localScale = new Vector2(_dirX, 1);
        }
        else if (!_crouching)
        {
            _body.linearVelocity = new Vector2(0, _body.linearVelocity.y);
        }


        //sauter
        if (_jumping && _grounded)
        {
            if (_isCrouching)
            {
                _jumpPower *=  _crouchJumpPower;
            }

            _crouching = false;
            _body.linearVelocity = new Vector2(_body.linearVelocity.x, _jumpPower);

            _jumping = false;
        }
    }

    public void PlayRandomWalkSound()
    {
        int r = Random.Range(0, _walkSounds.Count);

        //récupèrer un clip
        AudioClip clipToPlay = _walkSounds[r];

        //jouer le clip audio sur la source voulue
        _audioSource.PlayOneShot(clipToPlay, 1.7f);
    }

    public void PlayRandomJumpSound()
    {
        int r = Random.Range(0, _jumpSounds.Count);

        //récupèrer un clip
        AudioClip clipToPlay = _jumpSounds[r];

        //jouer le clip audio sur la source voulue
        _audioSource.PlayOneShot(clipToPlay, 1.7f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bat"))
        {
            Dead();
        }
    }

    private void Dead()
    {
        _isDead = true;

        // arrêter le mouvement
        _body.linearVelocity = Vector2.zero;

        // désactiver les inputs
        _actions.Disable();

        GameManager.Instance.Gameover();

    }
}
