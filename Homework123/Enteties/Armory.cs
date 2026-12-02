using System;

public class Armory 
{
    private string name;
    private int cost;
    private int power_protect;
}
public Armory(string name, int cost, int power_protect)
{
    this.name = name;
    this.cost = cost;
    this.power_protect = power_protect;
}
public get_name()
{
    return name;
}
public get_cost()
{
    return cost;
}
public get_power_protect()
{
    return power_protect;
}
public set_name(string name)
{
    this.name = name;
}
public set_cost(int cost)
{
    this.cost = cost;
}
public set_power_protect(int power_protect)
{
    this.power_protect = power_protect;
}
