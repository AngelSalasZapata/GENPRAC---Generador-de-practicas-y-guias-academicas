using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GeneradorEjerciciosAvalonia.Models;
using GeneradorEjerciciosAvalonia.Services;

namespace GeneradorEjerciciosAvalonia.Views;

public partial class EditarEjercicioWindow : Window
{
    public (string Nombre, string Dificultad)? Resultado { get; private set; }

    public EditarEjercicioWindow()
    {
        InitializeComponent();
        ComboDificultad.ItemsSource = Constantes.Dificultades;
        ComboDificultad.SelectedIndex = 0;
    }

    public static async Task<(string Nombre, string Dificultad)?> ShowAsync(
        Window owner, EjercicioResumen resumen, byte[]? imagen)
    {
        var ventana = new EditarEjercicioWindow
        {
            Title = $"Editar: {resumen.Nombre}",
        };

        ventana.NombreBox.Text = resumen.Nombre;
        ventana.ComboDificultad.SelectedItem = resumen.Dificultad;

        var miniatura = ImageHelper.Decodificar(imagen, 320);
        if (miniatura is not null)
        {
            ventana.ImagenPreview.Source = miniatura;
            ventana.SinImagen.IsVisible = false;
        }
        else
        {
            ventana.ImagenPreview.IsVisible = false;
        }

        var aceptado = await ventana.ShowDialog<bool>(owner);
        return aceptado ? ventana.Resultado : null;
    }

    private async void Guardar_Click(object? sender, RoutedEventArgs e)
    {
        var nombre = (NombreBox.Text ?? string.Empty).Trim();
        if (nombre.Length == 0)
        {
            await MessageDialog.InfoAsync(this, "Campo requerido", "Ingrese una etiqueta para el ejercicio");
            return;
        }

        var dificultad = ComboDificultad.SelectedItem as string ?? Constantes.Dificultades[0];
        Resultado = (nombre, dificultad);
        Close(true);
    }

    private void Cancelar_Click(object? sender, RoutedEventArgs e) => Close(false);
}
