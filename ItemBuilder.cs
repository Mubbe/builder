using Godot;
using System;

public class ItemBuilder
{
    private Item item = new Item();

    public ItemBuilder SetPrefix(string prefix)
    {
        item.Prefix = prefix;
        return this;
    }

    public ItemBuilder SetType(string type)
    {
        item.Type = type;
        return this;
    }

    public ItemBuilder SetSuffix(string suffix)
    {
        item.Suffix = suffix;
        return this;
    }

    public ItemBuilder SetQuality(string quality)
    {
        item.Quality = quality;
        return this;
    }

    public ItemBuilder SetDamage(float damage)
    {
        item.Damage = damage;
        return this;
    }

    public ItemBuilder SetMagic(int magic)
    {
        item.Magic = magic;
        return this;
    }

    public Item BuildItem()
    {
        return item;
    }
}
