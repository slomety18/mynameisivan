using System;
public class Enemy
{
	private string name;
	private int health;
    private int power;
    private int protection;
    private int money_received;
    private int experience;
    private int level

    public Enemy(string name, int health, int power, int protection, int money_received, int experience)
	{
        this.name = name;
        this.health = health;
        this.power = power;
        this.protection = protection;
        this.money_received = money_received;
        this.experience = experience;
        this.level = level = 1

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
    public get_protection()
    {
        return protection;
    }
    public get_money_received()
    {
        return money_received;
    }
    public get_experience()
    {
        return experience;
    }
    public get_level()
    {
        return level;
    }
    public set_name(string name)
    {
        this.name = name;
    }
    public set_health(int health)
    {
        this.health = health;
    }
    public set_power(int power)
    {
        this.power = power;
    }
    public set_protection(int protection)
    {
        this.protection = protection;
    }
    public set_money_received(int money_received)
    {
        this.money_received = money_received;
    }
    public set_experience(int experience)
    {
        this.experience = experience;
    }
    public set_level(int level)
    {
        this.level = level;
    }

}
