using apppasteleriav01.Models;
using Microsoft.Maui.Controls;
using apppasteleriav01.Services;
using System;
using System.Collections.Generic;

namespace apppasteleriav01.Views
{
    public partial class MainPage : ContentPage
    {
        readonly SupabaseService _supabaseService;

        public MainPage()
        {
            InitializeComponent();
            _supabaseService = new SupabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProductsAsync();
        }

        async System.Threading.Tasks.Task LoadProductsAsync()
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            ErrorLabel.IsVisible = false;

            try
            {
                List<Product> productos = await _supabaseService.GetProductsAsync();
                ProductsCollection.ItemsSource = productos;
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = "Error al cargar productos: " + ex.Message;
                ErrorLabel.IsVisible = true;
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }
    }
}