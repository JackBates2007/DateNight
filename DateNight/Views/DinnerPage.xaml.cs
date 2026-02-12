using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DateNight.Views;

public partial class DinnerPage : ContentPage
{
    public DinnerPage()
    {
        InitializeComponent();
        Title = "Dinner Page";
    }
    
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        App.dateCalc.DinnerCount = txtDinner.Text;
    }
}