using Godot;

public partial class Ui_Root : Node
{
    [Export] private Button button;
    [Export] private Label label;

    public override void _Ready()
    {
        button.Pressed += OnButtonPressed;
    }

    private void OnButtonPressed()
    {
        Item i = new ItemBuilder()
            .SetPrefix("Flaming")
            .SetType("Sword")
            .SetSuffix("Power")
            .SetDamage(GD.Randf() * 50)
            .SetMagic(10)
            .BuildItem();

        label.Text = "Item: " + i.Name +
                     "\nDamage: " + i.Damage +
                     "\nMagic: " + i.Magic;
    }
}
