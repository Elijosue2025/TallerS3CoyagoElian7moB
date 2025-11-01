using TallerS3CoyagoElian7moB.Models;

namespace TallerS3CoyagoElian7moB.View;
using System.Text;


public partial class VistaDetalle : ContentPage
{
    private Contacto _contacto;

    public VistaDetalle(Contacto contacto)
    {
        InitializeComponent();
        _contacto = contacto;
        CargarDatos();
    }

    private void CargarDatos()
    {
        lblTipoId.Text = _contacto.TipoIdentificacion;
        lblIdentificacion.Text = _contacto.Identificacion;
        lblNombres.Text = _contacto.Nombres;
        lblApellidos.Text = _contacto.Apellidos;
        lblFecha.Text = _contacto.Fecha.ToString("dd/MM/yyyy");
        lblCorreo.Text = _contacto.Correo;
        lblSalario.Text = $"${_contacto.Salario:F2}";

        decimal aporteIESS = _contacto.CalcularAporteIESS();
        lblAporteIESS.Text = $"${aporteIESS:F2} (9.45%)";
        lblSalarioNeto.Text = $"${(_contacto.Salario - aporteIESS):F2}";
    }

    private async void OnExportarClicked(object sender, EventArgs e)
    {
        try
        {
            var contenido = new StringBuilder();
            contenido.AppendLine("========================================");
            contenido.AppendLine("     INFORMACIÓN DEL CONTACTO");
            contenido.AppendLine("========================================");
            contenido.AppendLine();
            contenido.AppendLine("DATOS PERSONALES");
            contenido.AppendLine("----------------------------------------");
            contenido.AppendLine($"Tipo de Identificación: {_contacto.TipoIdentificacion}");
            contenido.AppendLine($"Número: {_contacto.Identificacion}");
            contenido.AppendLine($"Nombres: {_contacto.Nombres}");
            contenido.AppendLine($"Apellidos: {_contacto.Apellidos}");
            contenido.AppendLine($"Fecha de Nacimiento: {_contacto.Fecha:dd/MM/yyyy}");
            contenido.AppendLine($"Correo: {_contacto.Correo}");
            contenido.AppendLine();
            contenido.AppendLine("INFORMACIÓN FINANCIERA");
            contenido.AppendLine("----------------------------------------");
            contenido.AppendLine($"Salario Mensual: ${_contacto.Salario:F2}");

            decimal aporteIESS = _contacto.CalcularAporteIESS();
            contenido.AppendLine($"Aporte IESS (9.45%): ${aporteIESS:F2}");
            contenido.AppendLine($"Salario Neto: ${(_contacto.Salario - aporteIESS):F2}");
            contenido.AppendLine();
            contenido.AppendLine("========================================");
            contenido.AppendLine($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            contenido.AppendLine("========================================");

            string nombreArchivo = $"Contacto_{_contacto.Identificacion}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string rutaArchivo = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);

            await File.WriteAllTextAsync(rutaArchivo, contenido.ToString());

            lblMensaje.Text = $"? Archivo guardado exitosamente en:\n{rutaArchivo}";
            lblMensaje.TextColor = Colors.Green;
            lblMensaje.IsVisible = true;

            await DisplayAlert("Éxito", $"Archivo exportado correctamente:\n\n{nombreArchivo}", "OK");
        }
        catch (Exception ex)
        {
            lblMensaje.Text = $"? Error al guardar: {ex.Message}";
            lblMensaje.TextColor = Colors.Red;
            lblMensaje.IsVisible = true;

            await DisplayAlert("Error", $"No se pudo exportar el archivo:\n{ex.Message}", "OK");
        }
    }
}