using Final_PlantIdApp.Classes.Id;

namespace Final_PlantIdApp.Views;

public partial class IdentificationCard : ContentView
{
    // Needed for the public property to set each individual card
    public static readonly BindableProperty PlantDataProperty = BindableProperty.Create(
        nameof(PlantData),
        typeof(BaseResult),
        typeof(IdentificationCard),
        default(BaseResult));

    // Property used for the plant Result object
    public BaseResult PlantData
	{
		get => (BaseResult)GetValue(PlantDataProperty);
		set => SetValue(PlantDataProperty, value);
	}

    public IdentificationCard()
	{
		InitializeComponent();
    }
}