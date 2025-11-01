using System.Text.RegularExpressions;
using TallerS3CoyagoElian7moB.Models;

namespace TallerS3CoyagoElian7moB.View;


public partial class VistaIngreso : ContentPage
{
    public VistaIngreso()
    {
        InitializeComponent();
    }

    private void OnTipoIdChanged(object sender, EventArgs e)
    {
        entryIdentificacion.Text = string.Empty;
        lblErrorId.IsVisible = false;

        if (pickerTipoId.SelectedIndex == 2) // Pasaporte
        {
            entryIdentificacion.Keyboard = Keyboard.Default;
        }
        else
        {
            entryIdentificacion.Keyboard = Keyboard.Numeric;
        }
    }

    private void OnIdentificacionChanged(object sender, TextChangedEventArgs e)
    {
        if (pickerTipoId.SelectedIndex == -1 || string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorId.IsVisible = false;
            return;
        }

        string valor = e.NewTextValue;
        string tipo = pickerTipoId.Items[pickerTipoId.SelectedIndex];

        switch (tipo)
        {
            case "CI":
                if (!Regex.IsMatch(valor, @"^\d{0,10}$"))
                {
                    lblErrorId.Text = "CI debe tener 10 dígitos numéricos";
                    lblErrorId.IsVisible = true;
                }
                else if (valor.Length == 10)
                {
                    lblErrorId.IsVisible = false;
                }
                else
                {
                    lblErrorId.Text = $"Faltan {10 - valor.Length} dígitos";
                    lblErrorId.IsVisible = true;
                }
                break;

            case "RUC":
                if (!Regex.IsMatch(valor, @"^\d{0,13}$"))
                {
                    lblErrorId.Text = "RUC debe tener 13 dígitos numéricos";
                    lblErrorId.IsVisible = true;
                }
                else if (valor.Length == 13)
                {
                    lblErrorId.IsVisible = false;
                }
                else
                {
                    lblErrorId.Text = $"Faltan {13 - valor.Length} dígitos";
                    lblErrorId.IsVisible = true;
                }
                break;

            case "Pasaporte":
                lblErrorId.IsVisible = false;
                break;
        }
    }

    private void OnCorreoChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorCorreo.IsVisible = false;
            return;
        }

        bool esValido = Regex.IsMatch(e.NewTextValue, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        lblErrorCorreo.IsVisible = !esValido;
    }

    private void OnSalarioChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorSalario.IsVisible = false;
            return;
        }

        bool esValido = decimal.TryParse(e.NewTextValue, out decimal salario) && salario > 0;
        lblErrorSalario.IsVisible = !esValido;
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // Validaciones
        if (pickerTipoId.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Seleccione el tipo de identificación", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryIdentificacion.Text))
        {
            await DisplayAlert("Error", "Ingrese el número de identificación", "OK");
            return;
        }

        // Validar longitud según tipo
        string tipo = pickerTipoId.Items[pickerTipoId.SelectedIndex];
        if (tipo == "CI" && entryIdentificacion.Text.Length != 10)
        {
            await DisplayAlert("Error", "La cédula debe tener 10 dígitos", "OK");
            return;
        }
        if (tipo == "RUC" && entryIdentificacion.Text.Length != 13)
        {
            await DisplayAlert("Error", "El RUC debe tener 13 dígitos", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryNombres.Text))
        {
            await DisplayAlert("Error", "Ingrese los nombres", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryApellidos.Text))
        {
            await DisplayAlert("Error", "Ingrese los apellidos", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryCorreo.Text) || lblErrorCorreo.IsVisible)
        {
            await DisplayAlert("Error", "Ingrese un correo válido", "OK");
            return;
        }

        if (!decimal.TryParse(entrySalario.Text, out decimal salario) || salario <= 0)
        {
            await DisplayAlert("Error", "Ingrese un salario válido", "OK");
            return;
        }

        // Crear contacto
        var contacto = new Contacto
        {
            TipoIdentificacion = tipo,
            Identificacion = entryIdentificacion.Text,
            Nombres = entryNombres.Text,
            Apellidos = entryApellidos.Text,
            Fecha = dateFecha.Date,
            Correo = entryCorreo.Text,
            Salario = salario
        };

        // Navegar a la segunda vista
        await Navigation.PushAsync(new VistaDetalle(contacto));
    }
}