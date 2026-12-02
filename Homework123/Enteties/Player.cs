using System;

public class Player
{
		private string name;
		private int health;
		private int power:
		private int stamina;
		private int intellect;
		private int mana;
		private int money;
		private int level;
		private int experience;
		private string weapon;
		private string armor;
		private int protect_power;
public Player(string name, int health, int power, int stamina, int intellect, int mana, int money, int level, int experience, string weapon, string armor, int protect_power)
{
	this.name = name;
	this.health = health;
	this.power = power;
	this.stamina = stamina;
	this.intellect = intellect;
	this.mana = mana;
	this.money = money;
	this.level = level;
	this.experience = experience;
	this.weapon = weapon;
	this.armor = armor;
	this.protect_power = protect_power;

}
public get_name()
{
    return name;
}
public get_health()
{
    return health;
}
public get_power()
{
    return power;
}
public get_stamina()
{
    return stamina;
}
public get_intellect()
{
    return intellect;
}
public get_mana()
{
    return mana;
}
public get_money()
{
    return money;
}
public get_level()
{
    return level;
}
public get_experience()
{
    return experience;
}
public get_weapon()
{
    return weapon;
}
public get_armor()
{
    return armor;


}
public get_protect_power()
{
	return protect_power;
}
public  set_name(string name)
{
	this.name = name;
}
public  set_health(int health)
{
	this.health = health;
}
public  set_power(int power)
{
	this.power = power;
}
public  set_stamina(int stamina)
{
	this.stamina = stamina;
}
public  set_intellect(int intellect)
{
	this.intellect = intellect;
}
public  set_mana(int mana)
{
	this.mana = mana;
}
public set_money(int money)
{
	this.money = money;
}
public set_level(int level)
{
	this.level = level;
}
public set_experience(int experience)
{
	this.experience = experience;
}
public set_weapon(string weapon)
{
	this.weapon = weapon;
}
public set_armor(string armor)
{
	this.armor = armor;
}

