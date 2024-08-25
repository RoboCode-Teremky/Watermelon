using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public int number = 0;
    private Rigidbody2D rb;
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer sp;
    [SerializeField] private float scaleFactor = 0.5f;
    private ParticleSystem ps;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
        ps = GetComponent<ParticleSystem>();
    }
    void Start()
    {
        number = Random.Range(0, sprites.Length/2);
        SetNewNumber(number);
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent<Fruit>(out Fruit anotherFruit))
        {
            if (this.number == anotherFruit.number || this.number == sprites.Length-1)
            {
                Destroy(other.gameObject);
                ps.Play();
                if (number < sprites.Length-1)
                {
                    number++;
                    SetNewNumber(number);
                }
            }
        }
    }

    private void SetNewNumber(int newNumber)
    {
        transform.localScale = Vector3.one * (newNumber+1) * scaleFactor;
        sp.sprite = sprites[newNumber];
        rb.mass = (newNumber+1);
    }
}
