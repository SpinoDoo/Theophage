using Godot;
using System;

public abstract class WeaponEffect
{
    public abstract string Description { get; }


    public virtual int ModifyDamage(int damage) => damage;


    public virtual void OnHit(Enemys enemy, int damage) { }
}