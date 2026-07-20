public interface IUnit
{
    public int GetTeam();
    public int GetArmor(float angle);
    public void OnSelected();
    public void OnDeselected();
    public bool IsSelected();
}
