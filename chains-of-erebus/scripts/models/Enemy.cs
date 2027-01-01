using Godot;
using System;
using System.Collections.Generic;

// Base class for all enemies, when creating an enemy class always use this class somewhere in inheritance tree
// If impossible then change the class to make it possible

public enum AlertLevel
{
  CURIOUS,
  SUSPECTING,
  ALERT,
  MAX_ENUM = Int32.MaxValue
};

public partial class Enemy : CharacterBody2D
{
	[Export] protected string name = "";
	[Export] protected int damage = 10;
	[Export] protected int maxHp = 100;
	[Export] protected float movementSpeed = 0.0f;

	protected Area2D hurtbox;

	public bool isDead =>hp <= 0;
	protected int hp;

  protected float mHearingRadius = 0;
  protected float mSightRadius = 0;

  protected UInt16 mDamage = 0;

  // zadnego animationplayera nie robie pierdole

  protected AlertLevel mAlertLevel;

  // ciagnij sie z pathfindingiem 



	public override void _Ready()
	{
		hp = maxHp;
		hurtbox = GetNode<Area2D>("Hurtbox");
	}



	public void TakeDamage(int amount)
	{
		if (amount <= 0 || isDead) return;

		hp = Math.Max(0, hp - amount);

		GD.Print($"Enemy {name} took {amount} damage. Hp: {hp}");

		if(hp == 0) Die();
	}

	protected virtual void Die()
	{
		GD.Print($"Enemy {name} got killed");
		
		QueueFree();
	}
}

public sealed partial class RangedEnemy : Enemy
{
  [Export] private float mRange = 0.0f;

  public override void _Ready()
  {
    base._Ready();

  }

  protected override void Die()
  {
    GD.Print($"Ranged Enemy {name} got killed");

    QueueFree();
  }
}
public sealed partial class MeleeEnemy : Enemy
{
  public override void _Ready()
  {
    base._Ready();
  }

  protected override void Die()
  {
    GD.Print($"Melee Enemy {name} got killed");

    QueueFree();
  }
}

public enum CoordinationLevel
{
  HORDE,
  UNIT,
  PACK,
  DISARRAY,
  MAX_ENUM = Int32.MaxValue 
};

public sealed  partial class EnemyGroup : Node2D
{
  [Export] private CoordinationLevel mCoordLevel;

  private List<Enemy> mUnits = new List<Enemy>();

  public override void _Ready()
  {
	foreach(Enemy child in GetChildren())
	  mUnits.Add(child);
  }
}
