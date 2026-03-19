using System.Collections.Generic;

public class Item
{
    public string Prefix;
    public string Type;
    public string Suffix;

    public string Quality;
    public float Damage;
    public int Magic;

    public string Name
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrEmpty(Prefix))
                parts.Add(Prefix);

            if (!string.IsNullOrEmpty(Quality))
                parts.Add(Quality);

            if (!string.IsNullOrEmpty(Type))
                parts.Add(Type);

            string name = string.Join(" ", parts); // joins with spaces

            if (!string.IsNullOrEmpty(Suffix))
                name += " of " + Suffix;

            return name;
        }
    }

}
