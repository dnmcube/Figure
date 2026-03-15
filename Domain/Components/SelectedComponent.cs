namespace Domain;

public struct SelectedComponent
{
    public bool IsSelected;
    public float PulseTime;

    public SelectedComponent(bool isSelected)
    {
        IsSelected = isSelected;
    }
}