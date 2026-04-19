using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Exemple simple d'un ennemi qui fonce vers le Héros, lorsque ce dernier est assez proche
/// </summary>
public class Bat : MonoBehaviour
{

    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _attackRange = 1f;//ce range permet de savoir si l'on doit attaquer l'ennemi ou non

    private GameObject _hero;
    private Rigidbody2D _body;
    private Animator _animator;
    private Collider2D _collider;
    private AudioSource _audioSource;

    // Start is called before the first frame update
    void Start()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _hero = GameObject.Find("Hero");//trouver la référence au Héros au départ
        _audioSource = GetComponent<AudioSource>();
    }


    private void Update()
    {

        //la chauve-souris doit faire face au H�ros
        if (transform.position.x < _hero.transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (transform.position.x > _hero.transform.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    void FixedUpdate()
    {
        //trouver la direction du héro et utiliser la distance (magnitude) afin de savoir si le héros est dans la zone d'attaque de la chauve-souris
        Vector2 directionToHero = _hero.transform.position - transform.position;
        if (directionToHero.magnitude <= _attackRange)
        {
            _body.AddForce(directionToHero * _speed);
            //quand la chavue-souris se d�place, l'animationn de battement d'ailes et plus rapide que l'orsque qu'il reste en place
            _animator.speed = 2.5f;

            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }
        else
        {
            //vole sur place
            _body.linearVelocity = Vector2.zero;
            _animator.speed = 1f;

            if (_audioSource.isPlaying)
            {
                _audioSource.Stop();
            }
        }
    }
}
