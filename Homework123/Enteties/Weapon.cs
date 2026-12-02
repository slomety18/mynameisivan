using System;

public class Weapon
{
    private string name;
    private int cost;
    private int power;
}
public Weapon(string name, int cost, int power)
{
    this.name = name;
    this.cost = cost;
    this.power = power;
}
public get_name()
{
    return name;
}
public get_cost()
{
    return cost;
}
public get_power()
{
    return power;
}
public set_name(string name)
{
    this.name = name;
}
public set_cost(int cost)
{
    this.cost = cost;
}
public set_power(int power)
{
    this.power = power;
}

