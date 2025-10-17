abstract class Character
{
    public string CharacterType { get; }
    protected Character(string characterType)
    {
        CharacterType = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        return false;
    }

    public override string ToString()
    {
        return $"Character is a {CharacterType}";
    }
}

class Warrior : Character
{
    public Warrior() : base("Warrior")
    {

    }

    public override int DamagePoints(Character target)
    {
        if (target.Vulnerable())
        {
            return 10;
        }
        else
            return 6;
    }
}

class Wizard : Character
{
    public bool SpellPrepared;
    public Wizard() : base("Wizard")
    {
    }

    public override int DamagePoints(Character target)
    {
        if (SpellPrepared)
        {
            return 12;
        }
        else
            return 3;
    }

    public void PrepareSpell()
    {
        SpellPrepared = true;
    }
    public override bool Vulnerable()
    {
        if (SpellPrepared)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
